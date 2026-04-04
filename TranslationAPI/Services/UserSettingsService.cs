using System;
using System.Drawing;
using System.Windows.Forms;
using TranslationAPI.Constants;
using TranslationAPI.Enums;
using TranslationAPI.Helpers;
using TranslationAPI.Models;

namespace TranslationAPI.Services
{
    /// <summary>
    /// 用户配置读写服务
    /// </summary>
    internal class UserSettingsService
    {
        private readonly string _basePath;

        public UserSettingsService(string basePath)
        {
            _basePath = basePath;
        }

        /// <summary>
        /// 确保用户数据目录存在
        /// </summary>
        public void EnsureDataDirectories()
        {
            FileHelper.EnsureDirectoryExists(_basePath + AppConstants.UserDataFolderName);
            FileHelper.EnsureDirectoryExists(Application.UserAppDataPath);
        }

        /// <summary>
        /// 保存用户配置
        /// </summary>
        public void SaveSettings(UserSettings settings)
        {
            string themeCode = ConvertThemeToCode(settings.Theme);
            string content = string.Join("|",
                ColorHelper.ConvertToString(settings.LineColor) + ",",
                ColorHelper.ConvertToString(settings.TextColor),
                ColorHelper.ConvertToString(settings.BackgroundColor),
                themeCode,
                settings.PopupTextSize.ToString(),
                settings.CatchWordsMode.ToString());
            // Fix: the original format uses | as separator but first entry has trailing comma
            content = $"{ColorHelper.ConvertToString(settings.LineColor)},|{ColorHelper.ConvertToString(settings.TextColor)}|{ColorHelper.ConvertToString(settings.BackgroundColor)}|{themeCode}|{settings.PopupTextSize}|{settings.CatchWordsMode}";
            FileHelper.WriteText(_basePath + AppConstants.ColorConfigFileName, content);
        }

        /// <summary>
        /// 加载用户配置
        /// </summary>
        /// <returns>用户设置，若文件不存在则返回默认设置</returns>
        public UserSettings LoadSettings()
        {
            string content;
            if (!FileHelper.TryReadFirstLine(_basePath + AppConstants.ColorConfigFileName, out content))
            {
                UserSettings defaults = UserSettings.CreateDefault();
                SaveSettings(defaults);
                return defaults;
            }

            try
            {
                string[] parts = content.Split('|');
                UserSettings settings = new UserSettings
                {
                    LineColor = ColorHelper.ParseFromString(parts[0]),
                    TextColor = ColorHelper.ParseFromString(parts[1]),
                    BackgroundColor = ColorHelper.ParseFromString(parts[2]),
                };

                if (parts.Length == 6)
                {
                    settings.Theme = ParseThemeCode(parts[3]);
                    settings.PopupTextSize = float.Parse(parts[4]);
                    settings.CatchWordsMode = ParseCatchWordsMode(parts[5]);
                }
                else
                {
                    // 配置文件格式不完整，使用默认值并重写
                    settings.Theme = ThemeType.Light;
                    settings.PopupTextSize = AppConstants.DefaultPopupTextSize;
                    settings.CatchWordsMode = CatchWordsMode.Translate;
                    SaveSettings(settings);
                }

                return settings;
            }
            catch (Exception)
            {
                UserSettings defaults = UserSettings.CreateDefault();
                SaveSettings(defaults);
                return defaults;
            }
        }

        /// <summary>
        /// 将主题枚举转换为存储编码
        /// </summary>
        private static string ConvertThemeToCode(ThemeType theme)
        {
            switch (theme)
            {
                case ThemeType.Light: return "0";
                case ThemeType.Dark: return "1";
                case ThemeType.Custom: return "2";
                default: return "0";
            }
        }

        /// <summary>
        /// 将存储编码解析为主题枚举
        /// </summary>
        private static ThemeType ParseThemeCode(string code)
        {
            switch (code)
            {
                case "0": return ThemeType.Light;
                case "1": return ThemeType.Dark;
                case "2": return ThemeType.Custom;
                default: return ThemeType.Light;
            }
        }

        /// <summary>
        /// 解析划词模式
        /// </summary>
        private static CatchWordsMode ParseCatchWordsMode(string value)
        {
            switch (value)
            {
                case "AskGPT": return CatchWordsMode.AskGPT;
                case "Closed": return CatchWordsMode.Closed;
                case "Translate":
                default: return CatchWordsMode.Translate;
            }
        }
    }
}
