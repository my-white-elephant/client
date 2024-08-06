using System;
using UnityEngine;
using Google.Protobuf;
using System.Collections;
using Qy.Net;

namespace Qy
{
    //网络连接管理器,负责接管所有网络连接,数据接收发送等
    public class NetworkManager : ISocketListener
    {
        #region 成员变量
        private Connection _connection;    //socket connect
        private int connect_times = 0;
        #endregion

        #region 系统函数
        //每帧检测一次
        public void UpdateFromApp()
        {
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
        #endregion

        #region 成员函数
        //初始化
        public void Init()
        {
            NetPacketPool.CreatePool();
            Utility.ByteBufferPool.CreatePool();

            _connection = new Connection();
            _connection.Regiester((ISocketListener)this);
        }

        //重置 -- 关闭socket连接
        public void Reset()
        {
            if (_connection != null)
            {
                _connection.Close();
                _connection = null;
            }
        }

        //连接请求
        public void Connect(string wConnectIp, int wConnectPort)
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
        public void SendToSvr(Proto.MainCommand wMainCmdID, Enum wSubCmdID, IMessage msg)
        {
            SendToSvr(wMainCmdID, (uint)wSubCmdID.GetHashCode(), msg);

        }
        public void SendToSvr(Proto.MainCommand wMainCmdID, uint wSubCmdID, IMessage msg)
        {
            if (_connection == null)
            {
                return;
            }

            byte[] dataBuffer = null;
            if (msg != null)
                dataBuffer = MessageExtensions.ToByteArray(msg);

            _connection.SendData((uint)wMainCmdID.GetHashCode(), wSubCmdID, dataBuffer);
        }

        //注册 场景--主消息号--处理函数
        public void RegisterHandler(int cmd, Action<Packet> handler)
        {
            if (_connection != null)
            {
                _connection.RegisterHandler((uint)cmd, handler);
            }
        }

        //packet 处理 -- 模拟服务器消息
        public void HandlePacket(Packet packet)
        {
            if (_connection != null)
            {
                _connection.HandlePacket(packet);
            }
        }
        //socket状态变更事件 -- 在ISocketListener基类中被调用
        private int p, g;
        public void OnSocketChange(int status)
        {
            _connection.Status = status;

            //TODONOW 这里需要详细查看
            if (status != StatusEnum.Connected) //连接失败
            {
                IEnumeratorTool.StopCoroutine(p);
                p = IEnumeratorTool.StartCoroutine(ReConnect2Server());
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

        #region 接口函数
        //是否连接
        public bool BConnect()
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
        private IEnumerator ReConnect2Server()
        {
            Debug.Log("re-connect to server; times: " + connect_times);

            //失败3次 则不再主动连接
            if (connect_times >= 3)
            {
                SurfaceLoading.Hide();

                //清空登录类型
                PlayerPrefs.SetInt(GlobalConst.Settings.AccountType, 0);

                //回到login场景
                GameApp.Instance().SceneMgr.EnterLoginScreen();
                yield break;
            }


            //增加错误提示
            connect_times++;
            string tip = "努力连接服务器 [" + connect_times + "/" + "3]";
            SurfaceLoading.Loading(tip);

            //延迟
            yield return new WaitForSeconds(connect_times * 2);

            //重连
            _connection.Reconnect();
        }
        #endregion
    }
}