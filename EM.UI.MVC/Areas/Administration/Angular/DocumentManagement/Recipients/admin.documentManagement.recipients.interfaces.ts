declare namespace admin.documentManagement.recipients {

    interface ISigner {
        firstName: string,
        lastName: string,
        role: string,
        authentication: string,
        email: string,
        phone: string,
        ordinal: number,
        isPlaceHolderSigner: boolean,
        isDistributionGroupSigner: boolean,
        isParticipantContact: boolean,
        type: string,
        EntityId: number
    }

    //TODO(DocMgmt): Make this generic and update all consumers
    export interface IEnumDetail {
        description: string;
        enum: AuthenticationType;
    }

    export interface ISignerRoleEnumDetail {
        description: string;
        enum: SignerRole;
    }

    export interface IEnumDetailOf<T> {
        description: string;
        enum: T
    }

    export interface IEnumDetailsProvider {
        AuthenticationLookup: {
            [key: string]: IEnumDetail // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
        };

        SignerRoleLookup: {
            [key: string]: ISignerRoleEnumDetail 
        }

        PackageTypeLookup: {
            [key: string]: IEnumDetailOf<PackageType>
        }

        AttachmentTypeLookup: {
            [key: string]: IEnumDetailOf<AttachmentType>
        }
    }
}