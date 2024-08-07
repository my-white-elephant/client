using System.IO;
using BDFramework;
using BDFramework.VersionController;
using BDFramework.ResourceMgr;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Text;
using BDFramework.Core.Tools;
using BDFramework.Configure;

// TODO 如果未处于wifi, 则弹出界面, 让用户选择是否下载

//step 1. 移动资源
//step 2. 热更资源
//step 3. 启动BDLauncher.Inst.Launch(m_kindid);
//step 4. 执行回调
public class Launch : MonoBehaviour
{
    private Transform obj_loading_bar;
    private Image img_loading_bar;
    private Text text_loading_bar;

    /// <summary>
    /// 开始
    /// </summary>
    void Start()
    {
        //节点发现
        obj_loading_bar = transform.Find("Top/loading_bar");
        img_loading_bar = transform.Find("Top/loading_bar/vica").GetComponent<Image>();
        text_loading_bar = transform.Find("Top/loading_bar/Text").GetComponent<Text>();

        /*
        //测试使用, 删除persistent path
        var cachedir = IPath.Combine(Application.persistentDataPath, BDApplication.GetPlatformPath(Application.platform));
        if (Directory.Exists(cachedir))
        {
            Directory.Delete(cachedir, true);
        }
        */

        //将StreamAssert目录下的文件 move to Persist目录
        Streaming2Persist();
    }

    #region 辅助函数 更新Persist资源
    //将StreamAssert目录下的文件 移动至 Persist目录
    private void Streaming2Persist()
    {
        BDebug.Log("hotfix step1: Streaming2Persist", Color.green);

        //先判断StreamingAsset下是否有热更资源.  如果没有, 直接执行HotFix
        var sa = ZString.Format("{0}/{1}", Application.streamingAssetsPath, BApplication.GetPlatformPath(Application.platform));
        if (!File.Exists(sa))
        {
            BDebug.Log("not exist " + sa, Color.green);
            HotFix();
            return;
        }

        //如果有热更资源, 先执行Streaming2Persist, 再执行HotFix
        var url = GetStreamingAssetPath();
        float totalSize = -1;
        float curDoanloadSize = -1;
        BResources.StartAssetsVersionControl(UpdateMode.CompareWithRepair, url, null, (curDownload, allDownloadList) =>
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

            //loading bar
            img_loading_bar.fillAmount = (curDoanloadSize / totalSize) / 2;
            text_loading_bar.text = string.Format("正在解压资源 {0} / {1}", Num2NetString(curDoanloadSize), Num2NetString(totalSize));
            obj_loading_bar.gameObject.SetActive(true);

            BDebug.Log(text_loading_bar.text, "green");
        },
            (status, msg) =>
            {
                //下载状态
                switch (status)
                {
                    case AssetsVersionController.RetStatus.Success:
                    {
                        //loading bar
                        img_loading_bar.fillAmount = 0.5f;
                        this.text_loading_bar.text = "资源解压完成";

                        //下载完毕之后, 删除StreamingAsset目录内容, 减少资源占用
                        if (Directory.Exists(Application.streamingAssetsPath))
                        {
                            Directory.Delete(Application.streamingAssetsPath, true);
                            BDebug.Log("del " + Application.streamingAssetsPath, Color.green);
                        }

                        //Streaming2Persist() 完毕之后, 再调用HotFix
                        HotFix();
                        break;
                    }
                    case AssetsVersionController.RetStatus.Error:
                    {
                        //错误
                        this.text_loading_bar.text = msg;
                        break;
                    }
                }
            });
    }

    //将热更服务器目录下的文件 copy to  Persist目录
    private void HotFix()
    {
        BDebug.Log("hotfix step2: HotFix from hotfix-server", Color.green);

        var url = GetRemoteHotFixPath();
        if (string.IsNullOrEmpty(url))
        {
            BDebug.Log("not exist " + url, Color.green);
            BDLauncher.Inst.Launch();
            Destroy(obj_loading_bar.gameObject);
            return;
        }

        float totalSize = -1;
        float curDoanloadSize = -1;
        BResources.StartAssetsVersionControl(UpdateMode.CompareWithRepair, url, "0", (curDownload, allDownloadList) =>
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

            //loading bar
            img_loading_bar.fillAmount = curDoanloadSize / totalSize + 0.5f;
            text_loading_bar.text = string.Format("正在下载更新 {0} / {1}", Num2NetString(curDoanloadSize), Num2NetString(totalSize));
            obj_loading_bar.gameObject.SetActive(true);

            BDebug.Log(text_loading_bar.text, "red");
        },
            (status, msg) =>
            {
                //下载状态
                switch (status)
                {
                    case AssetsVersionController.RetStatus.Success:
                    {
                        //loading bar
                        img_loading_bar.fillAmount = 1.0f;
                        this.text_loading_bar.text = "资源下载完毕";

                        //启动
                        //BDLauncher.Inst.Launch(this.GetType().Assembly.GetTypes(), GameLogicCLRBinding.Bind);
                        BDLauncher.Inst.Launch();
                        //
                        Destroy(obj_loading_bar);
                        break;
                    }
                    case AssetsVersionController.RetStatus.Error:
                    {
                        //错误
                        this.text_loading_bar.text = msg;
                        break;
                    }
                }
            });
    }
    #endregion

    #region 辅助函数 KB转MB, GB
    //根据大小自动转为 mb gb
    private string Num2NetString(float num)
    {
        string rs = null;
        if (num < 1024)  //KB
        {
            rs = num.ToString("#0.0") + "KB";
        }
        else if ((num >= 1024) && (num < 1024 * 1024)) //M
        {
            rs = (num / 1024).ToString("#0.0") + "M";
        }
        else if ((num >= 1024 * 1024) && (num < 1024 * 1024 * 1024)) //G
        {
            rs = (num / (1024 * 1024)).ToString("#0.0") + "G";
        }

        return rs;
    }
    private string Num2NetString(long num)
    {
        return Num2NetString((float)num);
    }
    #endregion

    #region 辅助函数 获取StreamingAsset path
    //获取本地url地址 -- www使用
    private string GetStreamingAssetPath()
    {
        string path = "";

#if UNITY_EDITOR
        path = "file://";
#elif UNITY_ANDROID && !UNITY_EDITOR

#elif UNITY_IPHONE && !UNITY_EDITOR
            path = "file://";
#elif UNITY_STANDLONE_WIN || UNITY_STANDALONE_OSX
            path = "file://";
#endif
        path += Application.streamingAssetsPath;
        return path;
    }

    //获取远端 热更路径
    private static string GetRemoteHotFixPath()
    {
        var config = GameConfigManager.Inst.GetConfig<Qy.Config.ServerConfigProcessor.Config>();

        if (string.IsNullOrEmpty(config.FileServerUrl))
        {
            return null;
        }
        else
        {
            return "http://" + config.FileServerUrl + ":" + config.FileServerPort;
        }
    }
    #endregion
}
