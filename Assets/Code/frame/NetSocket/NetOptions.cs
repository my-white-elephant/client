namespace Qy.Net
{
    /* 常量 -- 长度定义
     * 
     * 作用: NetSocket类中所用到的常量信息 
     * 
     */
    public class NetOptions
    { 
        public static int SOCKET_MAX_RECV_SIZE = 32768 ;

        public static int Timeout = 6000;

        public static string[] DomainSuffixList = 
        { 
            ".com", ".net", ".org", ".cn", ".cx", ".cc", ".co" 
        };
    }
}
