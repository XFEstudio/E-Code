using IWshRuntimeLibrary;
using TranslationAPI.Constants;

namespace TranslationAPI.Helpers
{
    /// <summary>
    /// 快捷方式创建工具
    /// </summary>
    internal static class ShortcutHelper
    {
        /// <summary>
        /// 在指定目录下创建本程序的快捷方式
        /// </summary>
        /// <param name="targetDirectory">快捷方式存放目录</param>
        /// <param name="arguments">启动参数</param>
        public static void CreateShortcut(string targetDirectory, string arguments)
        {
            WshShell shell = new WshShell();
            IWshShortcut shortcut = (IWshShortcut)shell.CreateShortcut(
                targetDirectory + "\\" + AppConstants.AppName + ".lnk");
            shortcut.TargetPath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            shortcut.WorkingDirectory = System.Environment.CurrentDirectory;
            shortcut.WindowStyle = 1; // Normal window
            shortcut.Description = AppConstants.AppDescription;
            shortcut.Arguments = arguments;
            shortcut.Save();
        }
    }
}
