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
        GrantAcceptancePackage = "GrantAcceptancePackage",
        ExerciseAcceptancePackage = "ExerciseAcceptancePackage",
        DocumentSignaturePackage = "DocumentSignaturePackage",
        DocumentDistributionPackage = "DocumentDistributionPackage"
    }

    const enum SignerSource {
        Participant = "Participant",
        Contact = "Contact",
        DistributionGroup = "DistributionGroup",
        NewContact = "NewContact"
    }
}