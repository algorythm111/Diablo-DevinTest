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

        let enumDetailLookup: IEnumDetailsProvider = {
            AuthenticationLookup: lookup,
            SignerRoleLookup: signerRoleLookup,
            AttachmentTypeLookup: {
                [AttachmentType.EquityHolder]: {
                    description: "Participants",
                    enum: AttachmentType.EquityHolder
                },
                [AttachmentType.Grants]: {
                    description: "Grants",
                    enum: AttachmentType.Grants
                },
                [AttachmentType.Plans]: {
                    description: "Plans",
                    enum: AttachmentType.Plans
                },
                [AttachmentType.PublicToPortalUsers]: {
                    description: "All Portal Users",
                    enum: AttachmentType.PublicToPortalUsers
                },
                [AttachmentType.SeedCapital]: {
                    description: "Seed Capital",
                    enum: AttachmentType.SeedCapital
                },
                [AttachmentType.GrantAcceptanceCode]: {
                    description: "Grant Package Codes",
                    enum: AttachmentType.GrantAcceptanceCode
                },
                [AttachmentType.Securities]: {
                    description: "Securities",
                    enum: AttachmentType.Securities
                },
                [AttachmentType.SecurityIssues]: {
                    description: "Security Transactions",
                    enum: AttachmentType.SecurityIssues
                },
                [AttachmentType.Transactions]: {
                    description: "Transactions",
                    enum: AttachmentType.Transactions
                },
                [AttachmentType.None]: {
                    description: "None",
                    enum: AttachmentType.None
                }
            },
            RecepientDynamicTypeLookup: {
                [RecipientDynamicType.LinkedCompanyContacts]: {
                    description: "Company Contacts",
                    enum: RecipientDynamicType.LinkedCompanyContacts
                },
                [RecipientDynamicType.LinkedDistributionGroups]: {
                    description: "Distribution Groups",
                    enum: RecipientDynamicType.LinkedDistributionGroups
                },
                [RecipientDynamicType.LinkedEquityHolders]: {
                    description: "Participants",
                    enum: RecipientDynamicType.LinkedEquityHolders
                },
                [RecipientDynamicType.LinkedGrantPackageCodes]: {
                    description: "Grant Package Codes",
                    enum: RecipientDynamicType.LinkedGrantPackageCodes
                },
                [RecipientDynamicType.LinkedGrants]: {
                    description: "Grants",
                    enum: RecipientDynamicType.LinkedGrants
                },
                [RecipientDynamicType.LinkedPlans]: {
                    description: "Plans",
                    enum: RecipientDynamicType.LinkedPlans
                },
                [RecipientDynamicType.LinkedSecurities]: {
                    description: "Securities",
                    enum: RecipientDynamicType.LinkedSecurities
                },
                [RecipientDynamicType.LinkedSecurityIssues]: {
                    description: "Security Transactions",
                    enum: RecipientDynamicType.LinkedSecurityIssues
                },
                [RecipientDynamicType.LinkedSeedCapitalIssues]: {
                    description: "SeedCapital Issues",
                    enum: RecipientDynamicType.LinkedSeedCapitalIssues
                },
                [RecipientDynamicType.LinkedTransactions]: {
                    description: "Transactions",
                    enum: RecipientDynamicType.LinkedTransactions
                },
                [RecipientDynamicType.LinkedNone]: {
                    description: "None",
                    enum: RecipientDynamicType.LinkedNone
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
                    description: "Participant",
                    enum: RecipientLinkType.EquityHolder
                },
                [RecipientLinkType.Exercise]: {
                    description: "Transaction ID",
                    enum: RecipientLinkType.Exercise
                },
                [RecipientLinkType.GrantPackageCode]: {
                    description: "Grant Package Code",
                    enum: RecipientLinkType.GrantPackageCode
                },
                [RecipientLinkType.PIURepurchase]: {
                    description: "Transaction ID",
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
                    description: "Transaction ID",
                    enum: RecipientLinkType.RsEvent
                },
                [RecipientLinkType.Security]: {
                    description: "Security",
                    enum: RecipientLinkType.Security
                },
                [RecipientLinkType.SecurityIssue]: {
                    description: "Certificate Number",
                    enum: RecipientLinkType.SecurityIssue
                },
                [RecipientLinkType.SeedCapitalIssue]: {
                    description: "Seed Capital ID",
                    enum: RecipientLinkType.SeedCapitalIssue
                },
                [RecipientLinkType.StockOption]: {
                    description: "Stock Option",
                    enum: RecipientLinkType.StockOption
                },
                [RecipientLinkType.Beneficiary]: {
                    description: "Beneficiary",
                    enum: RecipientLinkType.Beneficiary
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