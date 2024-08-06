using System.Collections.Generic;

namespace Qy
{
    //玩家自身信息管理
    public class PlayerManager
    {
        #region 成员变量
        //自身信息
        public Proto.UserInfo mytagUserInfo;
        //自身上级代理
        public uint ProxyID = 0;
        #endregion

        #region 辅助函数 player info操作
        //查自己
        public Proto.UserInfo FindMe()
        {
            return mytagUserInfo;
        }
        #endregion
    }
}
