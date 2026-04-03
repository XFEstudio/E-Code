using System;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TranslationAPI.Constants;
using TranslationAPI.Helpers;

namespace TranslationAPI.Services
{
    /// <summary>
    /// 翻译服务，封装翻译API调用和GPT对话
    /// </summary>
    internal class TranslationService
    {
        private string _appId = string.Empty;
        private string _decodeKey = string.Empty;

        /// <summary>
        /// 是否已初始化API密钥
        /// </summary>
        public bool IsInitialized => _appId != string.Empty && _decodeKey != string.Empty;

        /// <summary>
        /// 初始化失败时触发的回调
        /// </summary>
        public event Action<string, string, string> OnInitializationError;

        /// <summary>
        /// 从远端获取 API 密钥
        /// </summary>
        public void EnsureApiKeysLoaded()
        {
            if (_appId == string.Empty)
            {
                try
                {
                    using (WebClient client = new WebClient())
                    {
                        _appId = client.DownloadString(AppConstants.AppIdRemoteUrl);
                    }
                }
                catch (Exception ex)
                {
                    _appId = "0000000000000000";
                    OnInitializationError?.Invoke("无法连接至服务器", ex.Message, ex.ToString());
                }
            }

            if (_decodeKey == string.Empty)
            {
                try
                {
                    using (WebClient client = new WebClient())
                    {
                        _decodeKey = client.DownloadString(AppConstants.DecodeKeyRemoteUrl);
                    }
                }
                catch (Exception ex)
                {
                    _decodeKey = "0x000000000000000";
                    OnInitializationError?.Invoke("无法连接至服务器", ex.Message, ex.ToString());
                }
            }
        }

        /// <summary>
        /// 调用百度翻译API进行翻译
        /// </summary>
        /// <param name="text">待翻译文本</param>
        /// <returns>翻译结果</returns>
        public string Translate(string text)
        {
            EnsureApiKeysLoaded();

            string salt = CryptoHelper.GenerateRandomSalt();
            string signInput = $"{_appId}{text}{salt}{_decodeKey}";
            string sign = CryptoHelper.ComputeMd5Hash(signInput);
            string url = $"{AppConstants.TranslationApiBaseUrl}?q={text}&from=auto&to=zh&appid={_appId}&salt={salt}&sign={sign}&dict=1";

            string rawResult;
            NetworkHelper.HttpGet(url, out rawResult);

            string decoded = EncodingHelper.ConvertUnicodeEscapes(rawResult);
            return ExtractTranslationResult(decoded);
        }

        /// <summary>
        /// 通过GPT进行代码解析
        /// </summary>
        /// <param name="text">待解析的代码/文本</param>
        /// <returns>GPT 返回的解析结果</returns>
        public async Task<string> AskGptAsync(string text)
        {
            return await NetworkHelper.SendWebSocketMessageAsync(AppConstants.WebSocketServerUrl, text);
        }

        /// <summary>
        /// 从百度翻译API的JSON响应中提取翻译结果
        /// </summary>
        private static string ExtractTranslationResult(string decodedResponse)
        {
            var segments = decodedResponse.Split(new char[] { '\"' });
            StringBuilder sb = new StringBuilder();
            int index = 0;
            int dstCount = Regex.Matches(decodedResponse, "dst").Count;

            for (int i = 0; i < dstCount; i++)
            {
                for (; index < segments.Count(); index++)
                {
                    if (segments[index] == "dst")
                    {
                        index += 2;
                        sb.Append(segments[index]);
                        break;
                    }
                }
                index++;
            }

            return sb.ToString();
        }
    }
}
