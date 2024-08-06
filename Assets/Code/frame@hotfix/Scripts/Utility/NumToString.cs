using System;

namespace Qy.Utility
{
    public class NumToString
    {
        public static string Get(float num)
        {
            return Get((Int64)num);
        }
        public static string Get(Int64 num)
        {
            string ret = num.ToString();

            if (num > 10000) //以K为单位
            {
                double dd = (double)num / 1000;
                ret = dd.ToString("0.00") + "K";    //保留三位
            }

            if (num > 10000000) //以M为单位
            {
                double dd = (double)num / 1000000;
                ret = dd.ToString("0.00") + "M";    //保留三位
            }

            return ret;
        }
    }
}
