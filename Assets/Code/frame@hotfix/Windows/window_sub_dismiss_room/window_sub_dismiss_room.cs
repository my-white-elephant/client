using UnityEngine;
using BDFramework.UFlux;
using System.Collections.Generic;

namespace Qy
{
    [UI((int)WinEnum.Win_Sub_DissmissRoom, "0/Windows/window_sub_dismiss_room")]
    public class window_sub_dismiss_room : AWindow
    {
        public window_sub_dismiss_room(string path) : base(path)
        {

        }

        /*
        #region 成员变量
        [TransformPath("bg_Dismiss/btn_Close")]
        private UIButton btn_close;             //关闭

        [TransformPath("bg_Dismiss/btn_Sure")]
        private UIButton btn_Sure;              //同意 按钮
        [TransformPath("bg_Dismiss/btn_Cancel")]
        private UIButton btn_Cancel;            //不同意 按钮

        [TransformPath("bg_Dismiss/grid_player")]
        private Transform grid_player;         //玩家grid
        [TransformPath("player_item")]
        public Transform player_item_prefab;   //玩家tiem预制体

        Dictionary<int, GameObject> m_players = new Dictionary<int, GameObject>();
        #endregion

        public window_sub_dismiss_room(string path) : base(path)
        {

        }

        public override void Init()
        {
            //MyUIEventListener.MyGet(btn_close.gameObject).onClick += OnClickClose;
            //MyUIEventListener.MyGet(btn_Sure.gameObject).onClick += OnAgreeDismissRoom;
            //MyUIEventListener.MyGet(btn_Cancel.gameObject).onClick += OnDisAgreeDismissRoom;

            //清空grid
            for (int i = 0; i < grid_player.transform.childCount; i++)
            {
                grid_player.transform.GetChild(i).gameObject.SetActive(false);
                GameObject.Destroy(grid_player.transform.GetChild(i).gameObject);
            }
        }

        #region 事件响应函数
        private void OnClickClose(GameObject obj)
        {
            this.Close();
        }
        //同意解散房间
        private void OnAgreeDismissRoom(GameObject obj)
        {
            StrSubVoteDissRoom disRoom = new StrSubVoteDissRoom();
            disRoom.CbAgree = 1;
            GameApp.Instance().net.SendToSvr( MainCMD.Room, SubCMDRoom.SubVoteDissRoom, disRoom);

            btn_Sure.gameObject.SetActive(false);
            btn_Cancel.gameObject.SetActive(false);
        }

        //拒绝解散房间
        private void OnDisAgreeDismissRoom(GameObject obj)
        {
            StrSubVoteDissRoom disRoom = new StrSubVoteDissRoom();
            disRoom.CbAgree = 0;
            GameApp.Instance().net.SendToSvr( MainCMD.Room, SubCMDRoom.SubVoteDissRoom, disRoom);

            btn_Sure.gameObject.SetActive(false);
            btn_Cancel.gameObject.SetActive(false);
        }
        #endregion

        #region cmd消息处理
        //单人表决是否解散房间
        public void On_CMD_GR_FRAME_VOTE_DISMISS(StrCmdBdVoteDissRoom cmd)
        {
            //如果不存在, 则创建
            GameObject player_item = null;
            if(m_players.ContainsKey((int) cmd.Player.DwUserID ))
            {
                player_item = m_players[(int)cmd.Player.DwUserID];
            }
            if(player_item == null) 
            {
                player_item = NGUITools.AddChild(grid_player.gameObject, player_item_prefab.gameObject);

                player_item.transform.Find("lb_Name").GetComponent<UILabel>().text = cmd.Player.SzNickName;
                player_item.transform.Find("sp_status").GetComponent<UISprite>().spriteName = "wait";

                //是否发起者
                bool bApply = (cmd.Player.Chairid == cmd.CbApplyChair);
                player_item.transform.Find("sp_applay").GetComponent<UISprite>().gameObject.SetActive(bApply);
                var sp_image = player_item.transform.Find("sp_HeadImage").GetComponent<UITexture>();
    //            IEnumeratorTool.StartCoroutine(LoadWebImage.LoadImage(cmd.Player.SzHeadUrl, sp_image));

                //刷新
                grid_player.gameObject.GetComponent<UIGrid>().enabled = true;

                m_players.Add((int)cmd.Player.DwUserID, player_item);
            }

            //如果是自己, 表决之后, 把按钮隐藏
            if(cmd.Player.DwUserID == GameApp.Instance().PlayerManager.FindMe().DwUserID)
            {
                if((cmd.CbAgree == 0) || (cmd.CbAgree == 1))
                {
                    btn_Sure.gameObject.SetActive(false);
                    btn_Cancel.gameObject.SetActive(false);
                }
            }

            if (cmd.CbAgree == 1)//同意
            {
                player_item.transform.Find("sp_status").GetComponent<UISprite>().spriteName = "agree";
            }
            else if (cmd.CbAgree == 0)//拒绝
            {
                player_item.transform.Find("sp_status").GetComponent<UISprite>().spriteName = "jujue";
            }
        }
        #endregion
        */
    }
}