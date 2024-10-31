namespace EM.Identity.Claims
{
    /// <summary>
    /// Custom claim types. Claim types are simple strings. Since these are const, don't forget to REBUILD if they are modified.
    /// </summary>
    public static class CustomClaimTypes
    {
        public const string SUID = "SUID";
        public const string IP = "IP";
        public const string ClientIP = "ClientIP";
        public const string Session = "Session";
        public const string Company = "Company";
        public const string Broker = "Broker";
        public const string BrokerInterface = "BrokerInterface";
        public const string SecurityLevel = "SecurityLevel";
        public const string LoginID = "LoginID";
        public const string EquityHolderID = "EquityHolderID";
        public const string ProxyEquityHolderID = "ProxyEquityHolderID";
        public const string ProxyCompanyID = "ProxyCompany";
        public const string BrokerCompanyID = "BrokerCompanyID";
        public const string ParentRoleID = "ParentRoleID";
        public const string LogiSessionId = "LogiSessionId";
        public const string DataDiscoverySessionId = "DataDiscoverySessionId";

    }
}