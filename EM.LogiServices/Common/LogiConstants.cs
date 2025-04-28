using static System.Net.WebRequestMethods;

namespace EM.LogiServices.Common
{
    /// <summary>
    /// Contains Logi Contants
    /// </summary>
    public static class LogiConstants
    {
        public const string LOGI_BASE_URL_KEY = "LogiBaseUrl";
        public const string LOGI_COMPOSER_ROUTE = "/discovery/api/";
        public const string LOGI_DUNDAS_ROUTE = "/managed/api/"; 
        public const string SESSIONID = "sessionId";
        public const string LOGISESSIONID = "LogiSessionId";
        public const string LOGISESSIONTOKEN = "LogiSessionToken";
        public const string DATADISCOVERYSESSIONID = "DataDiscoverySessionId";
        public const string DATADISCOVERYSESSIONTOKEN = "DataDiscoverySessionToken";
        public const string APPLICATION_TYPE_JSON = "application/json";
        public const string APPLICATION_TYPE_VND = "application/vnd.composer.v3+json";
        public const string LOGIADMINUSERNAME = "LogiAdmnUserName";
        public const string LOGIADMINPWD = "LogiAdmnPwd";
        public const string DEFAULT_ACCOUNT_TYPE = "LocalUser";
        public const string CUSTOM_ATTRIBUTE_USER_ID = "UserId";
        public const string CUSTOM_ATTRIBUTE_COMPANY_IDs = "CompanyIDs";
        public const string CUSTOM_ATTRIBUTE_COMPANY_IDs_STRING = "CompanyIDs_String";

        public const string EXPECTED_EXCEPTION_NOT_FOUND = "Dundas.BI.NotFoundException";
        public const string EXPECTED_ACCOUNT_CREATION_ERROR = "Account Creation Failed.";
        public const string EXPECTED_GROUP_DATASOURCE_PERMISSION_ERROR = "Datasource permission Failed.";
        public const string EXPECTED_TOKEN_ERROR = "Error getting Token.";
        public const string EXPECTED_ADMIN_SESSION_ERROR = "Error in Admin session on Logi Symphony.";
        public static readonly string SERVER_ERROR = "Server Error";
        public static readonly string AUTHORIZATION = "Authorization";
        public static readonly string BEARER = "Bearer";
        public const string CUSTOM_ATTRIBUTE_SHOWPARAMETERSONREPORT = "ShowParametersOnReport";
        public const string LOGI_DEFAULT_PROJECT = "LogiDefaultProject";
        public const string LOGI_COMPOSER_GROUP_UPDATE_FAILED = "Logi Composer Group Update Failed";
        public const string LOGI_DEFAULT_CHECK_ATTRIBUTE_IN_VDD = "LogiDefaultCheckAttributeInVDD";
        // Routes
        public const string LOGI_LOG_ON_ROUTE = "LogOn/";
        public const string LOGI_LOG_ON_TOKEN = LOGI_LOG_ON_ROUTE + "Token/";
        public const string LOGI_CUSTOM_ATTRIBUTE_ROUTE = "customattributes/";
        public const string LOGI_USER_EXISTING_CUSTOM_ATTRIBUTE = "/CustomAttributes/GetEffectiveValuesForAccount/";
    }
}
