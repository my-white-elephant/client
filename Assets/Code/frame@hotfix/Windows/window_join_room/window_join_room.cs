using UnityEngine;
using BDFramework.UFlux;
using System;

namespace Qy
{
    [UI((int)WinEnum.Win_JoinRoom, "0/Windows/window_join_room")]
    public class window_join_room : AWindow
    {
        public window_join_room(string path) : base(path)
        {

        }

        /*
        [TransformPath("front_panel/joinRoom/btn_close")]
        private UIButton btn_close;             //关闭

        [TransformPath("front_panel/joinRoom/num/0")]
        private UIButton btn_0;                
        [TransformPath("front_panel/joinRoom/num/1")]
        private UIButton btn_1;               
        [TransformPath("front_panel/joinRoom/num/2")]
        private UIButton btn_2;            
        [TransformPath("front_panel/joinRoom/num/3")]
        private UIButton btn_3;            
        [TransformPath("front_panel/joinRoom/num/4")]
        private UIButton btn_4;            
        [TransformPath("front_panel/joinRoom/num/5")]
        private UIButton btn_5;             
        [TransformPath("front_panel/joinRoom/num/6")]
        private UIButton btn_6;            
        [TransformPath("front_panel/joinRoom/num/7")]
        private UIButton btn_7;            
        [TransformPath("front_panel/joinRoom/num/8")]
        private UIButton btn_8;             
        [TransformPath("front_panel/joinRoom/num/9")]
        private UIButton btn_9;           
        [TransformPath("front_panel/joinRoom/num/re")]
        private UIButton btn_re;                //重新输入
        [TransformPath("front_panel/joinRoom/num/del")]
        private UIButton btn_del;               //退格

        [TransformPath("front_panel/joinRoom/roomID")]
        public Transform roomID;              

        private string strRoomID = "";
        private UILabel[] lbsNum = new UILabel[6];

        public window_join_room(string path) : base(path)
        {

        }

        public override void Init()
        {
            //MyUIEventListener.MyGet(btn_close.gameObject).onClick += OnClickClose;

            //MyUIEventListener.MyGet(btn_0.gameObject).onClick += Get0;
            //MyUIEventListener.MyGet(btn_1.gameObject).onClick += Get1;
            //MyUIEventListener.MyGet(btn_2.gameObject).onClick += Get2;
            //MyUIEventListener.MyGet(btn_3.gameObject).onClick += Get3;
            //MyUIEventListener.MyGet(btn_4.gameObject).onClick += Get4;
            //MyUIEventListener.MyGet(btn_5.gameObject).onClick += Get5;
            //MyUIEventListener.MyGet(btn_6.gameObject).onClick += Get6;
            //MyUIEventListener.MyGet(btn_7.gameObject).onClick += Get7;
            //MyUIEventListener.MyGet(btn_8.gameObject).onClick += Get8;
            //MyUIEventListener.MyGet(btn_9.gameObject).onClick += Get9;
            //MyUIEventListener.MyGet(btn_re.gameObject).onClick += ReInput;
            //MyUIEventListener.MyGet(btn_del.gameObject).onClick += Backspace;

            //将UILabel[] lbsNum 与 GameObject roomID绑定
            for (int i = 0; i < lbsNum.Length; i++)
            {
                lbsNum[i] = roomID.transform.Find(i.ToString()).GetComponent<UILabel>();
            }

            //初始化数据
            foreach (UILabel item in lbsNum)
            {
                item.text = "";
            }
            strRoomID = "";
        }

        #region 按钮响应函数
        private void OnClickClose(GameObject obj)
        {
            this.Close();
        }

        private void Get0(GameObject obj)
        {
            if (strRoomID.Length < 6)
            {
                strRoomID += 0;
                reFlash();
            }
        }
        private void Get1(GameObject obj)
        {
            if (strRoomID.Length < 6)
            {
                strRoomID += 1;
                reFlash();
            }
        }
        private void Get2(GameObject obj)
        {
            if (strRoomID.Length < 6)
            {
                strRoomID += 2;
                reFlash();
            }
        }
        private void Get3(GameObject obj)
        {
            if (strRoomID.Length < 6)
            {
                strRoomID += 3;
                reFlash();
            }
        }
        private void Get4(GameObject obj)
        {
            if (strRoomID.Length < 6)
            {
                strRoomID += 4;
                reFlash();
            }
        }
        private void Get5(GameObject obj)
        {
            if (strRoomID.Length < 6)
            {
                strRoomID += 5;
                reFlash();
            }
        }
        private void Get6(GameObject obj)
        {
            if (strRoomID.Length < 6)
            {
                strRoomID += 6;
                reFlash();
            }
        }
        private void Get7(GameObject obj)
        {
            if (strRoomID.Length < 6)
            {
                strRoomID += 7;
                reFlash();
            }
        }
        private void Get8(GameObject obj)
        {
            if (strRoomID.Length < 6)
            {
                strRoomID += 8;
                reFlash();
            }
        }
        private void Get9(GameObject obj)
        {
            if (strRoomID.Length < 6)
            {
                strRoomID += 9;
                reFlash();
            }
        }

        private void Backspace(GameObject obj)//退格
        {
            if (strRoomID.Length > 0)
            {
                strRoomID = strRoomID.Substring(0, strRoomID.Length - 1);
                reFlash();
            }
        }

        private void ReInput(GameObject obj)//重输
        {
            while (strRoomID.Length > 0)
            {
                strRoomID = strRoomID.Substring(0, strRoomID.Length - 1);
            }
            reFlash();
        }

        #endregion

        //SUB 发送事件
        private void reFlash()
        {
            //清空界面数据
            foreach (UILabel item in lbsNum)
            {
                item.text = "";
            }
            //获取strRoomID
            char[] charNum = strRoomID.ToCharArray();

            //刷新界面数据
            for (int i = 0; i < charNum.Length; i++)
            {
                lbsNum[i].text = charNum[i].ToString();
            }

            //发送SUB消息
            if (strRoomID.Length == 6)
            {
                //加入房间
                StrSubJoinFkRoom sub = new StrSubJoinFkRoom();
                sub.Tableid = UInt32.Parse(strRoomID);
                GameApp.Instance().net.SendToSvr(MainCMD.Game, SubCMDGame.SubJoinFkRoom, sub);
            }
        }
        */
    }
}