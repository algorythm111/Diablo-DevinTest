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
}