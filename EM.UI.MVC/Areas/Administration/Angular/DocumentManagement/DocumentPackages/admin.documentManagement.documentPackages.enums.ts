declare namespace admin.documentManagement.documentPackages {
    const enum PackageType {
        Distribution = "Distribution",
        ExerciseAgreement = "ExerciseAgreement",
        GrantAcceptance = "GrantAcceptance",
        SecurityCertificate = "SecurityCertificate",
        SeedCapitalAcceptance = "SeedCapitalAcceptance",
        Signature = "Signature"
    }

    const enum PackageStatus {
        PendingRelease = "PendingRelease",
        Released = "Released"
    }
}