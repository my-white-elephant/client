using System;
using System.Collections;
using UnityEngine;
using cn.sharesdk.unity3d;
using BDFramework.Configure;

namespace Qy.Utility
{
    public class AuthAndShare
    {
        #region 成员变量
        static private ShareSDK ssdk = null;                  //确保挂载对象上只会有一个脚本
        static private AuthAndShare _instance = null;         //确保挂载对象上只会有一个脚本

        private ShareContent contect = new ShareContent();    //分享内容
        #endregion

#if UNITY_IPHONE
    /*

    //魔窗 获取参数
    [DllImport ("__Internal")]
    static private extern int _GetProtyIDFromIOS();

    [DllImport ("__Internal")]
    static private extern int _GetRoomIDFromIOS();
    */
#endif

        //平台登录按钮 调用此接口
        static public void Auth()
        {
            if (_instance == null)
            {
                _instance = new AuthAndShare();
            }
            if (ssdk == null)
            {
                ssdk = GameObject.Find("UIRoot").GetComponent<ShareSDK>();

                //加载并显示预制体
                _instance.Init();
            }

            //授权认证
            _instance.Auth_P();
        }

        //平台登录 取消授权
        static public void CancelAuth()
        {
            if (ssdk != null)
            {
                ssdk.CancelAuthorize(PlatformType.WeChat);
            }
        }

        //1. 代理绑定  2. 一键入局
        static public void GetUserInfoFromJar()
        {
            if (_instance == null)
            {
                _instance = new AuthAndShare();
            }
            if (ssdk == null)
            {
                ssdk = GameObject.Find("UIRoot").GetComponent<ShareSDK>();

                //加载并显示预制体
                _instance.Init();
            }

            //授权认证
            _instance.GetUserInfoFromJar_P();
        }

        #region 初始化
        private void Init()
        {
            ssdk.authHandler += AuthResultHandler;
            ssdk.showUserHandler += GetUserResultHandler;
            ssdk.shareHandler += ShareResultHandler;
            //GetShareContent();
        }
        #endregion

        #region 授权/获得用户信息
        //平台登录按钮 调用此接口
        private void Auth_P()
        {
#if UNITY_ANDROID
        //GetUserInfoFromJar();
#endif

#if UNITY_IPHONE
        try
        {
            int iProxyID = 0;// _GetProtyIDFromIOS();
            int iRoomid = 0;// _GetRoomIDFromIOS();

            //GameApp.Instance().RoomManager.TableId = (UInt32)iRoomid;
            GameApp.Instance().PlayerManager.ProxyID = (UInt32)iProxyID;      
        }
        catch
        {
            Debug.Log("魔窗for ios 获取失败");
        }

#endif
            bool isAuthoried = ssdk.IsAuthorized(PlatformType.WeChat);

            if (isAuthoried)//如果已授权
            {
                ssdk.GetUserInfo(PlatformType.WeChat);
            }
            else//未授权
            {
                ssdk.Authorize(PlatformType.WeChat);
            }

            PlayerPrefs.SetInt(GlobalConst.Settings.AccountType, 3);//记录登录模式为微信登录
        }


