using System;
using System.Net;

namespace TranslationAPI.Controls
{
    /// <summary>
    /// 支持超时设置的 WebClient
    /// </summary>
    public class TimeoutWebClient : WebClient
    {
        /// <summary>
        /// 请求超时时间（毫秒）
        /// </summary>
        public int Timeout { get; set; }

        public TimeoutWebClient(int timeout = 10000)
        {
            Timeout = timeout;
        }

        protected override WebRequest GetWebRequest(Uri address)
        {
            HttpWebRequest request = (HttpWebRequest)base.GetWebRequest(address);
            request.Timeout = Timeout;
            request.ReadWriteTimeout = Timeout;
            return request;
        }
    }
}
