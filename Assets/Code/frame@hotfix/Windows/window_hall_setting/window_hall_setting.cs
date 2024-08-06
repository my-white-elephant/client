using UnityEngine;
using UnityEngine.UI;
using BDFramework.UFlux;

namespace Qy
{
    [UI((int)WinEnum.Win_Hall_Setting, "0/Windows/window_hall_setting")]
    public class window_hall_setting : AWindow
    {
        [TransformPath("slider_music")]
        private Slider slider_music = null;    //控制背景音乐的slider
        [TransformPath("slider_sound")]
        private Slider slider_sound = null;    //控制背景音效的slider

        [TransformPath("btn_switch")]
        private Button btn_switch;            //切换登录
        [TransformPath("btn_quit")]
        private Button btn_quit;              //退出登录

        [TransformPath("bg/btn_close")]
        private Button btn_close;             //关闭


        public window_hall_setting(string path) : base(path)
        {

        }

        public override void Init()
        {
            slider_music.value = GameApp.Instance().AudioManager.GetBGVolumns();
            slider_sound.value = GameApp.Instance().AudioManager.GetEffectVolumns();

            btn_switch.onClick.AddListener(OnClickSwitch);
            btn_quit.onClick.AddListener(OnClickQuit);
            btn_close.onClick.AddListener(OnClickClose);

            slider_music.onValueChanged.AddListener(OnMusliderValueChange);
            slider_sound.onValueChanged.AddListener(OnSoundValueChange);
        }

        #region 事件响应函数
        //滑动背景音乐
        private void OnMusliderValueChange(float value)
        {
            Debug.Log("music bg change");
            GameApp.Instance().AudioManager.SetBGVolumns(value);
        }

        //滑动背景音效
        private void OnSoundValueChange(float value)
        {
            Debug.Log("music effect change");
            GameApp.Instance().AudioManager.SetEffectVolumns(value);
        }

        //切换账号
        private void OnClickSwitch()
        {
            //GameApp.Instance().net.Reset();
            //GameApp.Instance().GameMgr.Reset();

            //清空AuthAndShare的授权
            Utility.AuthAndShare.CancelAuth();

            //清空登录类型
            PlayerPrefs.SetInt(GlobalConst.Settings.AccountType, 0);

            //回到login场景
            GameApp.Instance().SceneMgr.EnterLoginScreen();
        }

        //退出登录
        private void OnClickQuit()
        {
            GameApp.Instance().net.Reset();

            UnityEngine.Application.Quit();
        }

        private void OnClickClose()
        {
            this.Close();
        }
        #endregion
    }
}