namespace EM.Services.Enums
{
    /// <summary>
    /// Reason why your sign in failed
    /// </summary>
    public static class SignInError
    {
        /// <summary>
        /// Bad password or username
        /// </summary>
        public const string Failure = "Failure";

        /// <summary>
        /// Account is disabled 
        /// </summary>
        public const string Disabled = "Disabled";

        /// <summary>
        /// Password is flagged as requiring a change
        /// </summary>
        public const string PasswordMustChange = "PasswordMustChange";

        /// <summary>
        /// Cannot determine your IP address
        /// </summary>
        public const string UnknownIp = "UnknownIp";

        /// <summary>
        /// It has been more than 24 hours since the password has been reset. Need a new reset
        /// </summary>
        public const string TemporaryPasswordExpired = "TemporaryPasswordExpired";


        /// <summary>
        /// company suspended message
        /// </summary>
        public const string CompanySuspended = "CompanySuspended";
        /// <summary>
        /// no access message
        /// </summary>
        public const string NoAccess = "NoAccess";
        /// <summary>
        /// missing role message
        /// </summary>
        public const string MissingRole = "MissingRole";

    }
}