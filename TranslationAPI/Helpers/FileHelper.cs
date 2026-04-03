using System.IO;

namespace TranslationAPI.Helpers
{
    /// <summary>
    /// 文件读写工具方法
    /// </summary>
    internal static class FileHelper
    {
        /// <summary>
        /// 将文本写入指定文件（覆盖写入）
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="content">写入内容</param>
        public static void WriteText(string filePath, string content)
        {
            using (StreamWriter sw = new FileInfo(filePath).CreateText())
            {
                sw.WriteLine(content);
                sw.Flush();
            }
        }

        /// <summary>
        /// 从文件中读取第一行内容
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="content">读取到的内容</param>
        /// <returns>文件是否存在且读取成功</returns>
        public static bool TryReadFirstLine(string filePath, out string content)
        {
            FileInfo fileInfo = new FileInfo(filePath);
            if (fileInfo.Exists)
            {
                using (StreamReader sr = fileInfo.OpenText())
                {
                    content = sr.ReadLine();
                }
                return true;
            }

            content = string.Empty;
            return false;
        }

        /// <summary>
        /// 确保目录存在，不存在则创建
        /// </summary>
        public static void EnsureDirectoryExists(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
        }
    }
}
