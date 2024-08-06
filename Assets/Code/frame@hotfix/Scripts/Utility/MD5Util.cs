using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;


namespace Qy.Utility
{
	//MD5校验码获取
	public class MD5Util
	{
        //获取文件的md5码
        public static string GetFileMD5(string fileName)
	    {
            string md5 = "";
            if (File.Exists(fileName))
            {
                using (FileStream fs = new FileStream(
                    fileName,
                    FileMode.Open,
                    FileAccess.Read))
                {
                    md5 = MD5Util.GetMD5Hash(fs);
                }
            }
           
	        return md5;
	    }

	    private static string GetMD5Hash(Stream stream)
        {
            MD5 md5Hash = MD5.Create();
            byte[] data = md5Hash.ComputeHash(stream);
            StringBuilder sBuilder = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }
            return sBuilder.ToString();
        }

		public static string GetMD5Hash (string input)
		{
			MD5 md5Hash=MD5.Create();

			byte[] data=md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

			StringBuilder sBuilder=new StringBuilder();

			for(int i=0;i<data.Length;i++){

				sBuilder.Append(data[i].ToString("x2"));
			}

			return sBuilder.ToString();

		}

        //校验输入的input 与 hash是否相同
		public static bool VerfyMd5Hash(string input, string hash)
		{
			string hashOfInput=GetMD5Hash(input);

			StringComparer comparer= StringComparer.OrdinalIgnoreCase;

			if(0==comparer.Compare(hashOfInput,hash)){
				return true;
			}else{
				return false;
			}
		}

        //校验输入的fileName 与 hash是否相同
        public static bool CompareFile2Hash(string fileName, string hash)
        {
            string fileHash = GetFileMD5(fileName);

            return (string.Compare(fileHash, hash, true) == 0);
        }
    }
}


