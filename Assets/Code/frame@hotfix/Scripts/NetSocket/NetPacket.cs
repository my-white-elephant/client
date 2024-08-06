using System;

namespace Qy.Net
{
    /* 本地包 数据
     * 1. NetSocket类的成员变量
     * 
     * 作用: 在NetSocket类中被调用, 网络数据 与 本地宝数据转换
     * 
     */
    public class Packet
	{
	    public enum enPacketType
	    {
            None,
            Internal,       //自己发送给自己
            System,
            Network,        //server给自己发送
            RePlay          //录像回放数据 -- 自己构造的
	    }

	    public enum enInternalMsgType
	    {
            Failed,
            Timeout,
            Connected,
            Disconnected
	    }

        public UInt32 MainCmd { get; set; }
        public UInt32 SubCmd { get; set; }
        public Int32 CheckCode { get; set; }
        public UInt32 PacketSize { get; set;}
        public byte[] Data { get; set; }
       
        public int DataSize                     //包的数据 大小
        {
            get
            { 
                return Data == null ? 0 : Data.Length;
            }
        }

        public enPacketType PacketType { get; set; }

	    public Packet(enPacketType type)
	    {
            Reset();
            this.PacketType = type;
        }

	    public void Reset()
	    {
            this.PacketType = enPacketType.None;
            this.MainCmd = 0;
            this.SubCmd = 0;
            this.CheckCode = 0;
            this.Data = null;
            this.PacketSize = 0;
        }

        public override string ToString()
        {
            return "main:" + MainCmd + "| sub:" + SubCmd + "| data size:" + DataSize;
        }
	}

}

