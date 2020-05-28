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
        DocumentDistributionPackage = "DocumentDistributionPackage",
        DocumentSignaturePackage = "DocumentSignaturePackage",
        GrantAcceptancePackage = "GrantAcceptancePackage",
        ExerciseAcceptancePackage = "ExerciseAcceptancePackage"
    }

    const enum SignerSource {
        Participant = "Participant",
        Contact = "Contact",
        DistributionGroup = "DistributionGroup",
        NewContact = "NewContact"
    }

    const enum AttachmentType {
        Participants = "Participants",
        Grants = "Grants",
        Plans = "Plans",
        PublicToPortalUsers = "PublicToPortalUsers",
        SeedCapital = "SeedCapital",
        GrantAcceptanceCode = "GrantAcceptanceCode",
        Securities = "Securities",
        SecurityIssues = "SecurityIssues"
    }
}