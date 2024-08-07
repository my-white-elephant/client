using System;
using System.Net;

namespace Qy.Net
{
    /* 网络数据缓存器
     * 1. NetSocket类的成员变量
     * 
     * 作用: 在NetSocket类中被调用, 缓存网络数据
     * 
     */

    [System.Serializable]
    public class DataBuffer
    {
        private uint _minBuffLen = 4096 * 3;  //最小缓冲区大小
        private byte[] _buff;
        private uint _curBuffPosition;        //当前缓存位置
        private uint _buffLength = 0;
        private uint _dataLength;

        //构造函数
        public DataBuffer()
        {
            _buff = new byte[this._minBuffLen];
        }

        //添加缓存数据
        public void AddBuffer(byte[] _data, int _dataLen)
        {
            if (_dataLen > _buff.Length - _curBuffPosition)//超过当前缓存
            {
                byte[] _tmpBuff = new byte[_curBuffPosition + _dataLen];
                Array.Copy(_buff, 0, _tmpBuff, 0, _curBuffPosition);
                Array.Copy(_data, 0, _tmpBuff, _curBuffPosition, _dataLen);
                _buff = _tmpBuff;
                _tmpBuff = null;
            }
            else
            {
                Array.Copy(_data, 0, _buff, _curBuffPosition, _dataLen);
            }

            _curBuffPosition += (uint)_dataLen;//修改当前数据标记
        }

        //获取一条可用数据，返回值标记是否有数据
        public bool GetData(out byte[] data)
        {
            data = null;
            if (_buffLength <= 0)
            {
                UpdateDataLength();
            }

            if (_buffLength > 0 && _curBuffPosition >= _buffLength)
            {
                data = new byte[_dataLength + PacketBuilder.TCP_HEAD_SIZE];
                Array.Copy(_buff, 0, data, 0, _dataLength + PacketBuilder.TCP_HEAD_SIZE);
                _curBuffPosition -= _buffLength;
                byte[] _tmpBuff = new byte[_curBuffPosition < _minBuffLen ? _minBuffLen : _curBuffPosition];
                Array.Copy(_buff, _buffLength, _tmpBuff, 0, _curBuffPosition);
                _buff = _tmpBuff;
                _buffLength = 0;
                _dataLength = 0;
                return true;
            }

            return false;
        }

        //更新数据长度
        private void UpdateDataLength()
        {
            if (_dataLength == 0 && _curBuffPosition >= PacketBuilder.TCP_HEAD_SIZE)
            {
                byte[] tmpDataLen = new byte[PacketBuilder.TCP_HEAD_SIZE];
                Array.Copy(_buff, 0, tmpDataLen, 0, PacketBuilder.TCP_HEAD_SIZE);

                int t  = BitConverter.ToInt32(tmpDataLen, 2);
                int t2 = IPAddress.NetworkToHostOrder(t);
                _dataLength = (uint)t2 ;
                _buffLength = _dataLength + (uint)PacketBuilder.TCP_HEAD_SIZE;

                //UnityEngine.Debug.Log("t:" + t + ", t2:" + t2);
                //UnityEngine.Debug.Log("_dataLength:" + _dataLength + ", _buffLength:" + _buffLength);
            }
        }
    }
}