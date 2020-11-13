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
        // Not MVP may be added back later
        /*signerRoleLookup[SignerRole.Approver] = {
            description: "Approver",
            enum: SignerRole.Approver,
        }*/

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
            enum: admin.documentManagement.recipients.AttachmentType.Securities
        }

        // Not MVP will be added back later
        attachmentTypeLookup[AttachmentType.SecurityIssues] = {
            description: "Security Issues",
            enum: AttachmentType.SecurityIssues
        }

        attachmentTypeLookup[AttachmentType.Transactions] = {
            description: "Transactions",
            enum: AttachmentType.Transactions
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
                [RecipientDynamicType.LinkedTransactions]: {
                    description: "Linked Transasctions",
                    enum: RecipientDynamicType.LinkedTransactions
                }
            },
            RecipientLinkType: {
                [RecipientLinkType.CompanyContact]: {
                    description: "Company Contact",
                    enum: RecipientLinkType.CompanyContact
                },
                [RecipientLinkType.DistributionGroup]: {
                    description: "Distribution Group",
                    enum: RecipientLinkType.DistributionGroup
                },
                [RecipientLinkType.EquityHolder]: {
                    description: "Equity Holder",
                    enum: RecipientLinkType.EquityHolder
                },
                [RecipientLinkType.Exercise]: {
                    description: "Exercise",
                    enum: RecipientLinkType.Exercise
                },
                [RecipientLinkType.GrantPackageCode]: {
                    description: "Grant Package Code",
                    enum: RecipientLinkType.GrantPackageCode
                },
                [RecipientLinkType.PIURepurchase]: {
                    description: "PIU Repurchase",
                    enum: RecipientLinkType.PIURepurchase
                },
                [RecipientLinkType.Plan]: {
                    description: "Plan",
                    enum: RecipientLinkType.Plan
                },
                [RecipientLinkType.RsAward]: {
                    description: "RS Award",
                    enum: RecipientLinkType.RsAward
                },
                [RecipientLinkType.RsEvent]: {
                    description: "RS Event",
                    enum: RecipientLinkType.RsEvent
                },
                [RecipientLinkType.Security]: {
                    description: "Security",
                    enum: RecipientLinkType.Security
                },
                [RecipientLinkType.SecurityIssue]: {
                    description: "Security Issue",
                    enum: RecipientLinkType.SecurityIssue
                },
                [RecipientLinkType.SeedCapitalIssue]: {
                    description: "Seed Capital Issue",
                    enum: RecipientLinkType.SeedCapitalIssue
                },
                [RecipientLinkType.StockOption]: {
                    description: "Stock Option",
                    enum: RecipientLinkType.StockOption
                },
            },
            RecipientLinkTypeNumericValue: {
                [RecipientLinkType.CompanyContact]: 1,
                [RecipientLinkType.DistributionGroup]: 2,
                [RecipientLinkType.EquityHolder]: 3,
                [RecipientLinkType.Exercise]: 4,
                [RecipientLinkType.GrantPackageCode]: 5,
                [RecipientLinkType.Plan]: 6,
                [RecipientLinkType.RsAward]: 7,
                [RecipientLinkType.Security]: 8,
                [RecipientLinkType.SecurityIssue]: 9,
                [RecipientLinkType.SeedCapitalIssue]: 10,
                [RecipientLinkType.StockOption]: 11,
            }
        }

        angular.module("admin.documentmanagement.contactinfo")
            .value("admin.documentmanagement.contactinfo.enumDetailLookup", enumDetailLookup);
    })();
}