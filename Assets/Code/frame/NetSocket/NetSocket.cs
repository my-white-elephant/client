using System.Collections;
using System.Collections.Generic;
using System;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

namespace Qy.Net
{
    public static class StatusEnum
    {
        public const int No = -1;
        public const int Connected = 0;
        public const int TimeOut = 1;
        public const int Disconnected = 2;
    }

    #region 扩展的socket类
    //扩展的socket类 -- 单个socket
    public class Connection : NetSocket
    {
        public Dictionary<int, Action<Packet>> Handlers = new Dictionary<int, Action<Packet>>();

        public int Status = StatusEnum.No;

        public bool Quiting = false;
        public bool Reconnecting = false;


        public void RegisterHandler(int cmd, Action<Packet> handler)
        {
            Handlers.Add(cmd, handler);
        }

        public override void HandlePacket(Packet packet)
        {
            if(Handlers.ContainsKey(packet.MainCmd))
            {
                Handlers[packet.MainCmd](packet);
            }
        }

        public override void Close()
        {
            Quiting = true;
            base.Close();
        }
    }
    #endregion


    /* socket具体处理
     * 1. 被NetworkManager继承
     *
     * 作用: 封装异步tcp socket,提供发送接收缓存以及消息包分发等
     *
     */
    public class NetSocket
    {
        private Socket clientSocket = null;             //目标socket
        private string ServerHost  = null;              //目标socket ip
        private uint ServerPort = 0;                    //目标socket 端口

        private DataBuffer _databuffer = null;          //接收缓存区
        private byte[] _byteRecvBuffer = null;          //当前接受到的网络包
        private int _recvBufferSize = 0;                //当前接受到的网络包大小

        private DateTime _lastRecvTime;                 //最后接受时间
        private UInt64  _recvNum;                       //接受的次数

        private List<Packet> _packetlist = null;        //接受的包列表
        private List<Packet> _sendList = null;          //发送的包列表

        private List<ISocketListener> _listenerList = null; //网络回调事件
        private PacketBuilder _packetBuilder = null;    //[本地, 网络]包转换

        public bool m_normal_close;                     //是否正常关闭 fals不是, true是
        //??
        private object lockObj = new object();


        //处理 发送|接收的包列表
        public void Update()
        {
            DoSend();
            DoDispatch();
        }

        //构造函数
        public NetSocket()
        {
            _byteRecvBuffer = new byte[NetOptions.SOCKET_MAX_RECV_SIZE];

            _packetlist = new List<Packet> ();
            _sendList = new List<Packet>();

            _listenerList = new List<ISocketListener> ();

            _packetBuilder = new PacketBuilder();
            _databuffer = new DataBuffer();
        }

        //注册socket监听回调
        public void Regiester(ISocketListener o)
        {
            if(o == null)
            {
                Debug.Log("Regiester is null !!!!!!!!");
                return;
            }
            _listenerList.Add(o);
        }

        //重新连接
        public bool Reconnect()
        {
            StartConnect(ServerHost, ServerPort);
            return true;
        }

        //关闭连接
        public virtual void Close()
        {
            Debug.Log("[Net] Close Socket. IP:" + ServerHost + " Port:" + ServerPort);

            _sendList.Clear();
            _recvBufferSize = 0;

            Shutdown();

            GC.Collect();
        }

        //关闭连接
        private void Shutdown()
        {
            lock (lockObj)
            {
                try
                {
                    if (clientSocket != null)
                    {
                        PushInternalMsg(Packet.enInternalMsgType.Disconnected);
                        clientSocket.Close();
                        clientSocket = null;
                    }
                }
                catch (Exception ce)
                {
                    Debug.Log(ce.Message);
                }
            }
        }

        //发送Internal消息
        private void PushInternalMsg(Packet.enInternalMsgType type)
        {
            var packet = NetPacketPool.PopPacket(Packet.enPacketType.Internal);
            packet.MainCmd = (int)type;

            lock (((ICollection)_packetlist).SyncRoot)
            {
                _packetlist.Add(packet);
            }
        }


        #region 网络消息接收
        //开始连接目标socket
        public void StartConnect (string host, uint port)
        {
            //目标连接对象 与当前连接对象一致, 且当前对象正在连接中, 则退出
            if( (host == ServerHost) && (port == ServerPort))
            {
                if( (clientSocket != null) && (clientSocket.Connected))
                {
                    return;
                }
            }

            if (clientSocket != null) {
                Close();
            }

            m_normal_close = false;
            ServerHost = host;
            ServerPort = port;

            _recvBufferSize = 0;

            //如果是域名, 则转换为ip地址
            IPAddress addr = null;
            if (Array.Exists (NetOptions.DomainSuffixList, s => {
                return host.Contains (s);
            }))
            {
                Dns.BeginGetHostAddresses (host, new AsyncCallback (getHostCallback), null);
            }
            else
            {
                addr = IPAddress.Parse (host);
                AsyncConnect(addr, port);
            }
        }

