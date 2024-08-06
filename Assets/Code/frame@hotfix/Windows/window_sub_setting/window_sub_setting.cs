using UnityEngine;
using BDFramework.UFlux;
using UnityEngine.UI;

namespace Qy
{
    [UI((int)WinEnum.Win_Sub_Setting, "0/Windows/window_sub_setting")]
    public class window_sub_setting : AWindow
    {
        [TransformPath("wifi/text")]
        private Text text_wifi;             //wifi TODONOW 需要完成

        [TransformPath("layout_setting_hide/btn_open")]
        private Button btn_openSetting;       //打开设置


        [TransformPath("layout_setting_show/btn_hide")]
        private Button btn_hideSetting;       //隐藏设置
        [TransformPath("layout_setting_show/btn_audio_setting")]
        private Button btn_audio_setting;     //音乐设置
        [TransformPath("layout_setting_show/btn_help")]
        private Button btn_help;              //帮助
        [TransformPath("layout_setting_show/btn_tuoguan")]
        private Button btn_tuoguan;           //托管
        [TransformPath("layout_setting_show/btn_dissmiss")]
        private Button btn_DismissRoom;       //解散房间

        [TransformPath("layout_setting/btn_close")]
        private Button btn_audio_setting_close;//控制背景音乐的close
        [TransformPath("layout_setting/slider_music")]
        private Slider slider_music;          //控制背景音乐的slider
        [TransformPath("layout_setting/slider_musiceffect")]
        private Slider slider_sound;          //控制背景音效的slider

        [TransformPath("layout_tuoguan/btn_tuoguan_cancel")]
        private Button btn_cancel_tuoguan;    //取消托管

        public window_sub_setting(string path) : base(path) { }

        public override void Init()
        {
            btn_openSetting.onClick.AddListener(() => { OnClickOpenSetting(); });

            btn_hideSetting.onClick.AddListener(() => { OnClickHideSetting(); });
            btn_audio_setting.onClick.AddListener(() => { OnClickAudioSetting(); });
            btn_help.onClick.AddListener(() => { OnClickHelp(); });
            btn_tuoguan.onClick.AddListener(() => { OnClickTuoGuan(); });
            btn_DismissRoom.onClick.AddListener(() => { OnDismissRoom(); });

            btn_audio_setting_close.onClick.AddListener(() => { OnClickCloseSetting(); });
            slider_music.onValueChanged.AddListener(delegate
            {
                GameApp.Instance().AudioManager.SetBGVolumns(slider_music.value);
            });
            slider_music.onValueChanged.AddListener(delegate
            {
                GameApp.Instance().AudioManager.SetEffectVolumns(slider_sound.value);
            });

            btn_cancel_tuoguan.onClick.AddListener(() => { OnClickCancelTuoGuan(); });
        }

        public override void Open(UIMsgData uiMsg = null)
        {
            //初始化数据
            slider_music.value = GameApp.Instance().AudioManager.GetBGVolumns();
            slider_sound.value = GameApp.Instance().AudioManager.GetEffectVolumns();

            base.Open(uiMsg);
        }

        #region 按钮相应事件
        //打开设置
        private void OnClickOpenSetting()
        {
            //根据桌子模式, 控制解散按钮的显示
            if (GameApp.Instance().RoomManager.TableMode == Proto.TableMode.KFkTable)
            {
                btn_DismissRoom.gameObject.SetActive(true);
            }
            else if (GameApp.Instance().RoomManager.TableMode == Proto.TableMode.KFkGoldTable)
            {
                btn_DismissRoom.gameObject.SetActive(true);
            }
            else if (GameApp.Instance().RoomManager.TableMode == Proto.TableMode.KClubTable) //TODONOW 需要根据牌友圈设置来控制显示
            {
                btn_DismissRoom.gameObject.SetActive(true);
            }
            else
            {
                btn_DismissRoom.gameObject.SetActive(false);
            }

            Transform.Find("layout_setting_hide").gameObject.SetActive(false);
            Transform.Find("layout_setting_show").gameObject.SetActive(true);
        }

        //隐藏设置
        private void OnClickHideSetting()
        {
            Transform.Find("layout_setting_hide").gameObject.SetActive(true);
            Transform.Find("layout_setting_show").gameObject.SetActive(false);
        }
        //背景音乐设置
        private void OnClickAudioSetting()
        {
            Transform.Find("layout_setting").gameObject.SetActive(true);
        }
        //帮助
        private void OnClickHelp()
        {

        }
        //托管
        private void OnClickTuoGuan()
        {
            Proto.SubHost sub = new Proto.SubHost();
            sub.Host = true;

            GameApp.Instance().net.SendToSvr(Proto.MainCommand.KRoom, Proto.SubCommandRoom.KSubHost, sub);
        }
        //解散房间
        private void OnDismissRoom()
        {
            GameApp.Instance().net.SendToSvr(Proto.MainCommand.KRoom, Proto.SubCommandRoom.KSubAskDismiss, null);
        }

        //背景音乐
        private void OnClickCloseSetting()
        {
            Transform.Find("layout_setting").gameObject.SetActive(false);
        }

        //取消托管
        private void OnClickCancelTuoGuan()
        {
            Proto.SubHost sub = new Proto.SubHost();
            sub.Host = false;
            GameApp.Instance().net.SendToSvr(Proto.MainCommand.KRoom, Proto.SubCommandRoom.KSubHost, sub);
        }
        #endregion


        #region 对外接口
        public void Handle(Proto.UserStatusH status_h)
        {
            if (status_h == Proto.UserStatusH.KHosting)     //托管
            {
                OnShowTuoguan();
            }
            else if (status_h == Proto.UserStatusH.KNormal) //正常状态
            {
                OnShowCanCelTuoguan();
            }
        }

        //显示托管
        private void OnShowTuoguan()
        {
            this.Transform.Find("layout_tuoguan").gameObject.SetActive(true);
        }
        //取消托管成功
        private void OnShowCanCelTuoguan()
        {
            this.Transform.Find("layout_tuoguan").gameObject.SetActive(false);
        }
        #endregion
    }
}