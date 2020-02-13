using System;
using System.Collections.Generic;
using System.Text;
using EM.BusinessLogic.Enums;

namespace EM.BusinessLogic.Users
{
    /// <summary>
    /// Instantiated per request and loaded from Oracle
    /// </summary>
    public class SessionValues
    {
        public SessionValues()
        {
            AccessiblePaths = new List<string>();
        }

        public int ActualCompanyId { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public int SessionID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int UserID { get; set; }

        /// <summary>
        /// SUID from the legacy system. Still used to uniquely identify a session in Oracle.
        /// </summary>
        public string SUID { get; set; }

        public int CompanyID
        {
            get => Role == RoleEnum.NewAdvisor ? ProxyCompanyID : ActualCompanyId;
            set => ActualCompanyId = value;
        }

        public RoleEnum Role
        {
            get
            {
                try {
                    return (RoleEnum)RoleID;
                } catch (InvalidCastException) {
                    return RoleEnum.Undefined;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public int RoleID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int ParentRoleID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int BrokerID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int BrokerCompanyID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int BrokerInterfaceID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int SecurityLevel { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int EquityHolderID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string LoginID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int ProxyEquityHolderID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int ProxyCompanyID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string IPAddress { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ClientIPAddress { get; set; }

        public List<string> AccessiblePaths { get; set; }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("SUID=" + SUID + ",");
            sb.Append("SessionID=" + SessionID + ",");
            sb.Append("UserID=" + UserID + ",");
            sb.Append($"CompanyID={ActualCompanyId},");
            //sb.Append("CompanyID=" + CompanyID + ",");
            sb.Append("RoleID=" + RoleID + ",");
            sb.Append("IPAddress=" + IPAddress);
            return sb.ToString();
        }
    }
}