using System.Windows.Forms;

namespace TranslationAPI.Helpers
{
    /// <summary>
    /// 剪贴板操作工具方法
    /// </summary>
    internal static class ClipboardHelper
    {
        /// <summary>
        /// 获取剪贴板中的文本内容
        /// </summary>
        /// <returns>剪贴板文本，无文本时返回空字符串</returns>
        public static string GetTextContent()
        {
            if (Clipboard.ContainsText())
            {
                return Clipboard.GetText();
            }
            return string.Empty;
        }

        /// <summary>
        /// 获取剪贴板中的 HTML 内容
        /// </summary>
        /// <returns>HTML 内容，无数据时返回空字符串</returns>
        public static string GetHtmlContent()
        {
            if (Clipboard.ContainsData(DataFormats.Html))
            {
                return Clipboard.GetDataObject().GetData(DataFormats.Html).ToString();
            }
            return string.Empty;
        }
    }
}
