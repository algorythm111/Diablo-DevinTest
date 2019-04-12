using log4net;
using Microsoft.Win32;
using OpenQA.Selenium;
using OpenQA.Selenium.Internal;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace EM.Tests.UI.Model.Components
{
    public class WebDriverDownloader : IWrapsDriver
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(WebDriverDownloader));
        private static readonly IDictionary<int, WebDriverDownloader> instances = new ConcurrentDictionary<int, WebDriverDownloader>();

        public event EventHandler<OnFileDownloadedEventArgs> OnFileDownloaded;

        private WebDriverDownloader(IWebDriver driver, string downloadPath)
        {
            if (driver == null) throw new ArgumentNullException(nameof(driver));
            if (downloadPath == null) throw new ArgumentNullException(nameof(downloadPath));

            WrappedDriver = driver;
            DownloadPath = downloadPath;

            instances.Add(driver.GetHashCode(), this);
        }

        public static WebDriverDownloader SetInstance(IWebDriver driver, string downloadPath)
        {
            return new WebDriverDownloader(driver, downloadPath);
        }

        public static WebDriverDownloader GetInstance(IWebDriver driver)
        {
            return instances.Single(x => x.Key == driver.GetHashCode()).Value;
        }

        public IWebDriver WrappedDriver { get; }

        private string _downloadPath;
        public string DownloadPath
        {
            get
            {
                if (WrappedDriver.IsEdge())
                {
                    return GetEdgeDownloadPath();
                }
                else if (WrappedDriver.IsInternetExplorer())
                {
                    return GetInternetExplorerDownloadPath();
                }
                return _downloadPath;
            }
            set
            {
                _downloadPath = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="downloadMethod"></param>
        /// <returns>File name</returns>
        public string InvokeDownload(Action downloadMethod)
        {
            var fileInfo = InvokeDownload(downloadMethod, DownloadPath);
            OnFileDownloaded?.Invoke(this, new OnFileDownloadedEventArgs(fileInfo));
            return fileInfo.FullName;
        }

        private static FileInfo InvokeDownload(Action downloadMethod, string downloadPath)
        {
            var existingFiles = new FileInfo[0];
            try
            {
                existingFiles = new DirectoryInfo(downloadPath).GetFiles();
            }
            catch (DirectoryNotFoundException) { }

            downloadMethod();
            var wait = new DefaultWait<string>(downloadPath);
            wait.Message = "New download file in directory: " + downloadPath;
            wait.IgnoreExceptionTypes(typeof(IOException));
            wait.IgnoreExceptionTypes(typeof(DirectoryNotFoundException));
            wait.Timeout = TimeSpan.FromSeconds(60);
            var fileInfo = wait.Until(p =>
            {
                var dir = new DirectoryInfo(downloadPath);
                var files = dir.GetFiles();
                var newFiles = new List<FileInfo>();
                foreach (var f in files)
                {
                    if (!existingFiles.Where(x => x.Name.Equals(f.Name) && x.CreationTime >= f.CreationTime && x.LastWriteTime >= f.LastWriteTime).Any())
                    {
                        log.Debug($"New file found: {f.Name}");
                        newFiles.Add(f);
                    }
                }
                var orderedFiles = newFiles.OrderByDescending(s => s.CreationTime);
                var file = newFiles.FirstOrDefault(f => !f.Name.EndsWith(".crdownload"));
                if (file != null)
                {
                    using (file.Open(FileMode.Open, FileAccess.Read, FileShare.None)) { }
                    log.Debug($"File {file.Name} opened");
                }
                return file;
            });

            return fileInfo;
        }

        private static string GetEdgeDownloadPath()
        {
            var dir =
                Registry.GetValue(@"HKEY_CURRENT_USER\SOFTWARE\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppContainer\Storage\microsoft.microsoftedge_8wekyb3d8bbwe\MicrosoftEdge\Main", "Default Download Directory", null) ??
                Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\User Shell Folders", "{374DE290-123F-4565-9164-39C4925E467B}", null);
            return dir.ToString();
        }

        private static string GetInternetExplorerDownloadPath()
        {
            var dir =
                Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Internet Explorer\Main", "Default Download Directory", null) ??
                Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\User Shell Folders", "{374DE290-123F-4565-9164-39C4925E467B}", null);
            return dir.ToString();
        }
    }

    public class OnFileDownloadedEventArgs : EventArgs
    {
        public OnFileDownloadedEventArgs(FileInfo fileInfo)
        {
            FileInfo = fileInfo;
        }

        public FileInfo FileInfo { get; }
    }
}
