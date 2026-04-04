using System.Security.Cryptography;
using System.Text;

namespace TranslationAPI.Helpers
{
    /// <summary>
    /// 加密相关工具方法
    /// </summary>
    internal static class CryptoHelper
    {
        /// <summary>
        /// 计算字符串的 MD5 哈希值
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <returns>32位小写 MD5 哈希字符串</returns>
        public static string ComputeMd5Hash(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < data.Length; i++)
                {
                    sb.Append(data[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

        /// <summary>
        /// 生成长随机数字符串，用于翻译API的salt参数
        /// </summary>
        public static string GenerateRandomSalt()
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] bytes = new byte[8];
                rng.GetBytes(bytes);
                long value = System.BitConverter.ToInt64(bytes, 0) & long.MaxValue;
                return value.ToString();
            }
        }
    }
}
