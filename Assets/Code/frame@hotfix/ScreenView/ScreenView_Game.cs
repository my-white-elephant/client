using BDFramework.ScreenView;
using BDFramework.UFlux;

namespace Qy
{
    // 游戏模块
    [ScreenView((int)ScreenViewEnum.Game)]
    public class ScreenView_Game : IScreenView
    {
        public int Name { get; set; }
        public bool IsLoad { get; private set; }

        public void BeginInit()
        {
            BDebug.Log("进入screenview game", "green");

            //一定要设置为true，否则当前是未加载状态
            this.IsLoad = true;

            //在GameApp中进入子游戏WinEnum场景, 不在此处进入
        }

        public void BeginExit()
        {
            this.IsLoad = false;

            //关闭子游戏相关的game模块
            for (var i = WinEnum.Win_Hall_View_End; i < WinEnum.Win_Game_View_End; i++)
            {
                UIManager.Inst.CloseWindow(i);
            }

            //关闭子游戏
            for (var i = WinEnum.Sub_Begin; i < WinEnum.Sub_End; i++)
            {
                UIManager.Inst.CloseWindow(i);
            }

            BDebug.Log("离开screenview game", "green");
        }

        public void Update(float delta)
        {

        }

        public void FixedUpdate(float delta)
        {

        }
    }
}