using System;
using System.Net;
using UnityEngine;

namespace Qy.Net
{
    /* [网络包, 本地包]转换
     *  
     * 作用: 在NetSocket类中被调用, 网络数据包与本地包转换
     * 
     */
    public class PacketBuilder
    {
        //通信结构体 包头
        public struct CMD_Head_8
        {
            public ushort CheckCode;  //pos: [0-1]
            public UInt32 DataSize;   //pos: [2-5]
            public ushort MainCmdID;  //pos: [6-7]
            public ushort SubCmdID;   //pos: [8-9]
            public Int64  nouse;      //pos: [10-17]
            public Int64  nouse2;     //pos: [18-25]
        }

        public const int TCP_HEAD_SIZE = 26;

        //网络包->本地
        public Packet FromBytes(byte[] data, int len)
        {
            if (len < TCP_HEAD_SIZE)
            {
                Debug.Log("len < TCP_HEAD_SIZE");
                return null;
            }

            int t = BitConverter.ToInt32(data, 2);
            int t2 = IPAddress.NetworkToHostOrder(t);
            uint datasize = (uint)t2;
            if (len < (datasize + TCP_HEAD_SIZE))
            {
                Debug.LogFormat("len:{0} < (datasize:{1} + TCP_HEAD_SIZE:{2})", len, datasize, TCP_HEAD_SIZE);
                return null;
            }

            if (data == null)
            {
                Debug.Log("data == null");
                return null;
            }

            var packet = NetPacketPool.PopPacket(Packet.enPacketType.Network);
            packet.MainCmd =BitConverter.ToUInt16(data, 6);
            packet.SubCmd = BitConverter.ToUInt16(data, 8);
            packet.CheckCode = BitConverter.ToUInt16(data, 0);
            packet.PacketSize = (uint)datasize + TCP_HEAD_SIZE;

            if (datasize > 0)
            {
                packet.Data = new byte[datasize];
                Buffer.BlockCopy(data, TCP_HEAD_SIZE, packet.Data, 0, (int)datasize);
            }

            return packet;
        }

        //本地->网络包
        public byte[] ToBytes(Packet packet)
        {
            var buffer = Utility.ByteBufferPool.PopPacket();
            buffer.Position = 0;
            buffer.PushUInt16((ushort)0x23FE);
            int datasize = packet.DataSize;
            buffer.PushInt((uint)datasize);
            buffer.PushUInt16((ushort)packet.MainCmd);
            buffer.PushUInt16((ushort)packet.SubCmd);

            buffer.PushInt(0); //no use
            buffer.PushInt(0); //no use

            buffer.PushInt(0); //no use2
            buffer.PushInt(0); //no use2

            if (packet.Data != null)
            {
                buffer.PushByteArray(packet.Data);
            }

            var bytes = buffer.ToByteArray();
            Utility.ByteBufferPool.DropPacket(buffer);
            return bytes;
        }
    }
}
