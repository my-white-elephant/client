using UnityEngine;
using BDFramework.UFlux;
using UnityEngine.UI;

namespace Qy
{

    [UI((int)WinEnum.Win_Login, "0/Windows/window_login")]
    public class window_login : AWindow
    {
        //微信登录
        [TransformPath("btn_group/btn_wechat")]
        private Button btn_wechat;
        //账号登录
        [TransformPath("btn_group/btn_account")]
        private Button btn_account;
        //游客登录
        [TransformPath("btn_group/btn_temp")]
        private Button btn_temp;

        public window_login(string path) : base(path)
        {

        }

        public override void Init()
        {
            /*
            //子窗口 脚本注册
            var trans = this.Transform.Find("ui_account_logon");
            var subWin = new Sub_Account_Logon(trans);
            //RegisterSubWindow((int)0, subWin);
            */

            btn_wechat.onClick.AddListener(Utility.AuthAndShare.Auth);
            btn_account.onClick.AddListener(delegate () { Debug.Log("暂时不开放"); });
            btn_temp.onClick.AddListener(delegate ()
            {

                SurfaceLoading.Loading("努力登录中");
                PlayerPrefs.SetInt(GlobalConst.Settings.AccountType, 2);//游客登录
            PlayerPrefs.SetString(GlobalConst.Settings.TempAccount,Utility.MacAddress.GetMacAddress());

            //消息发送
            Proto.SubVisitorLogin subData = new Proto.SubVisitorLogin();
                subData.MacAddress = Utility.MacAddress.GetMacAddress();

            //发送SUB信息
            GameApp.Instance().net.SendToSvr(Proto.MainCommand.KLogin, Proto.SubCommandLogin.KSubVisitorLogin, subData);
            });
        }
    }
}