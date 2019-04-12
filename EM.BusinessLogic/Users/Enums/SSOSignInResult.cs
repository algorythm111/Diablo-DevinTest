namespace EM.BusinessLogic.Users.Enums
{
    /// <summary>
    /// Possible outcomes for a SSO sign in attempt
    /// </summary>
    public enum SSOSignInResult
    {
        /// <summary>
        /// Everything went fine
        /// </summary>
        SUCCESS,

        /// <summary>
        /// Unable to decrypt the supplied hash in the query string
        /// </summary>
        DECRYPTION_FAILED,

        /// <summary>
        /// Unable to read the timestamp parameter in the query string
        /// </summary>
        INVALID_TIMESTAMP,

        /// <summary>
        /// Token timestamp indicates it has expired
        /// </summary>
        TOKEN_EXPIRED,

        /// <summary>
        /// Timestamp is not numeric
        /// </summary>
        TOKEN_INVALID,

        /// <summary>
        /// Query string parameter for company lookup is invalid
        /// </summary>
        TOKEN_INVALID_1,

        /// <summary>
        /// Could not find associated login ID
        /// </summary>
        TOKEN_INVALID_2,

        /// <summary>
        /// The wrong number of parameters were presented in the query string
        /// </summary>
        INCORRECT_DATA_FORMAT,

        /// <summary>
        /// Missing query string
        /// </summary>
        NO_DATA,

        /// <summary>
        /// The SSO user role is not permitted to sign in via SSO
        /// </summary>
        ROLE_NOT_ALLOWED,

        /// <summary>
        /// Request did not contain SAML XML
        /// </summary>
        FAILED_TO_OBTAIN_SAML_XML,

        /// <summary>
        /// Bad SAML XML
        /// </summary>
        SAML_NOT_ABLE_TO_BE_CONVERTED_TO_OBJECT,

        /// <summary>
        /// SAML response not in request
        /// </summary>
        NO_SAML_RESPONSE,

        MULTIPLE_ASSERTIONS,

        NEITHER_SAML_RESPONSE_NOR_ASSERTION_SIGNED,

        RESPONSE_SIGNATURE_BUT_NO_ISSUER_SUPPLIED,

        UNABLE_TO_IMPORT_PROVIDERS_PUBLIC_KEY_FOR_RESPONSE,

        RESPONSE_SIGNATURE_FAILED,

        PROVIDER_REQUIRED_TO_USE_ENCRYPTED_ASSERTIONS_AND_NO_ENCRYPTED_ASSERTIONS_EXIST,

        PROVIDER_USING_ENCRYPTED_ASSERTIONS_AND_NOT_ASSOCIATED_WITH_PRIVATE_CERT,

        ASSERTION_NOT_FOUND,

        UNABLE_TO_IMPORT_PROVIDERS_PUBLIC_KEY_FOR_ASSERTION,

        ASSERTION_SIGNATURE_FAILED,

        USER_SHOULD_BE_IN_ASSERTION_ATTRIBUTE,

        USER_SHOULD_BE_IN_ASSERTION_ISSUER,

        USER_SHOULD_BE_IN_ASSERTION_SUBJECT,

        COMPANY_ELEMENT_NOT_IN_SSO_PROVIDER_SPECIFIED_LOCATION,

        EASI_ASSERTION_NOT_FOUND,

        TOKEN_HAS_BEEN_USED,

        FEDERATED_USER_LOOKUP_ERROR,

        FEDERATED_USER_NOT_FOUND,

        PROVIDER_IS_PRIVATE,

        COMPANY_NOT_ASSOCIATED_WITH_AUTH_CREDENTIALS,
        
        SAML_ASSERTION_ID_NOT_FOUND,

        TOKEN_INVALID_ROLE,

        COMPANY_NOT_ACTIVE,

        SYSADMIN_NOT_ALLOWED,

        USER_NO_RELATION_TO_IDP,

        MISSING_PROVIDER,

        COMPANY_NOT_ALLOWED,

        LOGIN_FAILED
    }
}