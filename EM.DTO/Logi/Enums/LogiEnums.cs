namespace EM.DTO.Logi.Enums
{
    public enum LogiGroupOperationType : byte
    {
        Create = 0,
        Update = 1,
        Delete = 2
    }

    public enum SortDirection
    {
        Unspecified,
        Ascending,
        Descending
    }

    public enum GroupQueryField
    {
        None,
        Id,
        Name,
        Description,
        GroupKind,
        ProjectId,
        TenantId,
        CreatedTime,
        SeatKind,
        CultureName,
        TimeZoneId,
        CustomAttributes,
        ExternalId
    }

    public enum QueryFilterOperator
    {
        Equals,
        LessThan,
        LessThanOrEqualTo,
        GreaterThan,
        GreaterThanOrEqualTo,
        Contains,
        In,
        StartsWith,
        EndsWith,
        Matches,
        And,
        Or,
        Exists
    }

    public enum QueryFilterOptions
    {
        None,
        InvertOperator,
        CaseSensitive
    }
    public enum LogiServiceTypeEnum
    {
        Dundas,
        Composer
    }
}
