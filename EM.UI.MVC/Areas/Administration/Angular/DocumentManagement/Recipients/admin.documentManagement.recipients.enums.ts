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
        EquityHolder = "EquityHolder",
        CompanyContact = "CompanyContact",
        DistributionGroup = "DistributionGroup",
        NewContact = "NewContact",
        Dynamic = "Dynamic"
    }

    const enum AttachmentType {
        EquityHolder = "EquityHolder",
        Grants = "Grants",
        Plans = "Plans",
        PublicToPortalUsers = "PublicToPortalUsers",
        SeedCapital = "SeedCapital",
        GrantAcceptanceCode = "GrantAcceptanceCode",
        Securities = "Securities",
        SecurityIssues = "SecurityIssues",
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
    }

    const enum RecipientDynamicType {
        LinkedCompanyContacts = "LinkedCompanyContacts",
        LinkedDistributionGroups = "LinkedDistributionGroups",
        LinkedEquityHolders = "LinkedEquityHolders",
        LinkedGrantPackageCodes = "LinkedGrantPackageCodes",
        LinkedGrants = "LinkedGrants",
        LinkedPlans = "LinkedPlans",
        LinkedSecurities = "LinkedSecurities",
        LinkedSecurityIssues = "LinkedSecurityIssues",
        LinkedSeedCapitalIssues = "LinkedSeedCapitalIssues",
        LinkedTransactions = "LinkedTransactions"
    }
}