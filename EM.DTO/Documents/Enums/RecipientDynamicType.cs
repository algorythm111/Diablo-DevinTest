namespace EM.BusinessLogic.Documents.Enums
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
        LinkedTransactions
    }
}
