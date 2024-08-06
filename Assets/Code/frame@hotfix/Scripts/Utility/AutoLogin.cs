using System;
using UnityEngine;

namespace Qy.Utility
{
    /* 自动登录
     * 优先级:
     * 1. 认证过之后 微信登录
     * 2. 获取微信认证
     * 3. 账号密码登录
     */
    public class AutoLogin
    {
        static public void Login()
        {
            if (PlayerPrefs.GetInt(GlobalConst.Settings.AccountType) == 0)
            {
                GameApp.Instance().SceneMgr.Open(WinEnum.Win_Login);
                return;
            }
            else if (PlayerPrefs.GetInt(GlobalConst.Settings.AccountType) == 1)//账号登录
            {
                string account = PlayerPrefs.GetString(GlobalConst.Settings.Account);
                string password = PlayerPrefs.GetString(GlobalConst.Settings.Password);
                if (!String.IsNullOrEmpty(account))//账号登录判断
                {
                    SurfaceLoading.Loading("努力自动账号登录中");
                    On_SUB_CL_LOGON_ACCOUNTS(account, password, true);
                }
                else
                {
                    GameApp.Instance().SceneMgr.Open(WinEnum.Win_Login);
                }
            }
            else if (PlayerPrefs.GetInt(GlobalConst.Settings.AccountType) == 2) //游客登录
            {
                string account = PlayerPrefs.GetString(GlobalConst.Settings.TempAccount);
                if (!String.IsNullOrEmpty(account))//账号登录判断
                {
                    SurfaceLoading.Loading("努力自动游客登录中");

                    //消息发送
                    Proto.SubVisitorLogin subData = new Proto.SubVisitorLogin();
                    subData.MacAddress = account;
                    GameApp.Instance().net.SendToSvr(Proto.MainCommand.KLogin, Proto.SubCommandLogin.KSubVisitorLogin, subData);
                }
                else
                {
                    GameApp.Instance().SceneMgr.Open(WinEnum.Win_Login);
                }
            }
            else if (PlayerPrefs.GetInt(GlobalConst.Settings.AccountType) == 3) //微信登录
            {
                AuthAndShare.Auth();
            }
        }

        static private void On_SUB_CL_LOGON_ACCOUNTS(string account, string pass, bool save)
        {
            /*
            STR_SUB_CL_LOGON_ACCOUNTS subData = new STR_SUB_CL_LOGON_ACCOUNTS();
            subData.SzMachineID = MacAddress.GetMacAddress();
            subData.SzAccounts = account;
            subData.SzPassword = pass; // MD5Util.GetMD5Hash(pass); TODONOW 暂时注释掉
            subData.DwProxyID = GameApp.Instance().PlayerManager.ProxyID;

            //发送SUB信息
            GameApp.Instance().net.SendToSvr(MainCMD.Logon, SubCMDLogon.SubLoginAccount, subData);
            */
        }
    }
}
