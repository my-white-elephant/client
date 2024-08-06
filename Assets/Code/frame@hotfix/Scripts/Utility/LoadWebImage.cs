using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Qy.Utility
{

    //加载web图像 (比如微信头像等)
    public class LoadWebImage //: MonoBehaviour
    {
        /*
        //加载头像
        static public IEnumerator LoadImage(string url, UITexture obj)
        {
            //1. 下载图片
            WWW www = new WWW(url);
            // 利用协程在下载结束之前不会执行下面的代码   分片执行
            yield return www;

            if(www.error != null)
            {
                Debug.Log("下载" + url + "失败 : " + www.error);
            }
            obj.mainTexture = www.texture;
        }

        //加载头像
        static public IEnumerator LoadImage(string url, UISprite obj)
        {
            //1. 下载图片
            WWW www = new WWW(url);
            // 利用协程在下载结束之前不会执行下面的代码   分片执行
            yield return www;

            if (www.error != null)
            {
                Debug.Log("下载" + url + "失败 : " + www.error);
            }
            obj.mainTexture = www.texture;
        }
        */

        static public IEnumerator LoadImage(string url, Image obj)
        {
            if (obj == null) yield break;

            var wr = UnityWebRequest.Get(url);
            DownloadHandlerTexture texDl = new DownloadHandlerTexture(true);
            wr.downloadHandler = texDl;
            yield return wr.SendWebRequest();
            if (wr.error != null)
            {
                Debug.Log("下载" + url + "失败 : " + wr.error);
            }

            var tex = texDl.texture;
            Sprite temp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0, 0));
            if (obj == null) yield break;
            obj.sprite = temp;
        }
    }
}