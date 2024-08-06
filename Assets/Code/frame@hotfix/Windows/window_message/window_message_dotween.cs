using UnityEngine;
using BDFramework.UFlux;
using System.Collections;
using UnityEngine.UI;
using DG.Tweening;

namespace Qy
{
    [UI((int)WinEnum.Win_Message_Dotween, "0/Windows/window_message_dotween")]
    public class window_message_dotween : AWindow
    {
        [TransformPath("text")]
        private Text text = null;           //小提示

        public static window_message_dotween _instance;
        public window_message_dotween(string path) : base(path)
        {
            _instance = this;
        }

        public override void Destroy()
        {
            _instance = null;
            base.Destroy();
        }

        //显示提示
        public void message(string tip)
        {
            text.text = tip;
            text.rectTransform.DOAnchorPosY(-40, 0.5f).SetEase(Ease.Flash);
            IEnumeratorTool.StartCoroutine(this.WattingForClose());
        }

        IEnumerator WattingForClose()
        {
            yield return new WaitForSeconds(2f);
            text.rectTransform.anchoredPosition = new Vector2(35, -500);
            Close();
        }
    }
}