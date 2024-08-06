using BDFramework.UFlux;
using UnityEngine.UI;

namespace Qy
{
    [UI((int)WinEnum.Win_Match, "0/Windows/window_match")]
    public class window_match : AWindow
    {
        [TransformPath("btn_close")]
        private Button btn_close;

        public static window_match _instance;
        public window_match(string path) : base(path)
        {
            _instance = this;
        }

        public override void Init()
        {
            btn_close.onClick.AddListener(delegate { Close(); });

            //子窗口 脚本注册
            var trans = this.Transform.Find("match_list");
            RegisterSubWindow(new subwindow_match_list(trans));

            //子窗口 脚本注册
            trans = this.Transform.Find("match_info");
            RegisterSubWindow(new subwindow_match_info(trans));

            GetSubWindow<subwindow_match_list>().Open();
            GetSubWindow<subwindow_match_info>().Close();
        }

        public override void Open(UIMsgData uiMsg = null)
        {
            GetSubWindow<subwindow_match_list>().start_coroutine();
            base.Open(uiMsg);
        }

        public override void Close()
        {
            GetSubWindow<subwindow_match_list>().stop_coroutine();
            base.Close();
        }

        public override void Destroy()
        {
            _instance = null;
            base.Destroy();
        }
    }
}