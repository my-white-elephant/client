using System.IO;
using BDFramework.Configure;
using Sirenix.OdinInspector;

namespace Game.Config
{
    [GameConfig(10, "网络设置")]
    public class ServerConfigProcessor : IConfigProcessor
    {
        public class Config : ConfigDataBase
        {
            [LabelText("文件服务器")]
            public string FileServerUrl = "192.168.0.222";
            [LabelText("文件服务器端口")]
            public int FileServerPort;

            [LabelText("Gate服务器")]
            public string GateServerIp = "";
            [LabelText("Gate服务器端口")]
            public int GeteServerPort;
        }

        public void OnConfigLoad(ConfigDataBase config)
        {

        }
    }
}
