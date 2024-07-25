namespace EM.LogiServices.Common
{
    /// <summary>
    /// Contains Logi Contants
    /// </summary>
    public static class Constants
    {

        public const string LOGI_BASE_URL_KEY = "LogiBaseUrl";
        public const string SESSIONID = "sessionId";
        public const string APPLICATION_TYPE_JSON = "application/json";
        public const string ADMINCREDS = "LogiAdCrds";
        public const string DEFAULT_ACCOUNT_TYPE = "LocalUser";
        public const string CUSTOM_ATTRIBUTE_USER_ID = "a7bad3b6-632c-4522-9fe9-585bf6e085ba";//"UserId";
        public const string CUSTOM_ATTRIBUTE_COMPANY_ID = "2e950a23-d871-4ca0-9a3c-e0cf825b1da7";//"CompanyID";
        public const string EXPECTED_EXCEPTION_NOT_FOUND = "Dundas.BI.NotFoundException";
        public static readonly string SERVER_ERROR = "Server Error";

        // Routes
        public const string LOGI_LOG_ON_ROUTE = "/Api/LogOn/";
        public const string LOGI_GROUP_ROUTE = "API/Group/";
        public const string LOGI_ACCOUNT_ROUTE = "API/Account/";
        public const string LOGI_ACCOUNT_NAME_ROUTE = LOGI_ACCOUNT_ROUTE + "Name/";
        public const string LOGI_LOG_ON_TOKEN = LOGI_LOG_ON_ROUTE + "Token/";
    }
}
