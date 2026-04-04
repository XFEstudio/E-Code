using System;
using System.Text.RegularExpressions;

namespace TranslationAPI.Helpers
{
    /// <summary>
    /// 编码转换工具方法
    /// </summary>
    internal static class EncodingHelper
    {
        /// <summary>
        /// 将 Unicode 转义序列 (\uXXXX) 转换为对应的 UTF-8 字符
        /// </summary>
        public static string ConvertUnicodeEscapes(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }
            return new Regex(@"\\u([0-9A-F]{4})", RegexOptions.IgnoreCase | RegexOptions.Compiled)
                .Replace(input, match => Convert.ToChar(Convert.ToUInt16(match.Result("$1"), 16)).ToString());
        }
    }
}
