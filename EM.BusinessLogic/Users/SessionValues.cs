using System.Collections.Generic;
using System.Text;
using EM.BusinessLogic.Enums;
using Datadog.Trace.Annotations;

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

        /// <summary>
        /// Gets or sets the unique ID of the advisor company.
        /// </summary>
        /// <remarks>Used only for the <see cref="RoleEnum.NewAdvisor"/> role (<see cref="RoleID"/> equals <c>800</c>).</remarks>
        public int AdvisorCompanyId { get; set; }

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

        /// <summary>
        /// 
        /// </summary>
        public int CompanyID { get; set; }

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

        public string LogiSessionId { get; set; } = null;
        public string DataDiscoverySessionId { get; set; } = null;

        [Trace]
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("SUID=" + SUID + ",");
            sb.Append("SessionID=" + SessionID + ",");
            sb.Append("UserID=" + UserID + ",");
            sb.Append($"CompanyID={(AdvisorCompanyId > 0 ? AdvisorCompanyId : CompanyID)},");
            sb.Append("RoleID=" + RoleID + ",");
            sb.Append("IPAddress=" + IPAddress);
            sb.Append("LogiSessionId=" + LogiSessionId);

            return sb.ToString();
        }
    }
}