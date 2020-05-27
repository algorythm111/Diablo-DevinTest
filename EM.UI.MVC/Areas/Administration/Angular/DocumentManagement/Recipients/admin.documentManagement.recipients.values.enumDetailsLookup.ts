namespace admin.documentManagement.recipients {
    (function () {
        let lookup = {};
        lookup[AuthenticationType.EmailTwoFactor] = {
            description: "Email Two-Factor",
            enum: AuthenticationType.EmailTwoFactor,
        };
        lookup[AuthenticationType.Portal] = {
            description: "Participant Portal",
            enum: AuthenticationType.Portal,
        };
        lookup[AuthenticationType.SmsTwoFactor] = {
            description: "SMS Two-Factor",
            enum: AuthenticationType.SmsTwoFactor,
        };
        lookup[AuthenticationType.None] = {
            description: "None",
            enum: AuthenticationType.None,
        };

        let signerRoleLookup = {};
        signerRoleLookup[SignerRole.Signer] = {
            description: "Signer",
            enum: SignerRole.Signer,
        }
        signerRoleLookup[SignerRole.CarbonCopy] = {
            description: "Carbon Copy",
            enum: SignerRole.CarbonCopy,
        }
        signerRoleLookup[SignerRole.Approver] = {
            description: "Approver",
            enum: SignerRole.Approver,
        }

        let packageTypeLookup = {};
        packageTypeLookup[PackageType.DocumentDistributionPackage] = {
            description: "Document Distribution Package",
            enum: PackageType.DocumentDistributionPackage
        }
        packageTypeLookup[PackageType.DocumentSignaturePackage] = {
            description: "Document Signature Package",
            enum: PackageType.DocumentSignaturePackage
        }
        packageTypeLookup[PackageType.GrantAcceptancePackage] = {
            description: "Grant Acceptance Package",
            enum: PackageType.GrantAcceptancePackage
        }
        packageTypeLookup[PackageType.ExerciseAcceptancePackage] = {
            description: "Exercise Acceptance Package",
            enum: PackageType.ExerciseAcceptancePackage
        }

        let enumDetailLookup: IEnumDetailsProvider = {
            AuthenticationLookup: lookup,
            SignerRoleLookup: signerRoleLookup,
            PackageTypeLookup: packageTypeLookup
        }

        angular.module("admin.documentmanagement.contactinfo")
            .value("admin.documentmanagement.contactinfo.enumDetailLookup", enumDetailLookup);
    })();
}