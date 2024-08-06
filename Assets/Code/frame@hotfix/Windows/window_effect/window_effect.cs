using UnityEngine;
using BDFramework.UFlux;
using System.Collections;

namespace Qy
{
	[UI((int)WinEnum.Win_Effect, "0/Windows/window_effect")]
	public class window_effect : AWindow
	{
		[TransformPath("effect_obj")]
		private Transform effect_obj = null;           //扔道具
		[TransformPath("notify_obj")]
		private Transform notify_obj = null;           //小提示

		public static window_effect _instance;
		public window_effect(string path) : base(path)
		{
			_instance = this;
		}

		public override void Destroy()
		{
			_instance = null;
			base.Destroy();
		}

		public override void Init()
		{
			effect_obj.gameObject.SetActive(false);
			notify_obj.gameObject.SetActive(false);
		}

		//扔道具
		public void ShowEffect(byte source_chair, byte target_chiar, string sp_name)
		{
			/*
			effect_obj.GetComponent<UISprite>().spriteName = sp_name;
			effect_obj.gameObject.SetActive(true);

			//播放动画
			TweenPosition tempTweenPos = effect_obj.GetComponent<TweenPosition>();

			//世界坐标
			Vector3 from_position = GameApp.Instance().PlayerManager.m_player_list[source_chair].sp_head.transform.position;
			Vector3 target_position = GameApp.Instance().PlayerManager.m_player_list[target_chiar].sp_head.transform.position;

			//屏幕坐标
			Vector3 from_s = Camera.main.WorldToScreenPoint(from_position);
			Vector3 target_s = Camera.main.WorldToScreenPoint(target_position);

			//手机分辨率
			Resolution sln = Screen.currentResolution;

			//NGUI分辨率 -- Real 屏幕坐标
			Vector3 from_ss = new Vector3(from_s.x - sln.width / 2, from_s.y - sln.height / 2, 0);
			Vector3 to_ss = new Vector3(target_s.x - sln.width / 2, target_s.y - sln.height / 2, 0);

			tempTweenPos.from = from_ss;
			tempTweenPos.to = to_ss;
			tempTweenPos.duration = 2;
			tempTweenPos.delay = 1;
			tempTweenPos.ResetToBeginning();
			tempTweenPos.PlayForward();

			//动画完成, 关闭obj
			EventDelegate.Add(tempTweenPos.onFinished, () => {
				effect_obj.gameObject.SetActive(false);
			});
			*/
		}

		//显示提示
		public void ShowNotify(string notify)
		{
			IEnumeratorTool.StartCoroutine(ShowNotify_P(notify));
		}

		//显示提示
		public IEnumerator ShowNotify_P(string notify)
		{
			/*
			notify_obj.transform.Find("tip").GetComponent<UILabel>().text = notify;

			int width = notify_obj.transform.Find("tip").GetComponent<UILabel>().width;
			int height = notify_obj.transform.Find("tip").GetComponent<UILabel>().height;

			notify_obj.transform.GetComponent<UISprite>().width = width + 1;
			notify_obj.transform.GetComponent<UISprite>().height = height + 1;

			Debug.Log("width: " + width + "; height: " + height);
			notify_obj.gameObject.SetActive(true);


			//播放动画
			TweenPosition tempTweenPos = notify_obj.GetComponent<TweenPosition>();

			//手机分辨率
			Resolution sln = Screen.currentResolution;

			//NGUI分辨率 -- Real 屏幕坐标
			Vector3 from_ss = new Vector3(0, 0, 0);
			Vector3 to_ss = new Vector3(0, sln.height / 2 / 2, 0);

			tempTweenPos.from = from_ss;
			tempTweenPos.to = to_ss;
			tempTweenPos.duration = 1f;
			tempTweenPos.delay = 0;
			tempTweenPos.ResetToBeginning();
			tempTweenPos.PlayForward();

			//动画完成, 关闭obj
			yield return new WaitForSeconds(1f);
			notify_obj.gameObject.SetActive(false);
			*/

			yield break;
		}
	}
}