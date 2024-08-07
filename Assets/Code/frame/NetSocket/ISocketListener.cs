namespace Qy.Net
{
    /* 网络状态 监听事件
     * 1. NetworkManager的基类
     * 2. NetSocket类的成员变量
     * 
     * 作用: 在NetSocket类中被调用, 触发NetworkManager类中的函数
     * 
     */
    public interface ISocketListener
    {
        //连接变更
        void OnSocketChange(int status);
    }
}
