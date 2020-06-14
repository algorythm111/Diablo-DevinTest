declare namespace admin.documentManagement.documentPackages {
    const enum PackageType {
        Distribution = "Distribution",
        ExerciseAcceptance = "ExerciseAcceptance",
        GrantAcceptance = "GrantAcceptance",
        SecurityCertificate = "SecurityCertificate",
        SeedCapitalAcceptance = "SeedCapitalAcceptance",
        Signature = "Signature"
    }

    const enum PackageStatus {
        PendingRelease = "PendingRelease",
        Released = "Released"
    }

    const enum EnvelopeStatus {
        Invalid= "Invalid",
        Pending = "Pending",
        Released = "Released",
        Processing = "Processing",
        WaitingForOthers = "WaitingForOthers",
        Accespted = "Accepted",
        Declined = "Declined",
        Error = "Error",
        Voided = "Voided"
    }
}