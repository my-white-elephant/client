using System;

//全局常量配置
public static class GlobalConst
{
    //账号存储
    public static class Settings
    {
        //登录类型 -- 影响自动登录时候的判断
        public const string AccountType = "AccountType"; //0未选择, 1账号登录, 2游客登录, 3微信登录

        //账号登录
        public const string Account = "Account";
        public const string Password = "Password";

        //游客登录
        public const string TempAccount = "TempAccount";
    }
}