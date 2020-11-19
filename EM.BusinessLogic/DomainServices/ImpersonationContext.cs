using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.DomainServices
{
    public class ImpersonationContext
    {
        [DllImport("advapi32.dll")]
        public static extern int LogonUserA(string lpszUserName, string lpszDomain, string lpszPassword, int dwLogonType,int dwLogonProvider, ref IntPtr phToken);

        [DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern int DuplicateToken(IntPtr hToken, int impersonationLevel, ref IntPtr hNewToken);

        [DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern bool RevertToSelf();

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public static extern bool CloseHandle(IntPtr handle);

        public const int LOGON32_LOGON_NEW_CREDENTIALS = 9;
        public const int LOGON32_LOGON_INTERACTIVE = 2;
        public const int LOGON32_PROVIDER_DEFAULT = 0;
        public const int LOGON32_PROVIDER_WINNT50 = 3;

        private WindowsImpersonationContext impersonationContext;
        
        [Transaction]
        public bool ImpersonateValidUser(string userName, string domain, string password)
        {
            IntPtr token = IntPtr.Zero;
            IntPtr tokenDuplicate = IntPtr.Zero;

            if (RevertToSelf())
            {
                if (LogonUserA(userName, domain, password, LOGON32_LOGON_NEW_CREDENTIALS, LOGON32_PROVIDER_WINNT50, ref token) != 0)
                {
                    if (DuplicateToken(token, 2, ref tokenDuplicate) != 0)
                    {
                        var tempWindowsIdentity = new WindowsIdentity(tokenDuplicate);
                        impersonationContext = tempWindowsIdentity.Impersonate();
                        if (impersonationContext != null)
                        {
                            CloseHandle(token);
                            CloseHandle(tokenDuplicate);
                            return true;
                        } 
                    }
                }
            }
            if (token != IntPtr.Zero)
            {
                CloseHandle(token);
            }
            if (tokenDuplicate != IntPtr.Zero)
            {
                CloseHandle(tokenDuplicate);
            }
            return false;
        }

        [Transaction]
        public void UndoImpersonation()
        {
            impersonationContext.Undo();
        }

        // This is impersonated with credentials supplied
        [Transaction]
        public bool FileCopy(string domain, string user, string pass, string sourceFile, string destinationPath, string destinationFile)
        {
            if (ImpersonateValidUser(user, domain, pass))
            {
                if (!Directory.Exists(destinationPath))
                {
                    DirectoryInfo di = Directory.CreateDirectory(destinationPath);
                    if (!di.Exists)
                    {
                        var sMsg = "Cannot find client location. ";
                        UndoImpersonation();
                        throw new Exception(sMsg);
                    }
                }

                File.Copy(sourceFile, destinationFile, true);

                UndoImpersonation();
                return true;
            }
            return false;
        }


        [Transaction]
        public byte[] ReadAllBytes(string fileName, string ftpDomain, string ftpUser, string ftpPassword)
        {
            var result = new byte[0];
            if (ImpersonateValidUser(ftpUser, ftpDomain, ftpPassword))
            {
                result = System.IO.File.ReadAllBytes(fileName);
                UndoImpersonation();
            }

            return result;
        }

    }
}
