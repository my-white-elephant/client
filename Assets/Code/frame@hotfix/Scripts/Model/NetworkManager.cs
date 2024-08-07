using System;
using UnityEngine;
using Google.Protobuf;
using System.Collections;
using Qy.Net;
using BDFramework.Configure;
using BDFramework.GameStart;

namespace Qy
{
    //网络连接管理器,负责接管所有网络连接,数据接收发送等
    public class NetworkManager : ISocketListener, IHotfixGameStart
    {
        #region 成员变量
        private static Connection _connection;    //socket connect
        private static int connect_times = 0;
        private static NetworkManager _instance = new NetworkManager();
        #endregion

        #region IHotfixGameStart
        static public bool IsAwake { get; private set; }

        public void Start()
        {
            BDebug.Log("NetworkManager Start!", Color.green);
            IsAwake = true;

            //
            NetPacketPool.CreatePool();
            Utility.ByteBufferPool.CreatePool();

            //初始化socket
            _connection = new Connection();
            _connection.Regiester(_instance);

            //初始化网络Handler对象
            InitNetHandler();

            //连接登录服
            var config = GameConfigManager.Inst.GetConfig<Config.ServerConfigProcessor.Config>();
            Connect(config.GateServerIp, config.GeteServerPort);

            /*
             * if(连接登录服成功)
             *   NetWork回调函数中, 进行自动登录
             *      if(自动登录成功) 进入hall.scene
             *      else if(自动登录失败) 进入login.scene
             * else if(连接登录服失败)
             *   提示 -- TODONOW 待增加 显示错误标识
             */
        }

        public void Update()
        {
            //BDebug.Log("NetworkManager Update!", Color.green);
            if (_connection != null)
            {
                _connection.Update();

                //检测连接
                if (_connection.Status == StatusEnum.Connected)
                {
                    _connection.CheckAlive();
                }
            }
        }

        public void LateUpdate()
        {
        }
        #endregion

        #region ISocketListener
        //socket状态变更事件 -- 在ISocketListener基类中被调用
        private int p, g;
        public void OnSocketChange(int status)
        {
            BDebug.Log("[Net] OnSocketChange: " + status, Color.green);

            //TODO wcq 如何把这个信息 通过消息发送出去, 而不是直接使用
            _connection.Status = status;

            //TODONOW 这里需要详细查看
            if (status != StatusEnum.Connected) //连接失败
            {
                if (++connect_times <= 3)
                {
                    IEnumeratorTool.StopCoroutine(p);
                    p = IEnumeratorTool.StartCoroutine(ReConnect2Server());
                }
                else  //失败3次, 则不再自动连接
                {
                    //TODO 这里应该通过event放出去
                    SurfaceLoading.Hide();

                    //清空登录类型
                    PlayerPrefs.SetInt(GlobalConst.Settings.AccountType, 0);

                    //回到login场景
                    SceneManager.EnterLoginScreen();
                }
            }
            else //连接成功, 重置连接次数
            {
                SurfaceLoading.Hide();

                connect_times = 0;

                //其他场景, 自动登录
                Utility.AutoLogin.Login();
            }
        }
        #endregion

        #region 成员函数
        //重置 -- 关闭socket连接
        public static void Reset()
        {
            if (_connection != null)
            {
                _connection.Close();
                _connection = null;
            }
        }

        //连接请求
        private static void Connect(string wConnectIp, int wConnectPort)
        {
            if (_connection == null)
            {
                Debug.Log("Connect failed;  not find connect");
                return;
            }

            //关闭之前的链接
            if (_connection.Status != StatusEnum.No)
            {
                _connection.Close();
            }

            _connection.StartConnect(wConnectIp, (uint)wConnectPort);
        }

        //数据发送
        public static void SendToSvr(Proto.MainCommand wMainCmdID, Enum wSubCmdID, IMessage msg)
        {
            SendToSvr(wMainCmdID, wSubCmdID.GetHashCode(), msg);

        }
        public static void SendToSvr(Proto.MainCommand wMainCmdID, int wSubCmdID, IMessage msg)
        {
            if (_connection == null)
            {
                return;
            }

            byte[] dataBuffer = null;
            if (msg != null)
                dataBuffer = MessageExtensions.ToByteArray(msg);

            _connection.SendData(wMainCmdID.GetHashCode(), wSubCmdID, dataBuffer);
        }

        //packet 处理 -- 模拟服务器消息
        public static void HandlePacket(Packet packet)
        {
            if (_connection != null)
            {
                _connection.HandlePacket(packet);
            }
        }
        #endregion

        #region 接口函数
        //是否连接
        public static bool BConnect()
        {
            if (_connection != null)
            {
                return (_connection.Status == StatusEnum.Connected);
            }

            return false;
        }
        #endregion

        #region 辅助函数
        //重连服务器
        private static IEnumerator ReConnect2Server()
        {
            Debug.Log("[Net] ReConnect to server; times: " + connect_times);

            //TODO 这里可以通过event通知surfce loading
            string tip = "努力连接服务器 [" + connect_times + "/" + "3]";
            SurfaceLoading.Loading(tip);

            //延迟
            yield return new WaitForSeconds(connect_times * 3);

            //重连
            _connection.Reconnect();
        }

        //初始化网络Handler
        private static void InitNetHandler()
        {
            var ins = new MsgHandler();

            _connection.RegisterHandler(Proto.MainCommand.KCommon.GetHashCode(), ins.HandleCommon);
            _connection.RegisterHandler(Proto.MainCommand.KLogin.GetHashCode(), ins.HandleLogin);
            _connection.RegisterHandler(Proto.MainCommand.KLobby.GetHashCode(), ins.HandleLobby);

            _connection.RegisterHandler(Proto.MainCommand.KGame.GetHashCode(), ins.HandleGame);
            _connection.RegisterHandler(Proto.MainCommand.KRoom.GetHashCode(), ins.HandleRoom);
            _connection.RegisterHandler(Proto.MainCommand.KSubGame.GetHashCode(), ins.HandleSubGame);

            //RegisterHandler(Proto.MainCommand.KMatch.GetHashCode(), ins.HandleMatch);
            _connection.RegisterHandler(Proto.MainCommand.KRank.GetHashCode(), ins.HandleRank);
        }
        #endregion
    }
}