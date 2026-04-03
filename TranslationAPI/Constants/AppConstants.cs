using System.Drawing;

namespace TranslationAPI.Constants
{
    /// <summary>
    /// 应用程序全局常量
    /// </summary>
    internal static class AppConstants
    {
        #region 设计基准分辨率
        /// <summary>
        /// 基准屏幕宽度
        /// </summary>
        public const double BaseScreenWidth = 2560d;

        /// <summary>
        /// 基准屏幕高度
        /// </summary>
        public const double BaseScreenHeight = 1440d;

        /// <summary>
        /// 基准窗体宽度
        /// </summary>
        public const double BaseFormWidth = 540d;

        /// <summary>
        /// 基准窗体高度
        /// </summary>
        public const double BaseFormHeight = 410d;
        #endregion

        #region Win32 常量
        public const int CS_DROP_SHADOW = 0x20000;
        public const int GCL_STYLE = -26;
        public const uint CF_TEXT = 1;
        public const int WM_CLIPBOARD_UPDATE = 0x031D;
        #endregion

        #region 服务端地址
        public const string TranslationApiBaseUrl = "https://fanyi-api.baidu.com/api/trans/vip/translate";
        public const string AppIdRemoteUrl = "https://www.xfegzs.com/XFETranslate/APPID";
        public const string DecodeKeyRemoteUrl = "https://www.xfegzs.com/XFETranslate/DeCode";
        public const string VersionRemoteUrl = "https://www.xfegzs.com/XFETranslate/Version";
        public const string UpdateBinaryUrl = "https://www.xfegzs.com/XFETranslate/TRapp";
        public const string WebSocketServerUrl = "ws://api.xfegzs.com/";
        public const string BackendServerIp = "175.178.121.98";
        public const int BackendServerPort = 9019;
        public const string HelpVideoUrl = "http://xfegzs.com/TRsp.mp4";
        public const string BaiduTranslateDetailUrl = "https://fanyi.baidu.com/#en/zh/";
        #endregion

        #region 应用信息
        public const string AppName = "XFE划词翻译";
        public const string AppDescription = "划词翻译软件-XFEstudio";
        public const string FontFamily = "等线";
        public const int DefaultWebClientTimeout = 10000;
        public const int UpdateWebClientTimeout = 60000;
        #endregion

        #region 文件名
        public const string ColorConfigFileName = @"\UserSelfEditData\Color";
        public const string StatusFileName = @"\Statue.xfe";
        public const string SetupFlagFileName = @"\IsSetUp.xfe";
        public const string StartupFlagFileName = @"\StartUp.xfe";
        public const string RewriteFlagFileName = @"\ReWrite";
        public const string GetAdminFlagFileName = @"\GetAdmin";
        public const string UserDataFolderName = @"\UserSelfEditData";
        #endregion

        #region 默认字体大小
        public const float DefaultPopupTextSize = 13f;
        public const int DefaultMaxPopupSize = 155;
        public const int MaxTranslationInputLength = 2000;
        public const int MaxTranslationOutputLength = 1000;
        public const int LongTextMaxSize = 1400;
        #endregion
    }

    /// <summary>
    /// 应用程序主题颜色定义
    /// </summary>
    internal static class ThemeColors
    {
        #region 浅色主题
        public static readonly Color LightBackground = Color.FromArgb(236, 230, 220);
        public static readonly Color LightPanelBackground = Color.FromArgb(240, 230, 220);
        public static readonly Color LightPrimary = Color.Teal;
        public static readonly Color LightPrimaryPressed = Color.FromArgb(0, 70, 95);
        public static readonly Color LightPrimaryHover = Color.FromArgb(1, 106, 125);
        public static readonly Color LightBorder = Color.FromArgb(69, 83, 113);
        public static readonly Color LightText = Color.FromArgb(236, 230, 220);
        public static readonly Color LightTitleText = Color.FromArgb(1, 106, 125);
        public static readonly Color LightDisabledBackground = Color.FromArgb(205, 77, 77);
        public static readonly Color LightDisabledPressed = Color.FromArgb(154, 16, 35);
        public static readonly Color LightDisabledHover = Color.FromArgb(184, 36, 55);
        #endregion

        #region 深色主题
        public static readonly Color DarkBackground = Color.FromArgb(30, 30, 30);
        public static readonly Color DarkPrimary = Color.FromArgb(69, 83, 113);
        public static readonly Color DarkPrimaryPressed = Color.FromArgb(39, 53, 83);
        public static readonly Color DarkPrimaryHover = Color.FromArgb(59, 73, 103);
        public static readonly Color DarkBorder = Color.FromArgb(59, 73, 103);
        public static readonly Color DarkText = Color.FromArgb(236, 230, 220);
        public static readonly Color DarkDisabledBackground = Color.FromArgb(40, 40, 40);
        public static readonly Color DarkBorderLine = Color.FromArgb(80, 80, 80);
        #endregion

        #region 默认自定义主题颜色
        public static readonly Color DefaultLineColor = Color.FromArgb(69, 83, 113);
        public static readonly Color DefaultTextColor = Color.FromArgb(1, 106, 125);
        public static readonly Color DefaultBgColor = Color.FromArgb(240, 230, 220);
        #endregion
    }
}