        //1. 代理绑定  2. 一键入局  (魔窗功能)
        private void GetUserInfoFromJar_P()
        {
            try
            {
                /*单实例化 -- 需要激活activity
                AndroidJavaClass jc = new AndroidJavaClass("com.quyou.tielinmajang.SplashActivity");

                AndroidJavaObject ao = jc.CallStatic<AndroidJavaObject>("getInstance");

                int iRoomid = ao.Call<int>("GetUserInfo");
                int iProxyID = ao.Call<int>("GetUserProxyInfo");
                */


                /*静态方法  -- 需要激活activity
                AndroidJavaClass jc = new AndroidJavaClass("com.quyou.tielinmajang.SplashActivity");


                int iRoomid = jc.CallStatic<int>("GetUserInfo");
                int iProxyID = jc.CallStatic<int>("GetUserProxyInfo");
                */


                /* 激活SplashActivity
                AndroidJavaClass jc = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                AndroidJavaObject currentActivity = jc.GetStatic<AndroidJavaObject>("currentActivity");

                AndroidJavaClass jo = new AndroidJavaClass("com.quyou.tielinmajang.SplashActivity");
                jo.CallStatic("Call", currentActivity);

                AndroidJavaObject ao = jo.CallStatic<AndroidJavaObject>("getInstance");


                int iRoomid = ao.Call<int>("GetUserInfo");
                int iProxyID = ao.Call<int>("GetUserProxyInfo");
                */

                //1. 如果隐式的能 获取到， 则使用隐式的\
                bool bIsNeed2 = false; //是否需要显示读取, 默认为false
                AndroidJavaClass jsc = new AndroidJavaClass("com.quyou.tielinmajang.SplashSecondActivity");
                int iRoomid = jsc.CallStatic<int>("GetUserInfo");
                int iProxyID = jsc.CallStatic<int>("GetUserProxyInfo");

                int iFlag1 = jsc.CallStatic<int>("GetFlag1");
                int iFlag2 = jsc.CallStatic<int>("GetFlag2");

                if ((0 == iRoomid) &&
                    (0 == iProxyID) &&
                    (0 == iFlag1) &&
                    (0 == iFlag2))
                {
                    bIsNeed2 = true;
                }

                //2. 如果隐式的无法获取， 则使用显示的
                if (bIsNeed2)
                {
                    AndroidJavaClass jc = new AndroidJavaClass("com.quyou.tielinmajang.SplashActivity");
                    AndroidJavaObject ao = jc.CallStatic<AndroidJavaObject>("getInstance");

                    iRoomid = ao.Call<int>("GetUserInfo");
                    iProxyID = ao.Call<int>("GetUserProxyInfo");

                    iFlag1 = ao.Call<int>("GetFlag1");
                    iFlag2 = ao.Call<int>("GetFlag2");
                }


                UInt32 uiRoomid = (UInt32)iRoomid;
                UInt32 uiProxyID = (UInt32)iProxyID;

                //GameApp.Instance().RoomManager.TableId = uiRoomid;
                GameApp.Instance().PlayerManager.ProxyID = uiProxyID;
            }
            catch (Exception e)
            {
                //FKLable.text = e.Message.ToString();
            }
        }


        //授权回调/获取用户信息
        private void AuthResultHandler(int reqID, ResponseState state, PlatformType type, Hashtable data)
        {
            if (state == ResponseState.Success)
            {
                Debug.Log("sharesdk AuthResultHandler Success ");
                ssdk.GetUserInfo(type);
            }
            else if (state == ResponseState.Fail)
            {
#if UNITY_ANDROID
            Debug.Log("sharesdk AuthResultHandler faile = " + data["stack"] + "; error msg = " + data["msg"]);
#elif UNITY_IPHONE
			Debug.Log ("fail! error code = " + data["error_code"] + "; error msg = " + data["error_msg"]);
#endif
            }
            else if (state == ResponseState.Cancel)
            {
                Debug.Log("sharesdk AuthResultHandler Cancel");
                //PlayerPrefs.SetInt(GlobalConst.Settings.AccountType, 0);
            }

        }
        //获取用户信息回调
        private void GetUserResultHandler(int reqID, ResponseState state, PlatformType type, Hashtable data)
        {
            if (state == ResponseState.Success)
            {
                Debug.Log("sharesdk GetUserSuccess  " + MiniJSON.jsonEncode(data));
                if (type == PlatformType.WeChat)
                {
                    string openid = data["openid"].ToString();
                    string nickname = data["nickname"].ToString();
                    string sex = data["sex"].ToString();
                    string province = data["province"].ToString();
                    string city = data["city"].ToString();
                    string country = data["country"].ToString();
                    string headimgurl = data["headimgurl"].ToString();
                    string unionid = data["unionid"].ToString();

                    //将此次微信登录的用户信息存储到本地
                    PlayerPrefs.SetString("openid", openid);
                    PlayerPrefs.SetString("nickname", nickname);
                    PlayerPrefs.SetString("sex", sex);
                    PlayerPrefs.SetString("headimgurl", headimgurl);

                    /* TODO(wcq) 补充第三方登陆
                    STR_SUB_CL_LOGON_PLATFORM register = new STR_SUB_CL_LOGON_PLATFORM();
                    register.DwProxyID = GameApp.Instance().PlayerManager.ProxyID;
                    register.SzOpenID = openid;
                    register.SzUnionID = unionid;
                    register.SzNickName = nickname;
                    register.CbGender = byte.Parse(sex);
                    register.StrHeadUrl = headimgurl;
                    register.SzMachineID = SystemInfo.deviceUniqueIdentifier; //获取机器唯一标识

                    GameApp.Instance().net.SendToSvr(MainCMD.Logon, SubCMDLogon.SubLoginPlatform, register);
                    */
                }
            }
            else if (state == ResponseState.Fail)
            {
#if UNITY_ANDROID
            Debug.Log("sharesdk GetUser fail = " + data["stack"] + "; error msg = " + data["msg"]);
#elif UNITY_IPHONE
			 Debug.Log ("fail! error code = " + data["error_code"] + "; error msg = " + data["error_msg"]);
#endif
            }
            else if (state == ResponseState.Cancel)
            {
                Debug.Log("sharesdk GetUser Cancel");
                //PlayerPrefs.SetInt(GlobalConst.Settings.AccountType, 0);
            }
        }
        #endregion

