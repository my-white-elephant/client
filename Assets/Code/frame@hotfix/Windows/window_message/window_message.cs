using UnityEngine;
using BDFramework.UFlux;
using System.Collections;
using UnityEngine.UI;

namespace Qy
{
    [UI((int)WinEnum.Win_Message, "0/Windows/window_message")]
    public class window_message : AWindow
    {
        public static window_message _instance;

        public window_message(string path) : base(path)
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

        }

        public void message(string msg)
        {
            //显示text.msg
            var lb = this.Transform.Find("lb_message").GetComponent<Text>();
            if ((lb != null) && (msg != null))
                lb.text = msg;

            IEnumeratorTool.StartCoroutine(this.WattingForClose());
        }

        //延迟关闭
        private IEnumerator WattingForClose()
        {
            yield return new WaitForSeconds(1f);
            Close();
        }
    }
}