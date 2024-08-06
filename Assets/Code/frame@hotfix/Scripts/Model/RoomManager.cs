using UnityEngine;
using static Qy.CSceneManager;

namespace Qy
{
    //子游戏提供给frame的接口
    public interface ISubHandle
    {
        //子游戏是否 使用frame的window_sub_game_btn
        bool b_use_frame_window_sub_game_btn();

        //处理子游戏 桌子状态 -- 影响sub_game_btn (子游戏button: 金币场换桌, 金币场继续游戏, 返回大厅等)
        void HandleTableStatus(int status, Proto.TableMode table_mode);
    }


    /*
     * 类名类名: RoomInfoManager
     * 简要描述: 房间信息管理类
     * 详细描述: 1. frame与子游戏的消息接口已经通过ListenMessage(CSceneManager.UIMsg_Sub msg)完成了.
     *          2. 但是为了简化子游戏, frame完成了一些通用ui, 并提供给子游戏使用. 比如window_sub_player, window_sub_game_btn, window_sub_setting等
     *             但是提供的这些基础ui有时候并不能胜任子游戏的ui需求. 因此frame需要知道子游戏是使用这些基础ui, 还是自己重新编写ui. (子游戏通过ISubHandle.b_use_frame_*告诉frame)
     *          3. 对于<2> -- frame提供的单个ui, 子游戏有2种情形 1)子游戏完全不使用frame的ui; 2)子游戏部分使用frame的ui
     *             如果是部分使用, 那么子游戏需要继承frame ui的代码, 然后自己重载, 并额外附加ui. 繁琐不说, 后期不易维护.
     *             因此建议 子游戏要么完全使用frame的ui, 要么把frame的code和ui-prefab copy一份, 修改获得想要的
     * 修 改 人: 王成庆
     */
    public class RoomManager : ISubHandle
    {
        public Proto.TableMode TableMode = 0;

        public bool b_use_frame_window_sub_game_btn() { return true; }

        #region 对外接口 -- 加载通用ui for 子游戏
        public void load_common_windows_for_sub()
        {
            var sub_window = GameApp.Instance().SceneMgr.GetSubSceneIns() as ISubHandle;
            if (sub_window == null)
            {
                Debug.LogError("load_common_windows_for_sub fail. get sub_window fail");
                return;
            }

            //加载 设置面板
            GameApp.Instance().SceneMgr.Open(WinEnum.Win_Sub_Setting);

            //加载 sub_game_btn
            if (sub_window.b_use_frame_window_sub_game_btn()) GameApp.Instance().SceneMgr.Open(WinEnum.Win_Sub_GameBtn);
        }
        #endregion

        #region 对外接口 -- 玩家信息
        public void HandleUser(Proto.UserInfo user)
        {
            var sub_window = GameApp.Instance().SceneMgr.GetSubSceneIns() as ISubHandle;
            if (sub_window == null)
            {
                Debug.LogError("HandleUser fail. get sub_window fail");
                return;
            }

            //更新 window_sub_game_btn
            Proto.UserStatusL status_l = (Proto.UserStatusL)user.Room.UserStatusL;
            Proto.UserStatusH status_h = (Proto.UserStatusH)user.Room.UserStatusH;
            if (user.Base.Uid == GameApp.Instance().PlayerManager.FindMe().Base.Uid)
            {
                mySChairID = user.Room.Chairid;

                var ins_btns = GameApp.Instance().SceneMgr.GetIns(WinEnum.Win_Sub_GameBtn) as window_sub_game_btn;
                if (sub_window.b_use_frame_window_sub_game_btn())
                {
                    if (ins_btns == null)
                    {
                        Debug.LogError("window_sub_game_btn is null");
                    }
                    else
                    {
                        ins_btns.Handle(status_l);
                    }
                }
            }

            //通知子游戏
            GameApp.Instance().SceneMgr.SendSubSceneMessage(user);
        }
        #endregion


        #region 对外接口 -- 桌子状态
        public void HandleTableStatus(int status, Proto.TableMode table_mode)
        {
            //更新 window_sub_game_btn
            var sub_window = GameApp.Instance().SceneMgr.GetSubSceneIns() as ISubHandle;
            if (sub_window == null)
            {
                Debug.LogError("HandleTableStatus fail. get sub_window fail");
                return;
            }

            if (!sub_window.b_use_frame_window_sub_game_btn())
            {
                sub_window.HandleTableStatus(status, table_mode);
            }
            else
            {
                BDebug.Log("HandleTableStatus frame");
                var ins_btns = GameApp.Instance().SceneMgr.GetIns(WinEnum.Win_Sub_GameBtn) as window_sub_game_btn;
                if (ins_btns == null)
                {
                    Debug.LogError("window_sub_game_btn is null");
                }
                else
                {
                    ins_btns.HandleTableStatus(status, table_mode);
                }
            }
        }
        #endregion


        #region 对外接口 视图椅子转换
        //mySChairID 在玩家进入子游戏的时候, server会先发送自身数据给client, 之后再发送其他玩家数据
        //因此这里的mySChairID的正确性是由 server的发送顺序来保证的
        private int mySChairID = -1; //自身 服务器视图
        public int chair_count = -1;
        //座位转视图 服务器视图转客户端
        public ushort ToCView(uint chairid)
        {
            return ToCView((int)chairid);
        }
        public ushort ToCView(ushort chairid)
        {
            return ToCView((int)chairid);
        }
        public ushort ToCView(int chairid)
        {
            if (mySChairID == -1)
            {
                BDebug.LogError("mySChairID is invalid");
                return 0;
            }

            byte wViewChairID = (byte)((chairid - mySChairID + chair_count));
            byte client_chair = (byte)(wViewChairID % chair_count);

            return client_chair;
        }

        #endregion
    }
}