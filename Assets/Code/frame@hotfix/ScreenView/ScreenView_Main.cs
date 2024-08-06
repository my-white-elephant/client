using BDFramework.ScreenView;

namespace Qy
{
    // 初始模块
    [ScreenView((int)ScreenViewEnum.Main)]
    public class ScreenView_Main : IScreenView
    {
        public int Name { get; set; }
        public bool IsLoad { get; private set; }

        public void BeginInit()
        {
            //BDebug.Log("进入screenview login", "green");

            //一定要设置为true，否则当前是未加载状态
            this.IsLoad = true;

            //启动GameApp
            GameApp.Instance().StartApp();
        }

        public void BeginExit()
        {
            this.IsLoad = false;

            //BDebug.Log("离开screenview login", "green");
        }

        public void Update(float delta)
        {

        }

        public void FixedUpdate(float delta)
        {

        }
    }
}