declare namespace admin.documentManagement.recipients {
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
    }
}