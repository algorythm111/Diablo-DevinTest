namespace admin.documentManagement.recipients {
    (function () {

        //AUTHENTICATION TYPES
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

        //SIGNER ROLES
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

        //PACKAGE TYPES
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

        //ATTACHMENT TYPES
        let attachmentTypeLookup = {};
        attachmentTypeLookup[AttachmentType.Participants] = {
            description: "Participants",
            enum: AttachmentType.Participants
        }

        attachmentTypeLookup[AttachmentType.Grants] = {
            description: "Grants",
            enum: AttachmentType.Grants
        }

        attachmentTypeLookup[AttachmentType.Plans] = {
            description: "Plans",
            enum: AttachmentType.Plans
        }

        attachmentTypeLookup[AttachmentType.PublicToPortalUsers] = {
            description: "Public to Portal Users",
            enum: AttachmentType.PublicToPortalUsers
        }

        attachmentTypeLookup[AttachmentType.SeedCapital] = {
            description: "Seed Capital",
            enum: AttachmentType.SeedCapital
        }

        attachmentTypeLookup[AttachmentType.GrantAcceptanceCode] = {
            description: "Grant Acceptance Code",
            enum: AttachmentType.GrantAcceptanceCode
        }

        attachmentTypeLookup[AttachmentType.Securities] = {
            description: "Securities",
            enum: AttachmentType.Securities
        }

        attachmentTypeLookup[AttachmentType.SecurityIssues] = {
            description: "Security Issues",
            enum: AttachmentType.SecurityIssues
        }

        let enumDetailLookup: IEnumDetailsProvider = {
            AuthenticationLookup: lookup,
            SignerRoleLookup: signerRoleLookup,
            PackageTypeLookup: packageTypeLookup,
            AttachmentTypeLookup: attachmentTypeLookup
        }

        angular.module("admin.documentmanagement.contactinfo")
            .value("admin.documentmanagement.contactinfo.enumDetailLookup", enumDetailLookup);
    })();
}