namespace TranslationAPI.Models
{
    /// <summary>
    /// 弹窗数据传输模型
    /// </summary>
    public class DialogTransmission
    {
        /// <summary>
        /// 弹窗标题
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// 弹窗内容
        /// </summary>
        public string Content { get; }

        public DialogTransmission(string title, string content)
        {
            Title = title;
            Content = content;
        }
    }
}
