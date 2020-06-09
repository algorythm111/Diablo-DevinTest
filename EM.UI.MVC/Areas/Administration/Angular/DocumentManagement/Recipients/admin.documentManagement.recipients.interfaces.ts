declare namespace admin.documentManagement.recipients {

    interface ISigner {
        firstName: string,
        lastName: string,
        role: recipients.SignerRole,
        authentication: recipients.AuthenticationType,
        email: string,
        phone: string,
        ordinal: number,
        isPlaceHolderSigner: boolean,
        isDistributionGroupSigner: boolean,
        isParticipantContact: boolean,
        type: recipients.SignerSource,
        entityId: number,
        dynamicType: recipients.RecipientDynamicType,
        links: ILink[]
    }

    interface ILink {
        equityHolder: admin.participants.IEquityHolder,
        plan: selectorDirectives.IPlan,
        grant: admin.grants.IGrant,
        entityId: number,
        Id: number,
        type: recipients.RecipientLinkType
    }

    //TODO(DocMgmt): Make this generic and update all consumers
    export interface IEnumDetail<T> {
        description: string;
        enum: T;
    }

    export interface IEnumDetailsProvider {
        AuthenticationLookup: {
            [key: string]: IEnumDetail<AuthenticationType>// Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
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
    }
}