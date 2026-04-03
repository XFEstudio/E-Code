using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using TranslationAPI.Constants;
using TranslationAPI.Controls;
using TranslationAPI.Helpers;

namespace TranslationAPI.Services
{
    /// <summary>
    /// 应用更新服务
    /// </summary>
    internal class UpdateService
    {
        private readonly string _basePath;
        private readonly bool _isStartUp;

        /// <summary>
        /// 版本更新可用时触发
        /// </summary>
        public event Action<string> OnUpdateAvailable;

        /// <summary>
        /// 更新检测错误时触发
        /// </summary>
        public event Action<string, string, string> OnUpdateError;

        public UpdateService(string basePath, bool isStartUp)
        {
            _basePath = basePath;
            _isStartUp = isStartUp;
        }

        /// <summary>
        /// 检查版本更新
        /// </summary>
        public void CheckForUpdates()
        {
            if (File.Exists(_basePath + AppConstants.RewriteFlagFileName))
            {
                return;
            }

            TimeoutWebClient client = new TimeoutWebClient(AppConstants.DefaultWebClientTimeout);
            client.DownloadFileCompleted += OnVersionFileDownloaded;
            client.DownloadFileAsync(
                new Uri(AppConstants.VersionRemoteUrl),
                Application.UserAppDataPath + @"\version");
        }

        /// <summary>
        /// 开始下载更新包
        /// </summary>
        public void DownloadUpdate()
        {
            TimeoutWebClient client = new TimeoutWebClient(AppConstants.UpdateWebClientTimeout);
            client.DownloadFileCompleted += OnUpdateDownloaded;
            client.DownloadFileAsync(
                new Uri(AppConstants.UpdateBinaryUrl),
                Application.StartupPath + "\\XFETranslate_bin.exe");
        }

        private void OnVersionFileDownloaded(object sender, AsyncCompletedEventArgs e)
        {
            string versionFilePath = Application.UserAppDataPath + @"\version";
            try
            {
                string versionAndPost = File.ReadAllText(versionFilePath);
                if (versionAndPost.Length > 0)
                {
                    string[] parts = versionAndPost.Split('$');
                    string version = parts[0];
                    string releaseNotes = parts[1];
                    if (version != Application.ProductVersion)
                    {
                        OnUpdateAvailable?.Invoke(releaseNotes);
                    }
                    File.Delete(versionFilePath);
                }
                else
                {
                    OnUpdateError?.Invoke("无法获取更新信息", "无法连接至更新服务器，请检查网络设置", $"无法获取更新信息：{versionAndPost}");
                }
            }
            catch (Exception ex)
            {
                OnUpdateError?.Invoke("检查更新失败", ex.Message, ex.ToString());
            }
        }

        private void OnUpdateDownloaded(object sender, AsyncCompletedEventArgs e)
        {
            FileHelper.WriteText(_basePath + AppConstants.RewriteFlagFileName, "ReWrite");
            ProcessStartInfo psi;
            if (_isStartUp)
            {
                psi = new ProcessStartInfo("cmd.exe",
                    $"/C Echo on & ping /n 2 127.0.0.1>nul & Del {Application.ExecutablePath} & Rename {Application.StartupPath}\\XFETranslate_bin.exe XFETranslate.exe & ping /n 2 127.0.0.1>nul & powershell -Command \"Start-Process 'XFETranslate.exe' -Verb runAs\"");
            }
            else
            {
                psi = new ProcessStartInfo("cmd.exe",
                    $"/C Echo on & ping /n 2 127.0.0.1>nul & Del {Application.ExecutablePath} & Rename {Application.StartupPath}\\XFETranslate_bin.exe XFETranslate.exe & ping /n 2 127.0.0.1>nul & XFETranslate.exe");
            }
            psi.WindowStyle = ProcessWindowStyle.Hidden;
            psi.CreateNoWindow = true;
            Process.Start(psi);
            Application.Exit();
        }
    }
}
