using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using BDFramework.Core.Tools;
using BDFramework.Editor.HotfixPipeline;
using UnityEditor;

namespace BDFramework.Editor.Protocol
{
    //TODO @2.4.2 修改为自动获取

    // 重载BDFramework的生成方式
    public static class Protobuf2ClassToolsNew
    {
        public static readonly string ProtoPath = "Assets/Code/";
        private static readonly string execPath = BApplication.ProjectRoot + "/Library/PackageCache/com.popo.bdframework@2.4.2/3rdPlugins/Protobuf/Tools/protoc.exe";
        /// <summary>
        /// 全局父命名空间
        /// </summary>
        private static readonly string prefixName = "Com";

       
        [MenuItem("BDFrameWork工具箱/4.网络协议/Protobuf->生成Class", false, (int)BDEditorGlobalMenuItemOrderEnum.BuildPipeline_NetProtocol_Proto2Class)]
        public static void ExecuteGenProtobuf()
        {
            // 重新创建文件夹 确保不会产生冲突
            // RebuildDirectory(classPath);

            var protoPathList = Directory.GetFiles(ProtoPath, "*.proto", SearchOption.AllDirectories);
            foreach (var filePath in protoPathList)
            {
                RunProtoc2Class(filePath);
            }

            AssetDatabase.Refresh();
            BDebug.LogError("Protobuf 转换完成");
        }

        /// <summary>
        /// 执行proto转换程序
        /// </summary>
        private static void RunProtoc2Class(string filePath)
        {
            if (!File.Exists(filePath))
            {
                BDebug.LogError($"proto2cs工具不存在! - {filePath}");
                return;
            }

            var fileDirectory = Path.GetDirectoryName(filePath);
            var targetDirectory = fileDirectory + "/proto";
            Directory.CreateDirectory(targetDirectory);

            var args = $" --csharp_out={targetDirectory} --proto_path={fileDirectory} {filePath}";
            var process = new Process();
            process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            process.StartInfo.FileName = execPath; ;
            process.StartInfo.Arguments = args;
            process.StartInfo.UseShellExecute = true;
            process.Start();
            process.WaitForExit();
            process.Close();
        }

        /// <summary>
        /// 重新生成目录
        /// </summary>
        private static void RebuildDirectory(string path)
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }
            Directory.CreateDirectory(path);
        }
    }
}