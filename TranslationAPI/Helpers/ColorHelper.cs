using System.Drawing;

namespace TranslationAPI.Helpers
{
    /// <summary>
    /// 颜色处理工具方法
    /// </summary>
    internal static class ColorHelper
    {
        /// <summary>
        /// 将 "R,G,B" 格式的字符串转换为 Color
        /// </summary>
        public static Color ParseFromString(string colorString)
        {
            string[] parts = colorString.Split(',');
            return Color.FromArgb(int.Parse(parts[0]), int.Parse(parts[1]), int.Parse(parts[2]));
        }

        /// <summary>
        /// 将 Color 转换为 "R,G,B" 格式的字符串
        /// </summary>
        public static string ConvertToString(Color color)
        {
            return $"{color.R},{color.G},{color.B}";
        }

        /// <summary>
        /// 计算颜色的反色，用于在背景上显示对比文字
        /// </summary>
        public static Color GetInvertedColor(Color color)
        {
            return Color.FromArgb(255 - color.R, 255 - color.G, 255 - color.B);
        }

        /// <summary>
        /// 生成按下状态的颜色（较暗）
        /// </summary>
        public static Color GetPressedColor(Color baseColor, int alpha = 180)
        {
            return Color.FromArgb(alpha,
                baseColor.R - baseColor.R / 3,
                baseColor.G - baseColor.G / 3,
                baseColor.B - baseColor.B / 3);
        }

        /// <summary>
        /// 生成悬停状态的颜色（稍暗）
        /// </summary>
        public static Color GetHoverColor(Color baseColor, int alpha = 100)
        {
            return Color.FromArgb(alpha,
                baseColor.R - baseColor.R / 2,
                baseColor.G - baseColor.G / 2,
                baseColor.B - baseColor.B / 2);
        }
    }
}
