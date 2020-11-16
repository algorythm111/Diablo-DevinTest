using System;
using System.IO;
using System.Web;
using NewRelic.Api.Agent;

namespace EM.Services.Helpers
{
    /// <summary>
    /// 
    /// </summary>
    public static class FileScanner
    {
        /// <summary>
        /// Method to scan the uploaded file using Symantec DoScan.exe
        /// </summary>
        /// <param name="file"></param>
        /// <returns>bool</returns>
        [Transaction]
        public static bool ScanFile(HttpPostedFile file)
        {
            try
            {
                //int risks = 0;
                string tempFolder = @"C:\Temp\UploadDocs";
                if (!Directory.Exists(tempFolder))
                {
                    //If Directory (Folder) does not exists. Create it.
                    Directory.CreateDirectory(tempFolder);
                }
                Guid id = Guid.NewGuid();
                string filename = id.ToString() +"_" + file.FileName.Substring(file.FileName.LastIndexOf('\\') + 1);
                string targetPath = Path.Combine(tempFolder, filename);
                file.SaveAs(targetPath);
                return ReadLogFile(targetPath);
            }
            catch (Exception EX)
            {
                return false;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        [Transaction]
        public static bool IsValidUploadFileType(HttpPostedFile file)
        {
            return Path.GetExtension(file.FileName).ToLower() != ".exe" ? true : false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="imageAsByteArray"></param>
        [Transaction]
        public static bool ScanImage(byte[] imageAsByteArray)
        {
            try
            {
                string tempFolder = @"C:\Temp\UploadDocs";

                if (!Directory.Exists(tempFolder))
                {
                    //If Directory (Folder) does not exists. Create it.
                    Directory.CreateDirectory(tempFolder);
                }
                Guid id = Guid.NewGuid();
                string filename = id.ToString()+ ".png";
                string targetPath = Path.Combine(tempFolder, filename);
                //file.SaveAs(targetPath);
                File.WriteAllBytes(targetPath, imageAsByteArray);
                return ReadLogFile(targetPath);
            }
            catch (Exception EX)
            {
                return false;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="targetPath"></param>
        /// <returns></returns>
        [Transaction]
        public static bool ReadLogFile(string targetPath)
        {
            string filename = targetPath.Substring(targetPath.LastIndexOf('\\')+1);

            System.Threading.Thread.Sleep(20000);

            var logFile = @"C:\ProgramData\Symantec\Symantec Endpoint Protection\12.1.7061.6600.105\Data\Logs\AV\" + DateTime.Today.ToString("MMddyyyy") + ".Log";
            using (var stream = File.Open(logFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                var logText = "";
                using (StreamReader streamReader = new StreamReader(stream))
                {
                    while (streamReader.Peek() >= 0)
                    {
                        logText = streamReader.ReadLine();
                    }
                }
                if (logText.IndexOf(filename) > 0)
                {
                    return false; //Malicious file
                }
            }
            return true;
        }
    }
}