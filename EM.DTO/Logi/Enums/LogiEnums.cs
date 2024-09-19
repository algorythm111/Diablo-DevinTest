namespace EM.DTO.Logi.Enums
{
    public enum LogiGroupOperationType : byte
    {
        Create = 0,
        Update = 1,
        Delete = 2
    }
    public enum FileSystemQueryField : byte
    {
        None = 0,
        Id = 1,
        Name = 2,
        Description = 3,
        Location = 4,
        ObjectType = 5,
        ParentId = 6,
        PrimaryEntryId = 7,
        TenantId = 8,
        ProjectId = 9,
        CheckedOutToId = 10,
        CreatedById = 11,
        CreatedTime = 12,
        LastModifiedTime = 13,
        IsSubentry = 14,
        IsProtected = 15,
        IsTransient = 16,
        Tags = 17,
        Subtype = 18,
        ChildCount = 19,
        PrivilegeInheritanceBehavior = 20,
        CurrentRevision = 21,
        IsInactive = 22,
        LastCheckedInTime = 23,
        IsFolder = 24,
        IsTemporary = 25
    }
    public enum QueryFilterOperator : byte
    {
        Equals = 0,
        LessThan = 1,
        LessThanOrEqualTo = 2,
        GreaterThan = 3,
        GreaterThanOrEqualTo = 4,
        Contains = 5,
        In = 6,
        StartsWith = 7,
        EndsWith = 8,
        Matches = 9,
        And = 10,
        Or = 11,
        Exists = 12
    }
    public enum QueryFilterOptions : byte
    {
        None = 0,
        InvertOperator = 1,
        CaseSensitive = 2
    }
    public enum GroupKind : byte
    {
        BuiltIn = 0,
        TenantAdministrators = 1,
        TenantMembers = 2,
        Standard = 3
    }
    public enum MemberInfoKind : byte
    {
        Unknown = 0,
        Account = 1,
        LocalUserAccount = 2,
        WindowsUserAccount = 3,
        WindowsGroupAccount = 4,
        Group = 5,
        ExternalUserAccount = 6,
        ExternalGroupAccount = 7
    }
    public enum WarningCode: byte
    {
        None = 0,
        ParameterValueChanged = 1,
        InvalidParameterValue = 2,
        NoSelectionParameter = 3,
        InvalidConnectorElementScript = 4,
        InvalidMeasureScript = 5,
        InvalidFunctionSetting = 6,
        InvalidFunctionInput = 7,
        MissingScriptDependency = 8,
        InvalidMeasure = 9,
        InvalidMeasureAggregator = 10,
        InvalidHierarchy = 11,
        InvalidTransformConnection = 12,
        NoUsageElements = 13,
        MissingDataConnectorDependency = 14,
        DataProviderWarning = 15,
        SimplificationWarning = 16,
        InvalidSortCommand = 17,
        InvalidSecurityAttribute = 18,
        InvalidCountMeasureUse = 19,
        NonAggregatableHierarchy = 20,
        InvalidTopBottomTotals = 21,
        InvalidGroupCommand = 22,
        InvalidElements = 23,
        NewDependencyParameters = 24,
        StringTruncated = 25,
        TooManyLevels = 26,
        ChartCategoricalZoomingInvalid = 27,
        InvalidDynamicMeasure = 28,
        CircularReference = 29,
        MeasureScriptException = 30,
        InvalidSchema = 31
    }
}
