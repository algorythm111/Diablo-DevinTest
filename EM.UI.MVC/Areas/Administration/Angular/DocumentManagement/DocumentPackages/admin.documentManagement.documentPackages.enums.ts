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

    const enum PackageLinkedType {
        LinkedEquityHolders = "LinkedEquityHolders",
        LinkedGrantPackageCodes = "LinkedGrantPackageCodes",
        LinkedGrants = "LinkedGrants",
        LinkedPlans = "LinkedPlans",
        LinkedSecurities = "LinkedSecurities",
        LinkedSecurityIssues = "LinkedSecurityIssues",
        LinkedSeedCapitalIssues = "LinkedSeedCapitalIssues"
    }
}