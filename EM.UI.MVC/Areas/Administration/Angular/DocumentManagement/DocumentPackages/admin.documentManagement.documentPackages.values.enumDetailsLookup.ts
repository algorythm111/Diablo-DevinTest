namespace admin.documentManagement.documentPackages {
    (function () {
        let enumDetailLookup: IEnumDetailsProvider = {
            PackageLinkedTypeLookup: {
                [PackageLinkedType.LinkedEquityHolders]: {
                    description: "Linked Equity Holders",
                    enum: PackageLinkedType.LinkedEquityHolders
                },
                [PackageLinkedType.LinkedGrantPackageCodes]: {
                    description: "Linked Grant Package Codes",
                    enum: PackageLinkedType.LinkedGrantPackageCodes
                },
                [PackageLinkedType.LinkedGrants]: {
                    description: "Linked Grants",
                    enum: PackageLinkedType.LinkedGrants
                },
                [PackageLinkedType.LinkedPlans]: {
                    description: "Linked Plans",
                    enum: PackageLinkedType.LinkedPlans
                },
                [PackageLinkedType.LinkedSecurities]: {
                    description: "Linked Securities",
                    enum: PackageLinkedType.LinkedSecurities
                },
                [PackageLinkedType.LinkedSecurityIssues]: {
                    description: "Linked Security Issues",
                    enum: PackageLinkedType.LinkedSecurityIssues
                },
                [PackageLinkedType.LinkedSeedCapitalIssues]: {
                    description: "Linked SeedCapital Issues",
                    enum: PackageLinkedType.LinkedSeedCapitalIssues
                },
            },
            PackageStatusLookup: {
                [PackageStatus.PendingRelease]: {
                    description: "Pending Release",
                    enum: PackageStatus.PendingRelease
                },
                [PackageStatus.Released]: {
                    description: "Released",
                    enum: PackageStatus.Released
                }
            },
            PackageTypeLookup: {
                [PackageType.Distribution]: {
                    description: "Document Distribution Package",
                    enum: PackageType.Distribution
                },
                [PackageType.ExerciseAcceptance]: {
                    description: "Exercise Acceptance Package",
                    enum: PackageType.ExerciseAcceptance
                },
                [PackageType.GrantAcceptance]: {
                    description: "Grant Acceptance Package",
                    enum: PackageType.GrantAcceptance
                },
                [PackageType.SecurityCertificate]: {
                    description: "Security Certificate Package",
                    enum: PackageType.SecurityCertificate
                },
                [PackageType.SeedCapitalAcceptance]: {
                    description: "Seed Capital Acceptance Package",
                    enum: PackageType.SeedCapitalAcceptance
                },
                [PackageType.Signature]: {
                    description: "Document Signature Package",
                    enum: PackageType.Signature
                }
            }
        }

        angular.module("admin.documentManagement.documentPackages")
            .value("admin.documentmanagement.documentPackages.enumDetailLookup", enumDetailLookup);
    })();
}