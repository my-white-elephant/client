using BDFramework.ScreenView;

namespace Qy
{
    // 登录模块
    [ScreenView((int)ScreenViewEnum.Login)]
    public class ScreenView_Login : IScreenView
    {
        public int Name { get; set; }
        public bool IsLoad { get; private set; }

        public void BeginInit()
        {
            BDebug.Log("进入screenview login", "green");

            //一定要设置为true，否则当前是未加载状态
            this.IsLoad = true;

            SceneManager.Open(WinEnum.Win_Login);
        }

        public void BeginExit()
        {
            this.IsLoad = false;
            SceneManager.Close(WinEnum.Win_Login);
            BDebug.Log("离开screenview login", "green");
        }

        public void Update(float delta)
        {

        }

        public void FixedUpdate(float delta)
        {

        }
    }
}