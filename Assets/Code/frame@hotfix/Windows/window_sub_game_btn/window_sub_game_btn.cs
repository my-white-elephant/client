using BDFramework.UFlux;
using System.Collections.Generic;
using System;
using UnityEngine.UI;
using UnityEngine;

namespace Qy
{
	[UI((int)WinEnum.Win_Sub_GameBtn, "0/Windows/window_sub_game_btn")]
	public class window_sub_game_btn : AWindow
	{
		[TransformPath("layout/btn_backdt")]
		private Button btn_backdt;  //返回大厅 -- 金币场使用
		[TransformPath("layout/btn_backdt")]
		private Button btn_backdt_fk;//返回大厅 -- 房卡场使用
		[TransformPath("layout/btn_continue")]
		private Button btn_continue;//继续游戏
		[TransformPath("layout/btn_huanzhuo")]
		private Button btn_huanzhuo;//更换桌子
		[TransformPath("layout/btn_share")]
		private Button btn_share;   //邀请好友
		[TransformPath("layout/btn_ctable")]
		private Button btn_ctable;  //复制房号
		[TransformPath("layout/btn_ready")]
		private Button btn_ready;   //准备
		[TransformPath("layout/btn_cancel_ready")]
		private Button btn_cancel_ready; //取消准备

		private List<Button> btnCtrlList = new List<Button>();

		public window_sub_game_btn(string path) : base(path) { }

		public override void Init()
		{
			btnCtrlList.Add(btn_backdt);
			btnCtrlList.Add(btn_backdt_fk);
			btnCtrlList.Add(btn_continue);
			btnCtrlList.Add(btn_huanzhuo);
			btnCtrlList.Add(btn_share);
			btnCtrlList.Add(btn_ctable);
			btnCtrlList.Add(btn_ready);
			btnCtrlList.Add(btn_cancel_ready);

			btn_backdt.onClick.AddListener(() => { OnClickBackDT(); });
			btn_backdt_fk.onClick.AddListener(() => { OnClickBackDT(); });
			btn_continue.onClick.AddListener(() => { OnClickContinue(); });
			btn_huanzhuo.onClick.AddListener(() => { OnClickHuanZhuo(); });
			btn_share.onClick.AddListener(() => { OnClickShare(); });
			btn_ctable.onClick.AddListener(() => { OnClickCTable(); });
			btn_ready.onClick.AddListener(() => { OnClickReady(); });
			btn_cancel_ready.onClick.AddListener(() => { OnClickCancelReady(); });

			for (int i = 0; i < btnCtrlList.Count; i++)
			{
				btnCtrlList[i].gameObject.SetActive(false);
			}
		}

		#region 点击相应
		//返回大厅
		private void OnClickBackDT()
		{
			GameApp.Instance().net.SendToSvr(Proto.MainCommand.KRoom, Proto.SubCommandRoom.KSubAskDismiss, null);
		}

		//返回大厅 -- 房卡场使用
		private void OnClickBackDT_FK()
		{
			GameApp.Instance().SceneMgr.EnterHallScreen();
		}

		//继续游戏
		private void OnClickContinue()
		{
			//STR_SUB_CG_USER_JOIN_GOLD_HALL_ROOM subData = new STR_SUB_CG_USER_JOIN_GOLD_HALL_ROOM();
			//subData.ByType = GameApp.Instance().RoomManager.comRule.GameRoomLevel;

			//GameApp.Instance().net.SendToSvr( MainCMD.Game, SubCMDGame.SubJoinGoldRoom, subData);

			//for (int i = 0; i < btnCtrlList.Count; i++)
			//{
			//  btnCtrlList[i].gameObject.SetActive(false);
			//}
		}

		//更换桌子
		private DateTime LastClickTime;                     //上次点击时间
		private void OnClickHuanZhuo()
		{
			//时间间隔, 防止用户同一时间点击多次, 设置为3秒内最多发送一次消息
			TimeSpan ts = DateTime.UtcNow - LastClickTime;
			if (ts.TotalSeconds > 3)
			{
				LastClickTime = DateTime.UtcNow;
				GameApp.Instance().net.SendToSvr(Proto.MainCommand.KRoom, Proto.SubCommandRoom.KSubChangeGoldTable, null);
			}
			else
			{
				SurfaceMessage.Message("轻点点击, 我怕来不及");
			}
		}

		//邀请好友
		private void OnClickShare()
		{

		}
		//复制房号
		private void OnClickCTable()
		{

		}
		//准备
		private void OnClickReady()
		{
			Proto.SubReady sub = new Proto.SubReady();
			sub.Ready = true;
			GameApp.Instance().net.SendToSvr(Proto.MainCommand.KRoom, Proto.SubCommandRoom.KSubReady, sub);
		}

