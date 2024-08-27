namespace EM.DTO.Logi
{
    public enum LogiLogOnFailureReasonDTO
    {
        Other = -1,
        None = 0,
        UnrecognizedCredentials = 1,
        AccountDisabled = 2,
        AccountExpired = 3,
        PasswordExpired = 4,
        TooManyUsersLoggedOn = 5,
        TooManySessions = 6,
        SeatLimitExceeded = 7,
        LogOnDisabled = 8,
        LogOnMethodNotAllowed = 9,
        FeatureNotEnabled = 10,
        InvalidLogOnToken = 11,
        ActiveDirectoryError = 12,
        ExcessiveLogOnFailures = 13,
        MissingWindowsCredentials = 14,
        TenantMembershipConflict = 15,
        SeatAllocationDeficit = 22,
        AccessDenied = 23,
        ApiAccountInteractive = 24,
        TooManyTenants = 25,
        AdminIPRestriction = 26,
        AccountIPRestriction = 27,
        AgreementNotAccepted = 28,
        DataDiscoveryModule = 29,
        InvalidTenant = 30,
        NoTenant = 31,
        TenantDisabled = 32
    }
}
