namespace Qy
{
    //加载动画
    public class SurfaceLoading
    {
        //显示加载动画
        static public void Loading(string tips = null)
        {
            //加载
            var ins = SceneManager.Open(WinEnum.Win_Loading) as window_loading;

            //显示
            if (ins != null)
                ins.ShowLoading(tips);
        }

        //隐藏
        static public void Hide()
        {
            SceneManager.Close(WinEnum.Win_Loading);
        }
    }
}