        #region 分享
        //获得分享内容
        private void GetShareContent()
        {

            string strText = "";
            string strUrl = "";
            UInt32 roomId = 0; //TODONOW = GameApp.Instance().RoomManager.TableId;
            UInt32 proxyID = 0; // TODONOW  (GameApp.PlayerManager.FindMe() != null) ? (GameApp.PlayerManager.FindMe().AgentID) : (0);

            if (roomId != 0)
            {
                strText = "房号 :" + roomId + " 聚闲庄，随时随地约上三五好友玩起来！亲，大家都在玩，就等你！";
                strUrl = string.Format("https://a31sjc.mlinks.cc/Adr6?roomid={0}&proxyid={1}", roomId, proxyID);
            }
            else
            {
                strText = "聚闲庄，随时随地约上三五好友玩起来！亲，大家都在玩，就等你了！";
                strUrl = string.Format("https://a31sjc.mlinks.cc/Adr6?roomid={0}&proxyid={1}", 0, proxyID);
            }

            //设置分享内容的text  
            contect.SetText(strText);
            //设置分享内容的本地图片;如果想加载网络上的图片,可以使用content.SetImageUrl(string URL)方法来设置图片  

            string path = GetRemoteHotFixPath() + "icon_48.png";

            contect.SetImagePath(path);
            //设置分享所链接到的网页地址  
            contect.SetUrl(strUrl);
            //设置分享的标题  
            contect.SetTitle("聚闲庄");//可根据需要修改
                                    //设置分享的内容  
                                    //ContentType.Auto为根据以上设置自动设置类型  
                                    //也可以ContentType.Image/ContentType.Music/ContentType.Video......等等来自己设置分享的类型   
            contect.SetShareType(ContentType.Webpage);//要想分享成链接  必须要绕过 微信
        }

        //分享给微信好友
        public void Share()
        {
            GetShareContent();
            //分享微信
            ssdk.ShareContent(PlatformType.WeChat, contect);
        }
        //只分享一张战绩图，来源：BtnClick_share
        public void SharePictures()
        {
            CaptureScreenshot2(new Rect(Screen.width * 0f, Screen.height * 0f, Screen.width * 1f, Screen.height * 1f));
            ShareContent content = new ShareContent();
            content.SetShareType(ContentType.Image);
            content.SetImagePath(Application.persistentDataPath + "/Screenshot.png");
            ssdk.ShareContent(PlatformType.WeChat, content);

        }
        //只分享一张战绩图
        Texture2D CaptureScreenshot2(Rect rect)
        {
            // 先创建一个的空纹理，大小可根据实现需要来设置  
            Texture2D screenShot = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGB24, false);

            // 读取屏幕像素信息并存储为纹理数据，  
            screenShot.ReadPixels(rect, 0, 0);
            screenShot.Apply();

            // 然后将这些纹理数据，成一个png图片文件  
            byte[] bytes = screenShot.EncodeToPNG();
            string filename = Application.persistentDataPath + "/Screenshot.png";
            System.IO.File.WriteAllBytes(filename, bytes);
            Debug.Log(string.Format("截屏了一张图片: {0}", filename));

            // 最后，我返回这个Texture2d对象，这样我们直接，所这个截图图示在游戏中，当然这个根据自己的需求的。  
            return screenShot;
        }

        //分享到朋友圈
        public void ShareMoment()
        {
            ssdk.ShareContent(PlatformType.WeChatMoments, contect);
        }



        //分享结果回调
        private void ShareResultHandler(int reqID, ResponseState state, PlatformType type, Hashtable data)
        {

            if (state == ResponseState.Success)
            {
                Debug.Log("shareSuccess");
            }
            if (state == ResponseState.Fail)
            {
                Debug.Log("shareFail");
            }
            if (state == ResponseState.Cancel)
            {
                Debug.Log("shareCancel");
            }
        }

        #endregion

        #region 获取远端地址
        //获取远端 热更路径
        public static string GetRemoteHotFixPath()
        {
            var config = GameConfigManager.Inst.GetConfig<Qy.Config.ServerConfigProcessor.Config>();
            return "http://" + config.FileServerUrl + ":" + config.FileServerPort;
        }
        #endregion
    }
}