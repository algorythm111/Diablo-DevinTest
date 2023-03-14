namespace EM.DTO.Documents.Enums
{
    public enum RecipientDynamicType
    {
        LinkedCompanyContacts = -1, // Not in database yet
        LinkedDistributionGroups = 1,
        LinkedEquityHolders,
        LinkedGrantPackageCodes,
        LinkedGrants,
        LinkedPlans,
        LinkedSecurities,
        LinkedSecurityIssues,
        LinkedSeedCapitalIssues,
        LinkedTransactions,
        LinkedNone, // Indicates no dynamic recipient linking
        LinkedBeneficiary,
    }
}
