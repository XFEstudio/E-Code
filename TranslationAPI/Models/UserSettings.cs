using System.Drawing;
using TranslationAPI.Enums;

namespace TranslationAPI.Models
{
    /// <summary>
    /// 用户配置模型
    /// </summary>
    public class UserSettings
    {
        /// <summary>
        /// 线条颜色
        /// </summary>
        public Color LineColor { get; set; }

        /// <summary>
        /// 文字颜色
        /// </summary>
        public Color TextColor { get; set; }

        /// <summary>
        /// 背景颜色
        /// </summary>
        public Color BackgroundColor { get; set; }

        /// <summary>
        /// 主题类型
        /// </summary>
        public ThemeType Theme { get; set; }

        /// <summary>
        /// 弹窗字体大小
        /// </summary>
        public float PopupTextSize { get; set; }

        /// <summary>
        /// 划词功能模式
        /// </summary>
        public CatchWordsMode CatchWordsMode { get; set; }

        /// <summary>
        /// 创建默认设置
        /// </summary>
        public static UserSettings CreateDefault()
        {
            return new UserSettings
            {
                LineColor = Color.FromArgb(69, 83, 113),
                TextColor = Color.FromArgb(1, 106, 125),
                BackgroundColor = Color.FromArgb(240, 230, 220),
                Theme = ThemeType.Light,
                PopupTextSize = Constants.AppConstants.DefaultPopupTextSize,
                CatchWordsMode = CatchWordsMode.Translate
            };
        }
    }
}
