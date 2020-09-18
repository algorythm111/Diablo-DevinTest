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
                [PackageType.ExerciseAgreement]: {
                    description: "Exercise Agreement Package",
                    enum: PackageType.ExerciseAgreement
                },
                [PackageType.GrantAcceptance]: {
                    description: "Grant Acceptance Package",
                    enum: PackageType.GrantAcceptance
                },
                [PackageType.CertificateRepresentation]: {
                    description: "Certificate Representation Package",
                    enum: PackageType.CertificateRepresentation
                },
                [PackageType.SeedCapitalAcceptance]: {
                    description: "Seed Capital Acceptance Package",
                    enum: PackageType.SeedCapitalAcceptance
                },
                [PackageType.Signature]: {
                    description: "Document Signature Package",
                    enum: PackageType.Signature
                },
                [PackageType.StandAlone]: {
                    description: "Stand Alone",
                    enum: PackageType.StandAlone
                }
            }
        }

        angular.module("admin.documentManagement.documentPackages")
            .value("admin.documentmanagement.documentPackages.enumDetailLookup", enumDetailLookup);
    })();
}