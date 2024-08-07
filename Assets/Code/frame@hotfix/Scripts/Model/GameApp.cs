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
            PlayerManager = new PlayerManager();
            RoomManager = new RoomManager();
        }

        //启动gameapp
        public void StartApp()
        {
            //初始化运行环境
            InitEnv();

            Debug.Log("GameApp initialize over");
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
        #endregion
    }
}

