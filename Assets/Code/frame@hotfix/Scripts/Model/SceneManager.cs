using System;
using BDFramework.UFlux;
using BDFramework.ScreenView;
using UnityEngine;
using BDFramework.VersionController;
using BDFramework.ResourceMgr;
using BDFramework.Configure;
using Qy.Net;

namespace Qy
{
    //场景加载Manager
    //封装了BDFramework对应view视图 和 ui场景的处理
    //提供更高层次的抽象函数  进入登录场景 进入大厅, 进入子游戏
    public static class SceneManager
    {
        #region WinEnum UI接口
        //获取window实例对象
        public static IWindow GetIns(WinEnum GEnum)
        {
            //过滤无效
            if (GEnum.ToString().Contains("_Begin") || GEnum.ToString().Contains("_End"))
            {
                Debug.LogError("[view] 尝试Get()错误的GWinEnum : " + GEnum.ToString());
                return null;
            }

            if (GEnum < 0)
            {
                Debug.LogError("[view] 尝试Get()错误的GWinEnum : " + GEnum.ToString() + "; value: " + GEnum);
                return null;
            }

            var win = UIManager.Inst.GetWindow(GEnum);
            return win;
        }

        //显示 当前场景中中的ui
        public static IWindow Open(WinEnum GEnum)
        {
            //过滤无效
            if (GEnum.ToString().Contains("_Begin") || GEnum.ToString().Contains("_End"))
            {
                Debug.LogError("[view] 尝试Open()错误的WinEnum : " + GEnum.ToString());
                return null;
            }

            if (GEnum < 0)
            {
                Debug.LogError("[view] 尝试Open()错误的WinEnum : " + GEnum.ToString());
                return null;
            }

            Debug.Log("[view] open " + GEnum.ToString());

            if (!IsLoad(GEnum))
            {
                UIManager.Inst.LoadWindow(GEnum);
            }


            if (!IsOpen(GEnum))
            {
                UIManager.Inst.ShowWindow(GEnum);
            }

            var win = UIManager.Inst.GetWindow(GEnum);
            return win;
        }
        //关闭
        public static void Close(WinEnum GEnum)
        {
            //过滤无效
            if (GEnum.ToString().Contains("_Begin") || GEnum.ToString().Contains("_End"))
                return;

            if (IsLoad(GEnum))
            {
                Debug.Log("[view] close " + GEnum.ToString());

                UIManager.Inst.UnLoadWindow(GEnum);
            }
        }

        //该场景 是否已开启
        private static bool IsOpen(WinEnum GEnum)
        {
            //过滤无效
            if (GEnum.ToString().Contains("_Begin") || GEnum.ToString().Contains("_End"))
                return false;

            var win = UIManager.Inst.GetWindow(GEnum);
            if (win == null)
            {
                return false; //还未加载
            }
            else
            {
                var v = win as IComponent;
                return v.IsOpen;
            }
        }
        //是否已经加载
        private static bool IsLoad(WinEnum GEnum)
        {
            //过滤无效
            if (GEnum.ToString().Contains("_Begin") || GEnum.ToString().Contains("_End"))
                return false;

            var win = UIManager.Inst.GetWindow(GEnum);
            if (win == null)
            {
                return false; //还未加载
            }
            else
            {
                var v = win as IComponent;
                return v.IsLoad;
            }
        }
        #endregion

        #region WinEnum UI消息接口
        public class _submsg : UIMsgData
        {
            public enum msg_type
            {
                room_info,   //桌子信息
                scene_info,   //场景信息
                msg           //与server通信的子游戏消息
            };

            public msg_type msgType; //0 子游戏消息;  2 CmdAskScreen初始化场景信息
            public Packet packet;
        }
        public static void SendSubSceneMessage(Packet p, _submsg.msg_type msgType)
        {
            //如果为false, 表示当前子游戏没有加载, 不用处理消息
            if (!IsOpen(m_current_sub_win))
            {
                BDebug.LogError("SendSubSceneMessage fail. subscene not open. current_subscene_win: " + m_current_sub_win.ToString());
                return;
            }

            //通知子游戏
            var msg = new _submsg()
            {
                msgType = msgType,
                packet = p
            };
            UIManager.Inst.SendMessage(m_current_sub_win, msg);
        }

        public class _player_info : UIMsgData
        {
            public Proto.UserInfo _player;
        }
        public static void SendSubSceneMessage(Proto.UserInfo _player)
        {
            //如果为false, 表示当前子游戏没有加载, 不用处理消息
            if (!IsOpen(m_current_sub_win))
            {
                BDebug.LogError("SendSubSceneMessage fail. subscene not open. current_subscene_win: " + m_current_sub_win.ToString());
                return;
            }

            //通知子游戏
            var msg = new _player_info()
            {
                _player = _player
            };
            UIManager.Inst.SendMessage(m_current_sub_win, msg);
        }
        #endregion

