namespace EM.Utilities
{
    public static class ConstantProvider
    {
        /// <remarks>
        /// This pattern must support both c# regexes and persistence layer regexes.
        /// </remarks>
        public static string SimpleEmailRegexPattern = @"^[^.].{1,}@.{1,}[^.](:?\.\w{1,}){0,1}$";
        /// <remarks>
        /// This pattern must support both c# regexes and persistence layer regexes.
        /// </remarks>
        public static string SimplePhoneRegexPattern = @"^\d{10,14}$";
        /// <remarks>
        /// This pattern must support both c# regexes and persistence layer regexes.
        /// </remarks>
        public static string SimpleE164PhoneRegexPattern = @"^\+\d+$";
        /// <summary>
        /// This is the name for the "system" user
        /// </summary>
        public static string SystemUserName = "System";

        public static string SendGridCustomArgNotificiationId = "certentNotificationId"; // Resolve: Is this a proper value? I feel something like SendGridNotificationId would be better.

        public static string SendGridCustomArgOrigin = "certentOrigin";

        public static string BlankMultipleReDates = "Blank Retirement Eligibility Date for grants : {0}, {1}...";

        public static string BlankReDate = "Blank Retirement Eligibility Date for grant : {0}";

        /// <summary>
        /// This is the member type for datacube folder in Field Level Restriction masking.
        /// </summary>
        public const string DatacubeFolderMemberType = "D";
        /// <summary>
        /// This is the parent member id for datacube folder in Field Level Restriction masking.
        ///</summary>
        public const decimal DatacubeFolderParentMemberId = 1164;
    }
}
