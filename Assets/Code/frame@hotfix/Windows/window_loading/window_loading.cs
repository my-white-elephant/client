using UnityEngine;
using BDFramework.UFlux;
using UnityEngine.UI;
using System.Collections;

namespace Qy
{

    [UI((int)WinEnum.Win_Loading, "0/Windows/window_loading")]
    public class window_loading : AWindow
    {
        [TransformPath("vica")]
        private RectTransform quan;     //圈圈

        [TransformPath("Text")]
        private Text text;        //提示信息

        private bool m_bshow;


        public window_loading(string path) : base(path)
        {

        }

        public override void Close()
        {
            m_bshow = false;
            base.Close();
        }

        int p;
        public void ShowLoading(string tips)
        {
            m_bshow = true;
            text.text = tips;
            IEnumeratorTool.StopCoroutine(p);
            p = IEnumeratorTool.StartCoroutine(text_rotate(tips));

            IEnumeratorTool.StartCoroutine(quan_rotate());
        }

        private IEnumerator text_rotate(string tips)
        {
            int times = 0;
            while (m_bshow)
            {
                times++;
                switch (times % 4)
                {
                    case 0:
                    {
                        text.text = tips;
                        break;
                    }
                    case 1:
                    {
                        text.text = tips + ".";
                        break;
                    }
                    case 2:
                    {
                        text.text = tips + "..";
                        break;
                    }
                    case 3:
                    {
                        text.text = tips + "...";
                        break;
                    }
                }

                yield return new WaitForSeconds(1.0f);
            }
        }

        private IEnumerator quan_rotate()
        {
            while (m_bshow)
            {
                float rotateSpeed = 200f;
                float currentSpeed = rotateSpeed * Time.deltaTime;
                quan.Rotate(0f, 0f, currentSpeed);

                yield return new WaitForFixedUpdate();
            }
        }
    }
}