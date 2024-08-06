namespace Qy
{
    //提示对话框
    public class SurfaceMessage
    {
        //普通ui框 信息提示
        static public void Message(string msg)
        {
            GameApp.Instance().SceneMgr.Open(WinEnum.Win_Message);

            if (window_message._instance != null)
            {
                window_message._instance.message(msg);
            }
        }

        //飘过信息提示
        static public void Message_dt(string tip)
        {
            GameApp.Instance().SceneMgr.Open(WinEnum.Win_Message_Dotween);

            if (window_message_dotween._instance != null)
            {
                window_message_dotween._instance.message(tip);
            }
        }
    }
}
