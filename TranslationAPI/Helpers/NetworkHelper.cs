using System;
using System.IO;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TranslationAPI.Helpers
{
    /// <summary>
    /// 网络请求工具方法
    /// </summary>
    internal static class NetworkHelper
    {
        /// <summary>
        /// 发送 HTTP GET 请求并返回响应内容
        /// </summary>
        /// <param name="url">请求 URL</param>
        /// <param name="result">响应内容</param>
        /// <returns>0 表示成功，-1 表示失败</returns>
        public static int HttpGet(string url, out string result)
        {
            result = string.Empty;
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Proxy = null;
                request.Method = "GET";
                request.ContentType = "text/html;charset=UTF-8";
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                using (Stream responseStream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(responseStream))
                {
                    result = reader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                result = ex.Message;
                return -1;
            }
            return 0;
        }

        /// <summary>
        /// 通过 WebSocket 发送消息并获取响应
        /// </summary>
        /// <param name="serverUrl">WebSocket 服务器地址</param>
        /// <param name="message">要发送的消息</param>
        /// <returns>服务器响应内容</returns>
        public static async Task<string> SendWebSocketMessageAsync(string serverUrl, string message)
        {
            string receivedMessage = string.Empty;
            try
            {
                using (ClientWebSocket webSocket = new ClientWebSocket())
                {
                    await webSocket.ConnectAsync(new Uri(serverUrl), CancellationToken.None);
                    await webSocket.SendAsync(
                        new ArraySegment<byte>(Encoding.UTF8.GetBytes(message)),
                        WebSocketMessageType.Text, true, CancellationToken.None);

                    byte[] buffer = new byte[1024];
                    WebSocketReceiveResult result = await webSocket.ReceiveAsync(
                        new ArraySegment<byte>(buffer), CancellationToken.None);
                    receivedMessage = Encoding.UTF8.GetString(buffer, 0, result.Count);

                    await webSocket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure, "Connection closed.", CancellationToken.None);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return receivedMessage;
        }
    }
}