        #region 进入登录界面
        public static void EnterLoginScreen()
        {
            if (EnterScreenView(ScreenViewEnum.Login))
            {

            }
        }
        #endregion

        #region 进入大厅
        //进入大厅
        public static void EnterHallScreen()
        {
            //进入大厅
            if (EnterScreenView(ScreenViewEnum.Hall))
            {
                GameApp.Instance().AudioManager.Initialize();
            }
        }

        private static WinEnum m_current_sub_win = WinEnum.Sub_Begin;

        //进入当前游戏服所在的子游戏场景
        public static void EnterSubScene(int kindid)
        {
            //kindid校验, 防止服务器发送的kindid错误
            if (kindid <= 0)
            {
                Debug.LogError("EnterSubScene fail. invalid kindid: " + kindid);
                return;
            }

            //已经在子游戏场景中了
            if (bInSubGameScene())
            {
                Debug.LogError("EnterSubScene fail. alreay in subGameScene: " + m_current_sub_win.ToString());
                return;
            }

            EnterSubGame(kindid, false, null);
        }

        //进入特定kindid的子游戏场景 -- 不需要和服务器连接 -- 录像回放专用
        public static void EnterSubSceneReplay(int kindid, Action action)
        {
            EnterSubGame(kindid, true, action);
        }

        //进入特定的子游戏场景 (1.判断热更; 2.进入子游戏)
        private static void EnterSubGame(int kindid, bool bRePlay, Action action)
        {
            /*
             *  已知bug, 当热更服务器中, 不存在kindid对应当资源的时候, 会导致无法进行下一步EnterSubGame2
             * 
             */
            //先判断是否需要热更
            var config = GameConfigManager.Inst.GetConfig<Config.ServerConfigProcessor.Config>();
            var url = "http://" + config.FileServerUrl + ":" + config.FileServerPort;
            float totalSize = -1;
            float curDoanloadSize = -1;
            BResources.StartAssetsVersionControl(UpdateMode.CompareWithRepair, url, kindid.ToString(), (curDownload, allDownloadList) =>
            {
                if (totalSize == -1)
                {
                    foreach (var item in allDownloadList)
                    {
                        totalSize += item.FileSize;
                    }
                    curDoanloadSize = 0;
                }
                curDoanloadSize += curDownload.FileSize;
            },
                (status, msg) =>
                {
                //BDebug.Log("EnterSubGame.  status:" + status + " msg:" + msg + " kindid:" + kindid);
                switch (status)
                    {
                        case AssetsVersionController.RetStatus.Success:
                        {
                            EnterSubGame2(kindid, bRePlay, action);
                            break;
                        }

                        case AssetsVersionController.RetStatus.Error:
                        {
                            BDebug.LogError("EnterSubGame fail. DownLoad sub fail. kindid:" + kindid + " msg:" + msg);
                            break;
                        }
                    }
                });

        }
        private static void EnterSubGame2(int kindid, bool bRePlay, Action action)
        {
            //进入Game View
            EnterScreenView(ScreenViewEnum.Game);

            //进入kindid ui
            WinEnum win = WinEnum.Sub_Begin + kindid;
            var ins = Open(win);
            if (ins == null)
            {
                BDebug.LogError("EnterSubGame fail. Open fail. kindid: " + win.ToString());
                SurfaceMessage.Message_dt("进入子游戏失败");
                return;
            }
            //记录当前的子游戏WinEnum
            m_current_sub_win = win;

            /* 成功进入之后的处理 */
            //音频
            GameApp.Instance().AudioManager.Initialize(kindid);

            //如果不是录像回放
            if (!bRePlay)
            {
                //加载子游戏需要的window
                GameApp.Instance().RoomManager.load_common_windows_for_sub();
                //请求配置信息
                NetworkManager.SendToSvr(Proto.MainCommand.KRoom, Proto.SubCommandRoom.KSubAskRoomRule, null);
            }
            else
            {
                Open(WinEnum.Win_Table_Video);
            }

            if (action != null)
                action();
        }
        #endregion

        #region 是否在子游戏场景中
        public static bool bInSubGameScene()
        {
            return IsOpen(m_current_sub_win);
        }
        //获取子游戏窗口
        public static IWindow GetSubSceneIns()
        {
            return GetIns(m_current_sub_win);
        }
        #endregion

        #region 辅助函数 EnterScreenView
        private static bool EnterScreenView(ScreenViewEnum view)
        {
            //已经在当前view了 
            if (ScreenViewManager.Inst.MainLayer.GetScreenView(view.GetHashCode()).IsLoad)
                return false;

            //内部会自动判断, 是否处于相同的view
            ScreenViewManager.Inst.MainLayer.BeginNavTo(view);

            return true;
        }
        #endregion
    }
}