		//取消准备
		private void OnClickCancelReady()
		{
			Proto.SubReady sub = new Proto.SubReady();
			sub.Ready = false;
			GameApp.Instance().net.SendToSvr(Proto.MainCommand.KRoom, Proto.SubCommandRoom.KSubReady, sub);
		}
		#endregion

		#region 对外接口
		public void Handle(Proto.UserStatusL status_l)
		{
			if (status_l == Proto.UserStatusL.KReady)
			{
				showReady(false);
			}
			else if (status_l == Proto.UserStatusL.KSit)
			{
				showReady(true);
			}
		}

		//显示取消准备 按钮
		private void showReady(bool bshow)
		{
			if (GameApp.Instance().RoomManager.TableMode == Proto.TableMode.KMatchTable) //比赛场不显示 准备|取消准备按钮
			{
				return;
			}

			if (bshow) //显示准备 按钮
			{
				btn_ready.gameObject.SetActive(true);
				btn_cancel_ready.gameObject.SetActive(false);
			}
			else //显示取消准备 按钮
			{
				btn_ready.gameObject.SetActive(false);
				btn_cancel_ready.gameObject.SetActive(true);
			}
		}
		#endregion

		#region 对外接口2
		public void HandleTableStatus(int status, Proto.TableMode table_mode)
		{
			/*
			if (status == TableStatus.NotStart) //未开始
			{
				table_enter(table_mode);
			}
			else if (status == TableStatus.Start) //游戏开始
			{
				table_start(table_mode);
			}
			else if (status == TableStatus.Xj) //小局结束
			{
				table_end(table_mode);
			}
			else if (status == TableStatus.Dj) //大局结束
			{
				table_dj_end(table_mode);
			}
			else
			{
				Debug.LogError("unknown table status " + status);
			}
			*/
		}

		//进入游戏场景
		private void table_enter(Proto.TableMode tablemode)
		{
			for (int i = 0; i < btnCtrlList.Count; i++)
			{
				btnCtrlList[i].gameObject.SetActive(false);
			}

			//游戏模式 0房卡约局; 1比赛模式; 2金币模式; 3金币约局; 4牌友圈
			if (tablemode == Proto.TableMode.KFkTable ||
				tablemode == Proto.TableMode.KFkGoldTable ||
				tablemode == Proto.TableMode.KClubTable)

			{
				//[房卡场,牌友圈, 金币约局] 显示 [准备, 邀请好友, 复制房号]
				btn_ready.gameObject.SetActive(true);
				btn_share.gameObject.SetActive(true);
				btn_ctable.gameObject.SetActive(true);
			}
			else if (tablemode == Proto.TableMode.KGoldTable)
			{
				//金币场, 显示[准备, 换桌, 返回大厅]
				btn_ready.gameObject.SetActive(true);
				btn_huanzhuo.gameObject.SetActive(true);
				btn_backdt.gameObject.SetActive(true);
			}
		}
		//游戏开始
		private void table_start(Proto.TableMode tablemode)
		{
			for (int i = 0; i < btnCtrlList.Count; i++)
			{
				btnCtrlList[i].gameObject.SetActive(false);
			}
		}
		//小局游戏结束
		private void table_end(Proto.TableMode tablemode)
		{
			for (int i = 0; i < btnCtrlList.Count; i++)
			{
				btnCtrlList[i].gameObject.SetActive(false);
			}

			//游戏模式 0房卡约局; 1比赛模式; 2金币模式; 3金币约局; 4牌友圈
			if (tablemode == Proto.TableMode.KFkTable ||
				tablemode == Proto.TableMode.KFkGoldTable ||
				tablemode == Proto.TableMode.KClubTable)

			{
				//[房卡场,牌友圈, 金币约局], 显示 [准备]
				btn_ready.gameObject.SetActive(true);
			}
		}
		//大局游戏结束
		private void table_dj_end(Proto.TableMode tablemode)
		{
			for (int i = 0; i < btnCtrlList.Count; i++)
			{
				btnCtrlList[i].gameObject.SetActive(false);
			}

			//游戏模式 0房卡约局; 1比赛模式; 2金币模式; 3金币约局; 4牌友圈
			if (tablemode == Proto.TableMode.KFkTable ||
				tablemode == Proto.TableMode.KFkGoldTable ||
				tablemode == Proto.TableMode.KClubTable)

			{
				//[房卡场,牌友圈, 金币约局], 显示 [返回大厅]
				btn_backdt_fk.gameObject.SetActive(true);
			}
			else if (tablemode == Proto.TableMode.KGoldTable)
			{
				//金币场, 显示[再来一局, 返回大厅]
				btn_continue.gameObject.SetActive(true);
				btn_backdt.gameObject.SetActive(true);
			}
		}
		#endregion
	}
}