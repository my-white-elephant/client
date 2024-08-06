using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;
using System.Runtime.InteropServices;

namespace Qy.Utility
{
    public static class Copy
    {
#if UNITY_IPHONE
        //[DllImport("__Internal")]
        //private static extern void _copyTextToClipboard(string text);
#endif

        static public void copy(string text)
        {
            try
            {
#if UNITY_ANDROID
    //        AndroidJavaClass jo2 = new AndroidJavaClass("com.quyou.tielinmajang.ReplicationTool");
       //     AndroidJavaObject ao = jo2.CallStatic<AndroidJavaObject>("GetInstance", gameObject.name);
     //       var a = ao.Call<string>("onClickCopy", text);
#elif UNITY_IPHONE
          //  _copyTextToClipboard(text);
#endif
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}
