using System;
using Rebex.Net;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.DomainServices
{
    public static class FileTransfer
    {
        [Trace]
        public static int DeleteFile(string ftpHost, string userName, string password, string remotePath, ref string errMsg)
        {
            var client = new Sftp();
            var ftpClnt = new Ftp();
            try
            {
                client.Connect(ftpHost, 22);
                client.Login(userName, password);
                client.DeleteFile(remotePath);
            }
            catch (Exception e)
            {
                errMsg += e.Message + "\r\n";
                ftpClnt = new Ftp();
                try
                {
                    ftpClnt.Settings.SslAcceptAllCertificates = true;
                    ftpClnt.Connect(ftpHost, 990, SslMode.Implicit);
                    ftpClnt.Login(userName, password);
                    ftpClnt.DeleteFile(remotePath);
                }
                catch (Exception e2)
                {
                    errMsg += e2.Message + "\r\n";
                    try
                    {
                        ftpClnt.Connect(ftpHost, 21);
                        ftpClnt.Login(userName, password);
                        ftpClnt.DeleteFile(remotePath);
                    }
                    catch (Exception e3)
                    {
                        errMsg += e3.Message;
                        return -1;
                    }
                }
            }
            finally
            {
                if (client != null)
                {
                    client.Disconnect();
                    client.Dispose();
                    client = null;
                }

                if (ftpClnt != null)
                {
                    ftpClnt.Disconnect();
                    ftpClnt.Dispose();
                    ftpClnt = null;
                }
            }
            return 0;
        }
    }
}