        //异步连接
        private void AsyncConnect (IPAddress host, uint port)
        {
            Debug.Log("[Net] Connect to [ip:" + host + "] [port:" + port + "]");

            try
            {
                clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);//创建套接字

                IPEndPoint ipEndpoint = new IPEndPoint(host, (int)port);
                IAsyncResult result = clientSocket.BeginConnect(ipEndpoint, _onConnect_Sucess, clientSocket);//异步连接

                //超时处理
                bool success = result.AsyncWaitHandle.WaitOne(2000, true);
                if (!success)
                {
                    Debug.Log("connect timeout ");

                    //发送事件通知
                    _listenerList.ForEach(listener =>
                    {
                        listener.OnSocketChange(StatusEnum.TimeOut);
                    });

                    //先关闭当前连接
                    Close();
                }
            }
            catch (Exception _e)
            {
                Debug.Log("connect failed; catch: " + _e.Message);
            }
        }

        /// 异步连接成功回调
        public void _onConnect_Sucess (IAsyncResult iar)
        {
            try {
                Socket client = (Socket)iar.AsyncState;
                client.EndConnect (iar);

                if (!iar.IsCompleted)
                {
                    Debug.Log("connect iar.IsCompleted not");
                }

                if (!client.Connected)
                {
                    Debug.Log("connect client.Connected not");
                }

                //added by WangChengQing 2019/6/17 TODONOW 连接成功这里的判断有问题, 导致失败的时候也认为 异步连接成功
                if (iar.IsCompleted && client.Connected) {
                    Debug.Log("connect success");
                    //通知上层
                    PushInternalMsg (Packet.enInternalMsgType.Connected);
                    //记录连接时间
                    _lastRecvTime = DateTime.UtcNow;

                    //准备接受数据
                    _onReceiveSocket ();
                }
            } catch (Exception _e) {
                Close();
                Debug.Log ("[Net] Connect failed; catch: " + _e.Message);
            }
        }

        //接受网络数据
        private void _onReceiveSocket ()
        {
            while (true) {
                try {
                    if (clientSocket == null ) {
                        Debug.Log("_onReceiveSocket failed [clientSocket = null]");
                        return;
                    }

                    if (clientSocket.Connected == false)
                    {
                        Debug.Log("_onReceiveSocket failed [clientSocket.Connected false]");
                        Close();
                        return;
                    }

                    int mReceiveNumber = clientSocket.Receive (_byteRecvBuffer);

                    if (0 == mReceiveNumber) {
                        Debug.Log("_onReceiveSocket failed [mReceiveNumber = 0]");
                        Close();
                        return;
                    }
                    else if (mReceiveNumber > 0) {

                        try {
                            _recvBufferSize = _recvBufferSize + mReceiveNumber;
                            _databuffer.AddBuffer(_byteRecvBuffer, mReceiveNumber);//将收到的数据添加到缓存器中

                            //Debug.Log("receive _recvBufferSize: " + _recvBufferSize + ", mReceiveNumber: " + mReceiveNumber);

                            byte[] data;
                            while (_databuffer.GetData (out data)) {
                                Packet packet = _packetBuilder.FromBytes (data, data.Length);
                                if (packet == null) {
                                    break;
                                } else {
                                    _recvBufferSize = _recvBufferSize - (int)packet.PacketSize;
                                    lock (((ICollection)_packetlist).SyncRoot) {
                                        _packetlist.Add (packet);
                                    }
                                }
                            }
                        } catch (System.Exception ex) {
                            Debug.Log ("PutDataToBuff catch: " + ex.Message);
                        }
                    } else {
                        Debug.Log ("_onReceiveSocket failed error: " + mReceiveNumber.ToString ());
                    }

                } catch (System.Exception ex) {
                    Debug.Log ("ReceiveMessage failed catch: " + ex.Message);
                }
            }
        }

        //获取域名对应的ip后的 回调处理
        private void getHostCallback (IAsyncResult asyncGetHost)
        {
            try {
                IPAddress[] addresses = Dns.EndGetHostAddresses (asyncGetHost);
                Debug.Log ("getHostCallback.  len:" +
                addresses.Length + " ip:" +
                (addresses.Length > 0 ? addresses [0].ToString () : ""));
                if (addresses.Length > 0) {
                    AsyncConnect(addresses [0], ServerPort);
                }
            } catch (Exception e) {
                Debug.Log ("connect failed " + e.Message);
                Close();
            }
        }
        #endregion

        #region 网络消息发送
        //发送消息
        public virtual void SendData(Int32 mainCmd, Int32 subCmd, byte[] dataBuffer)
        {
            if (clientSocket == null || clientSocket.Connected == false)
            {
                return;
            }

            var packet = NetPacketPool.PopPacket(Packet.enPacketType.Network);
            packet.MainCmd = mainCmd;
            packet.SubCmd = subCmd;
            packet.Data = dataBuffer;
            _sendList.Add(packet);
        }

