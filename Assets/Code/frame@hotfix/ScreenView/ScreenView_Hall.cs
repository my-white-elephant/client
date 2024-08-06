using BDFramework.ScreenView;

namespace Qy
{
    // 大厅模块
    [ScreenView((int)ScreenViewEnum.Hall)]
    public class ScreenView_Hall : IScreenView
    {
        public int Name { get; set; }
        public bool IsLoad { get; private set; }

        public void BeginInit()
        {
            BDebug.Log("进入screenview hall", "green");

            //一定要设置为true，否则当前是未加载状态
            this.IsLoad = true;

            //加载窗口
            GameApp.Instance().SceneMgr.Open(WinEnum.Win_Hall);
        }

        public void BeginExit()
        {
            this.IsLoad = false;

            for (var i = WinEnum.Win_Login_View_End; i < WinEnum.Win_Hall_View_End; i++)
            {
                GameApp.Instance().SceneMgr.Close(i);
            }

            BDebug.Log("离开screenview hall", "green");
        }

        public void Update(float delta)
        {

        }

        public void FixedUpdate(float delta)
        {

        }
    }
}