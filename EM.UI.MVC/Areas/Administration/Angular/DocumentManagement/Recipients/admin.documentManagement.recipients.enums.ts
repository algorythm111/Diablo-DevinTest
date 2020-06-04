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

    //are these the same?
    const enum AttachmentType {
        EquityHolder = "EquityHolder",
        Grants = "Grants",
        Plans = "Plans",
        PublicToPortalUsers = "PublicToPortalUsers",
        SeedCapital = "SeedCapital",
        GrantAcceptanceCode = "GrantAcceptanceCode",
        Securities = "Securities",
        SecurityIssues = "SecurityIssues"
    }

    const enum RecipientLinkType {
        EquityHolder = "EquityHolder",
        Exercise = "Exercise",
        GrantPackageCode = "GrantPackageCode",
        Plan = "Plan",
        RsAward = "RsAward",
        Security = "Security",
        SecurityIssue = "SecurityIssue",
        SeedCapitalIssue = "SeedCapitalIssue",
        StockOption =  "StockOption"
    }

    const enum RecipientDynamicType {
        LinkedEquityHolders = "LinkedEquityHolders",
        LinkedGrantPackageCodes = "LinkedGrantPackageCodes",
        LinkedGrants = "LinkedGrants",
        LinkedPlans = "LinkedPlans",
        LinkedSecurities = "LinkedSecurities",
        LinkedSecurityIssues = "LinkedSecurityIssues",
        LinkedSeedCapitalIssues = "LinkedSeedCapitalIssues"
    }
}