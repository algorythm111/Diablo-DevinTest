namespace admin.documentManagement.documentPackages {
    (function () {
        let enumDetailLookup: IEnumDetailsProvider = {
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