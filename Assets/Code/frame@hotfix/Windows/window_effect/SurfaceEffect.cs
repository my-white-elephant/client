using System;
using System.Collections;
using UnityEngine;

namespace Qy
{
    //特效动画
    public class SurfaceEffect
    {
		#region 对外接口函数
        //物品消耗
        static public void ShowEffect(byte source_chair, byte target_chair, UInt32 dwGoodsID)
        {
            GameApp.Instance().SceneMgr.Open(WinEnum.Win_Effect);

            if(window_effect._instance != null)
            {
                string sp_name = ChooseGoodsName(dwGoodsID);
                if(sp_name == null)
                {
                    Debug.LogError("ShowEffect  find sp_name failed");
                    return;
                }
                else
                {
                    window_effect._instance.ShowEffect(source_chair, target_chair, sp_name);
                }
            }

        }

        //提示信息
        static public void ShowNotify(string notify)
        {
            GameApp.Instance().SceneMgr.Open(WinEnum.Win_Effect);

            if (window_effect._instance != null)
            {
                window_effect._instance.ShowNotify(notify);
            }
        }
        #endregion

        #region 辅助函数
        static private string ChooseGoodsName(UInt32 dwGoodsID)
        {
            /*
            if(GameApp.Instance().res.m_shop_cfg.ContainsKey((int)dwGoodsID))
            {
                return GameApp.Instance().res.m_shop_cfg[(int)dwGoodsID].spName;
            }
            */
            return null;
        }
        #endregion
    }
}
