using System;
using System.Drawing;
using System.Windows.Forms;
using TranslationAPI.Constants;
using TranslationAPI.Enums;

namespace TranslationAPI.Services
{
    /// <summary>
    /// 主题管理服务，负责统一管理所有控件的主题样式
    /// </summary>
    internal class ThemeManager
    {
        /// <summary>
        /// 当前主题类型
        /// </summary>
        public ThemeType CurrentTheme { get; set; }

        /// <summary>
        /// 自定义线条颜色
        /// </summary>
        public Color CustomLineColor { get; set; }

        /// <summary>
        /// 自定义文字颜色
        /// </summary>
        public Color CustomTextColor { get; set; }

        /// <summary>
        /// 自定义背景颜色
        /// </summary>
        public Color CustomBackgroundColor { get; set; }

        public ThemeManager()
        {
            CurrentTheme = ThemeType.Light;
            CustomLineColor = ThemeColors.DefaultLineColor;
            CustomTextColor = ThemeColors.DefaultTextColor;
            CustomBackgroundColor = ThemeColors.DefaultBgColor;
        }

        /// <summary>
        /// 获取当前主题的主要按钮样式
        /// </summary>
        public ButtonStyle GetPrimaryButtonStyle()
        {
            switch (CurrentTheme)
            {
                case ThemeType.Dark:
                    return new ButtonStyle
                    {
                        ForeColor = ThemeColors.DarkText,
                        BackColor = ThemeColors.DarkPrimary,
                        MouseDownColor = ThemeColors.DarkPrimaryPressed,
                        MouseOverColor = ThemeColors.DarkPrimaryHover,
                        BorderColor = ThemeColors.DarkBorder
                    };
                case ThemeType.Light:
                default:
                    return new ButtonStyle
                    {
                        ForeColor = ThemeColors.LightText,
                        BackColor = ThemeColors.LightPrimary,
                        MouseDownColor = ThemeColors.LightPrimaryPressed,
                        MouseOverColor = ThemeColors.LightPrimaryHover,
                        BorderColor = ThemeColors.LightBorder
                    };
            }
        }

        /// <summary>
        /// 获取当前主题的禁用状态按钮样式
        /// </summary>
        public ButtonStyle GetDisabledButtonStyle()
        {
            switch (CurrentTheme)
            {
                case ThemeType.Dark:
                    return new ButtonStyle
                    {
                        ForeColor = ThemeColors.DarkText,
                        BackColor = ThemeColors.DarkDisabledBackground,
                        MouseDownColor = ThemeColors.DarkPrimaryPressed,
                        MouseOverColor = Color.FromArgb(50, 59, 73, 103),
                        BorderColor = ThemeColors.DarkBorder
                    };
                case ThemeType.Light:
                case ThemeType.Custom:
                default:
                    return new ButtonStyle
                    {
                        ForeColor = ThemeColors.LightText,
                        BackColor = ThemeColors.LightDisabledBackground,
                        MouseDownColor = ThemeColors.LightDisabledPressed,
                        MouseOverColor = ThemeColors.LightDisabledHover,
                        BorderColor = ThemeColors.LightBorder
                    };
            }
        }

        /// <summary>
        /// 获取当前主题的背景色
        /// </summary>
        public Color GetBackgroundColor()
        {
            switch (CurrentTheme)
            {
                case ThemeType.Dark:
                    return ThemeColors.DarkBackground;
                case ThemeType.Custom:
                    return CustomBackgroundColor;
                case ThemeType.Light:
                default:
                    return ThemeColors.LightBackground;
            }
        }

        /// <summary>
        /// 获取当前主题的标题文字颜色
        /// </summary>
        public Color GetTitleColor()
        {
            switch (CurrentTheme)
            {
                case ThemeType.Dark:
                    return ThemeColors.DarkText;
                case ThemeType.Light:
                case ThemeType.Custom:
                default:
                    return ThemeColors.LightTitleText;
            }
        }

        /// <summary>
        /// 获取当前主题的面板边框颜色
        /// </summary>
        public Color GetBorderColor()
        {
            switch (CurrentTheme)
            {
                case ThemeType.Dark:
                    return ThemeColors.DarkBorderLine;
                case ThemeType.Custom:
                    return CustomLineColor;
                case ThemeType.Light:
                default:
                    return ThemeColors.LightBorder;
            }
        }

        /// <summary>
        /// 将按钮样式应用到指定按钮
        /// </summary>
        public static void ApplyStyle(Button button, ButtonStyle style)
        {
            button.ForeColor = style.ForeColor;
            button.BackColor = style.BackColor;
            button.FlatAppearance.MouseDownBackColor = style.MouseDownColor;
            button.FlatAppearance.MouseOverBackColor = style.MouseOverColor;
            button.FlatAppearance.BorderColor = style.BorderColor;
        }

        /// <summary>
        /// 将主题样式应用到一组主要按钮
        /// </summary>
        public void ApplyPrimaryStyle(params Button[] buttons)
        {
            ButtonStyle style = GetPrimaryButtonStyle();
            foreach (Button btn in buttons)
            {
                ApplyStyle(btn, style);
            }
        }

        /// <summary>
        /// 绘制面板边框
        /// </summary>
        /// <param name="graphics">绘图对象</param>
        /// <param name="clientRect">客户区矩形</param>
        /// <param name="leftWidth">左边框宽度</param>
        /// <param name="topWidth">上边框宽度</param>
        /// <param name="rightWidth">右边框宽度</param>
        /// <param name="bottomWidth">下边框宽度</param>
        public void DrawBorder(Graphics graphics, Rectangle clientRect,
            int leftWidth = 0, int topWidth = 0, int rightWidth = 0, int bottomWidth = 0)
        {
            Color borderColor = GetBorderColor();
            ControlPaint.DrawBorder(graphics, clientRect,
                borderColor, leftWidth, ButtonBorderStyle.Solid,
                borderColor, topWidth, ButtonBorderStyle.Solid,
                borderColor, rightWidth, ButtonBorderStyle.Solid,
                borderColor, bottomWidth, ButtonBorderStyle.Solid);
        }
    }

    /// <summary>
    /// 按钮样式数据类
    /// </summary>
    public class ButtonStyle
    {
        public Color ForeColor { get; set; }
        public Color BackColor { get; set; }
        public Color MouseDownColor { get; set; }
        public Color MouseOverColor { get; set; }
        public Color BorderColor { get; set; }
    }
}