        //发送消息
        public virtual void SendData(Int32 mainCmd, Int32 subCmd, int handleCode, byte[] dataBuffer)
        {
            if (clientSocket == null || clientSocket.Connected == false)
            {
                return;
            }

            var packet = NetPacketPool.PopPacket(Packet.enPacketType.Network);
            packet.MainCmd = mainCmd;
            packet.SubCmd = subCmd;
            packet.CheckCode = handleCode;
            packet.Data = dataBuffer;
            _sendList.Add(packet);
        }

        //发送消息
        public void SendData(byte[] wByteBuffer, int len)
        {
            if (clientSocket == null || clientSocket.Connected == false)
            {
                return;
            }

            var packet = _packetBuilder.FromBytes(wByteBuffer, len);
            _sendList.Add(packet);
        }
        #endregion

        #region 发送|接收包 处理
        //存活检测
        public void CheckAlive()
        {
            if (clientSocket == null)
            {
                Debug.Log (" CheckAlive [clientSocket == null]");
                Close();
            }
            else if (clientSocket.Connected == false)
            {
                Debug.Log(" CheckAlive [clientSocket.Connected == false]");
                Close();
            }
            else //检测定时器
            {
                /*
                if(_recvNum < 1)
                {
                    return;
                }

                TimeSpan ts = DateTime.UtcNow - _lastRecvTime;
                if (ts.TotalSeconds > 5) //每3s检测一次超时
                {
                    Debug.Log(" CheckAlive [timeout]  now: " + DateTime.UtcNow  + " ; recv: " + _lastRecvTime);
                    Close();
                }
                */
            }
        }

        //处理 发送的包列表
        private void DoSend()
        {
            lock (((ICollection)_sendList).SyncRoot)
            {
                for (int i = 0; i < _sendList.Count; i++)
                {
                    var packet = _sendList[i];
                    // syncSend(packet);
                    send(packet);
                    NetPacketPool.DropPacket(packet);
                }
                _sendList.Clear();
            }
        }

        //处理 接受的包列表
        private void DoDispatch()
        {
            lock (((ICollection)_packetlist).SyncRoot)
            {
                for (int i = 0; i < _packetlist.Count; i++)
                {
                    var packet = _packetlist[i];
                    DispatchMsg(packet);
                    NetPacketPool.DropPacket(packet);
                }
                _packetlist.Clear();
            }
        }

        //发送包
        private void send(Packet packet)
        {
            try
            {
                var sendData = _packetBuilder.ToBytes(packet);

                if (!((packet.MainCmd == 0) && (packet.SubCmd == 1))) //屏蔽心跳打印
                {
                    Debug.Log("send : " + packet.ToString());
                }

                clientSocket.BeginSend(sendData, 0, sendData.Length, SocketFlags.None,
                    new AsyncCallback(sendCallback), clientSocket);
            }
            catch (Exception e)
            {
                Debug.Log("send failed catch " + e.Message);
            }
        }

        //发送包 回调
        private void sendCallback(IAsyncResult asyncSend)
        {
            try
            {
                var socket = (Socket)asyncSend.AsyncState;
                socket.EndSend(asyncSend);
            }
            catch (SocketException e)
            {
                Debug.Log("send failed  callback catch " + e.Message);
            }
        }

        //接收包
        private void DispatchMsg(Packet packet)
        {
            try
            {
                switch (packet.PacketType)
                {

                    case Packet.enPacketType.Internal:
                        {
                            switch ((Packet.enInternalMsgType)packet.MainCmd)
                            {
                                case Packet.enInternalMsgType.Connected:
                                    {
                                        _listenerList.ForEach(listener => {
                                            listener.OnSocketChange(StatusEnum.Connected);
                                        });

                                        break;
                                    }
                                case Packet.enInternalMsgType.Disconnected:
                                    {
                                        _listenerList.ForEach(listener => {
                                            listener.OnSocketChange(StatusEnum.Disconnected);
                                        });

                                        break;
                                    }
                                case Packet.enInternalMsgType.Timeout:
                                    {
                                        _listenerList.ForEach(listener => {
                                            listener.OnSocketChange(StatusEnum.TimeOut);
                                        });

                                        break;
                                    }
                            }
                            break;
                        }
                    case Packet.enPacketType.Network:
                        {
                            _recvNum++;
                            _lastRecvTime = DateTime.UtcNow;
                            if (!( (packet.MainCmd == 0) && (packet.SubCmd == 1))) //屏蔽心跳打印
                            {
                                Debug.Log("receive : " + packet.ToString());
                            }

                            if(packet.MainCmd == 0) //内核
                            {
                                if(packet.SubCmd == 1) //心跳检测
                                {
                                    SendData(0, 1, 0, null);
                                }
                                else if (packet.SubCmd == 2) //关闭连接
                                {
                                    m_normal_close = true;
                                    SendData(0, 3, 0, null);
                                }
                            }
                            else
                            {
                                HandlePacket(packet);
                            }

                            break;
                        }
                    default:
                        {
                            throw new Exception("incorrect packet:" + packet.PacketType);
                        }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }

        //接收包 具体处理
        public virtual void HandlePacket(Packet packet)
        {
            //具体实现在继承类 Connection 中
        }
        #endregion

    }
}
