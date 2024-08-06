namespace Qy
{
    //所有模块枚举
    //1. 根据功能来划分
    //   Win_Login 为账号登录, 游客登录, 第三方登录
    //   而Win_Login2 只有第三方登录
    //2. 每个模块可以对应多个资源(ui预制体)
    //   比如Win_Login2可以对应Windows/window_login3 也可以对应Windows/window_login2
    //   只是ui界面显示不同, 但是功能相同, 都是Win_Login2的功能 -- 实现第三方登录
    //3. 这里的模块是所有的模块, 游戏中未必会全部用到
    public enum WinEnum
    {
        //Main view
        Win_CG = 0,
        Win_Login,      //账号登录, 游客登录, 第三方登录
        Win_Login_View_End,  //无意义, 标志字段


        //Hall view
        Win_Hall,       //聚贤庄   大厅界面
        Win_Hall_Setting,

        Win_Shop,
        Win_Bag,
        Win_Hall_Player,
        Win_Standing,
        Win_Chat,
        Win_Activity,
        Win_FeedBack,     //客服信息面板 -- 只是信息显示
        Win_Share,
        Win_Chenmi,
        Win_FKRoom,       //fk房间
        Win_GoldRoom,     //gold房间
        Win_CreateRoom2,
        Win_JoinRoom,
        Win_Match,
        Win_Binding_Name, //实名认证
        Win_Wanfa,  //玩法
        Win_Table_Record, //桌子战绩
        Win_Table_Video,  //桌子录像回放
        Win_Hall_View_End,  //无意义, 标志字段


        //Game view
        Win_Sub_Match,
        Win_Sub_GameBtn,       //子游戏按钮
        Win_Sub_Setting,       //设置面板
        Win_Sub_DissmissRoom,  //解散房间
        Win_Sub_Player,        //子游戏玩家
        Win_Game_View_End,  //无意义, 标志字段


        //通用 ui 无需删除
        //Win_Hotfix_Loading, //热更时候所用的loading  不再此处使用
        Win_Loading, //普通加载场景loading 
        Win_Message, //普通消息提示
        Win_Message_Dotween, //飘过消息提示
        Win_Mail,     //邮件
        Win_Marquee,
        Win_Effect,
        Win_Club,   //俱乐部 -- 如果是工会进入的游戏, 退出后, 还在工会界面


        //子游戏模块
        Sub_Begin,
        Sub_DDZ = Sub_Begin + 9, //斗地主
        Sub_Pai9 = Sub_Begin + 22, //牌九
        Sub_NiuNiu = Sub_Begin + 23, //牛牛
        Sub_End,
    }
}