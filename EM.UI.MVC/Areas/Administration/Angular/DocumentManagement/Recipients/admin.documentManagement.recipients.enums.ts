declare namespace admin.documentManagement.recipients {
    const enum AuthenticationType {
        EmailTwoFactor = "EmailTwoFactor",
        None = "None",
        Portal = "Portal",
        SmsTwoFactor = "SmsTwoFactor"
    }

    const enum SignerRole {
        Signer = "Signer",
        CarbonCopy = "CarbonCopy",
        Approver = "Approver"
    }

    const enum SignerSource {
        Beneficiary = "Beneficiary",
        EquityHolder = "EquityHolder",
        CompanyContact = "CompanyContact",
        DistributionGroup = "DistributionGroup",
        NewContact = "NewContact",
        Dynamic = "Dynamic"
    }

    const enum AttachmentType {
        EquityHolder = "EquityHolder",
        GrantAcceptanceCode = "GrantAcceptanceCode",
        Grants = "Grants",
        None = "None",
        Plans = "Plans",
        PublicToPortalUsers = "PublicToPortalUsers",
        Securities = "Securities",
        SecurityIssues = "SecurityIssues",
        SeedCapital = "SeedCapital",
        Transactions = "Transactions"
    }

    const enum RecipientLinkType {
        CompanyContact = "CompanyContact",
        DistributionGroup = "DistributionGroup",
        EquityHolder = "EquityHolder",
        Exercise = "Exercise",
        GrantPackageCode = "GrantPackageCode",
        PIURepurchase = "PIURepurchase",
        Plan = "Plan",
        RsAward = "RsAward",
        RsEvent = "RsEvent",
        Security = "Security",
        SecurityIssue = "SecurityIssue",
        SeedCapitalIssue = "SeedCapitalIssue",
        StockOption = "StockOption",
        Beneficiary = "Beneficiary",
    }

    const enum RecipientDynamicType {
        LinkedCompanyContacts = "LinkedCompanyContacts",
        LinkedDistributionGroups = "LinkedDistributionGroups",
        LinkedEquityHolders = "LinkedEquityHolders",
        LinkedGrantPackageCodes = "LinkedGrantPackageCodes",
        LinkedGrants = "LinkedGrants",
        LinkedNone = "LinkedNone",
        LinkedPlans = "LinkedPlans",
        LinkedSecurities = "LinkedSecurities",
        LinkedSecurityIssues = "LinkedSecurityIssues",
        LinkedSeedCapitalIssues = "LinkedSeedCapitalIssues",
        LinkedTransactions = "LinkedTransactions",
        LinkedBeneficiary = "LinkedBeneficiary",
    }
}