using System;
using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using BDFramework.Configure;

namespace Qy
{
    /// 程序入口以及资源管理调度中心
    public class GameApp
    {
        #region 成员变量
        public AudioManager AudioManager = null;   //音频音效管理  
        public NetworkManager net = null;          //网络管理
        public CSceneManager SceneMgr = null;      //场景管理
        public PlayerManager PlayerManager = null; //玩家管理
        public RoomManager RoomManager = null;     //房间管理

        private static GameApp _instance;
        #endregion

        public static GameApp Instance()
        {
            if (_instance == null)
            {
                _instance = new GameApp();
            }

            return _instance;
        }

        //初始化模块
        public GameApp()
        {
            AudioManager = new AudioManager();
            net = new NetworkManager();
            SceneMgr = new CSceneManager();
            PlayerManager = new PlayerManager();
            RoomManager = new RoomManager();
            IEnumeratorTool.StartCoroutine(UpdataApp());
        }

        //启动gameapp
        public void StartApp()
        {
            //初始化运行环境
            InitEnv();

            //初始化网络
            net.Init();

            //初始化网络Handler对象
            InitNetHandler();

            Debug.Log("GameApp initialize over");

            //连接登录服
            var config = GameConfigManager.Inst.GetConfig<Config.ServerConfigProcessor.Config>();
            net.Connect(config.GateServerIp, config.GeteServerPort);

            /*
             * if(连接登录服成功)
             *   NetWork回调函数中, 进行自动登录
             *      if(自动登录成功) 进入hall.scene
             *      else if(自动登录失败) 进入login.scene
             * else if(连接登录服失败)
             *   提示 -- TODONOW 待增加 显示错误标识
             */
        }

        private IEnumerator UpdataApp()
        {
            while (true)
            {
                yield return new WaitForFixedUpdate();
                net.UpdateFromApp();
            }
        }

        #region 辅助函数
        //初始化运行环境
        private void InitEnv()
        {
            try
            {
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
                Application.targetFrameRate = 30;
                Application.runInBackground = true;
                Application.backgroundLoadingPriority = ThreadPriority.High;

            }
            catch (Exception ex)
            {
                Debug.Log(ex);
            }
        }

        //初始化网络Handler
        private void InitNetHandler()
        {
            var ins = new MsgHandler();

            net.RegisterHandler(Proto.MainCommand.KCommon.GetHashCode(), ins.HandleCommon);
            net.RegisterHandler(Proto.MainCommand.KLogin.GetHashCode(), ins.HandleLogin);
            net.RegisterHandler(Proto.MainCommand.KLobby.GetHashCode(), ins.HandleLobby);

            net.RegisterHandler(Proto.MainCommand.KGame.GetHashCode(), ins.HandleGame);
            net.RegisterHandler(Proto.MainCommand.KRoom.GetHashCode(), ins.HandleRoom);
            net.RegisterHandler(Proto.MainCommand.KSubGame.GetHashCode(), ins.HandleSubGame);

            //net.RegisterHandler(Proto.MainCommand.KMatch.GetHashCode(), ins.HandleMatch);
            net.RegisterHandler(Proto.MainCommand.KRank.GetHashCode(), ins.HandleRank);
        }
        #endregion
    }
}

