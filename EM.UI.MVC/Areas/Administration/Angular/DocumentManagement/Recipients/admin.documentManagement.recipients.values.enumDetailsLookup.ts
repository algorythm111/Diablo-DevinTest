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

        //ATTACHMENT TYPES
        let attachmentTypeLookup = {};
        attachmentTypeLookup[AttachmentType.EquityHolder] = {
            description: "Participants",
            enum: AttachmentType.EquityHolder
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
            AttachmentTypeLookup: attachmentTypeLookup,
            RecepientDynamicTypeLookup: {
                [RecipientDynamicType.LinkedCompanyContacts]: {
                    description: "Linked Company Contacts",
                    enum: RecipientDynamicType.LinkedCompanyContacts
                },
                [RecipientDynamicType.LinkedDistributionGroups]: {
                    description: "Linked Distribution Groups",
                    enum: RecipientDynamicType.LinkedDistributionGroups
                },
                [RecipientDynamicType.LinkedEquityHolders]: {
                    description: "Linked Equity Holders",
                    enum: RecipientDynamicType.LinkedEquityHolders
                },
                [RecipientDynamicType.LinkedGrantPackageCodes]: {
                    description: "Linked Grant Package Codes",
                    enum: RecipientDynamicType.LinkedGrantPackageCodes
                },
                [RecipientDynamicType.LinkedGrants]: {
                    description: "Linked Grants",
                    enum: RecipientDynamicType.LinkedGrants
                },
                [RecipientDynamicType.LinkedPlans]: {
                    description: "Linked Plans",
                    enum: RecipientDynamicType.LinkedPlans
                },
                [RecipientDynamicType.LinkedSecurities]: {
                    description: "Linked Securities",
                    enum: RecipientDynamicType.LinkedSecurities
                },
                [RecipientDynamicType.LinkedSecurityIssues]: {
                    description: "Linked Security Issues",
                    enum: RecipientDynamicType.LinkedSecurityIssues
                },
                [RecipientDynamicType.LinkedSeedCapitalIssues]: {
                    description: "Linked SeedCapital Issues",
                    enum: RecipientDynamicType.LinkedSeedCapitalIssues
                },
            }

        }

        angular.module("admin.documentmanagement.contactinfo")
            .value("admin.documentmanagement.contactinfo.enumDetailLookup", enumDetailLookup);
    })();
}