declare namespace admin.documentManagement.recipients {

    interface ISigner {
        isEquityHolder: boolean;
        id?: number;
        firstName: string,
        lastName: string,
        role: recipients.SignerRole,
        authentication: recipients.AuthenticationType,
        email: string,
        phone: string,
        recipientIndex: number,
        signOrder: number,
        isPlaceHolderSigner: boolean,
        isDistributionGroupSigner: boolean,
        isParticipantContact: boolean,
        isBeneficiary: boolean,
        isOptional: boolean,
        allowDynamicCarbonCopy: boolean,
        type: recipients.SignerSource,
        entityId: number,
        dynamicType: recipients.RecipientDynamicType,
        links: ILink[]
    }

    interface ILink {
        equityHolder?: admin.participants.IEquityHolder;
        plan?: settings.plans.IPlan;
        grant?: admin.grants.IGrant;
        grantPackageCode?: settings.utilities.lookups.services.ILookupValueDto;
        security?: settings.securities.ISecurity;
        entityId: number;
        id?: number;
        transaction?: admin.Transactions.ITransactionEvent;
        securityIssue?: admin.Transactions.ISecurityIssue;
        type: recipients.RecipientLinkType;
    }

    export interface IEnumDetailsProvider {
        AuthenticationLookup: {
            [key: string]: IEnumDetail<AuthenticationType>// Key here is the enum value. Because we are using const enum and binding it to strings, we can directly use enum as key
        };

        SignerRoleLookup: {
            [key: string]: IEnumDetail<SignerRole>
        }

        AttachmentTypeLookup: {
            [key: string]: IEnumDetail<AttachmentType>
        }

        RecepientDynamicTypeLookup: {
            [key: string]: IEnumDetail<RecipientDynamicType>
        }

        RecipientLinkType: {
            [key: string]: IEnumDetail<RecipientLinkType>
        }

        RecipientLinkTypeNumericValue: {
            [key: string]: number;
        }
    }
}