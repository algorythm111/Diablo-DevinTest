declare namespace admin.documentManagement.documentPackages {
    const enum PackageType {
        Distribution = "Distribution",
        ExerciseAgreement = "ExerciseAgreement",
        GrantAcceptance = "GrantAcceptance",
        CertificateRepresentation = "CertificateRepresentation",
        SeedCapitalAcceptance = "SeedCapitalAcceptance",
        Signature = "Signature",
        StandAlone = "StandAlone",
    }

    const enum PackageStatus {
        PendingRelease = "PendingRelease",
        Released = "Released"
    }
}