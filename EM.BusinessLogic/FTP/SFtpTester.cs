using System;
using EM.BusinessLogic.FTP.Enums;
using Rebex.Net;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.FTP
{
    public class SFtpTester
    {
        public Sftp sftpClient;
        public Ftp ftpClient;

        [Trace]
        public ConnectionResult Test(String ftpHost, String userName, String password)
        {
            sftpClient = new Sftp();
            ftpClient = new Ftp();

            bool IsSftp = true;

            try
            {
                sftpClient.Connect(ftpHost, 22);
            }
            catch (Exception)
            {
                try
                {
                    ftpClient.Settings.SslAcceptAllCertificates = true;
                    ftpClient.Connect(ftpHost, 990, SslMode.Implicit);
                    IsSftp = false;
                }
                catch (Exception)
                {
                    try
                    {
                        ftpClient.Connect(ftpHost, 21);
                        IsSftp = false;
                    }
                    catch (Exception)
                    {
                        return ConnectionResult.InvalidHost;
                    }
                }
            }

            try
            {
                if (IsSftp)
                    sftpClient.Login(userName, password);
                else
                    ftpClient.Login(userName, password);
            }
            catch (Exception)
            {
                return ConnectionResult.InvalidCredentials;
            }
            finally
            {
                if (sftpClient != null)
                {
                    sftpClient.Disconnect();
                    sftpClient.Dispose();
                    sftpClient = null;
                }

                if (ftpClient != null)
                {
                    ftpClient.Disconnect();
                    ftpClient.Dispose();
                    ftpClient = null;
                }
            }
            return 0;
        }
    }
}
