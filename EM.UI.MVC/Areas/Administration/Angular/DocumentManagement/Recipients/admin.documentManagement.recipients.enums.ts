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

    const enum PackageType {
        Distribution = "Distribution",
        Signature = "Signature",
        GrantAcceptance = "GrantAcceptance",
        ExerciseAcceptance = "ExerciseAcceptance"
    }

    const enum SignerSource {
        EquityHolder = "EquityHolder",
        CompanyContact = "CompanyContact",
        DistributionGroup = "DistributionGroup",
        NewContact = "NewContact"
    }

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
}