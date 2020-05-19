declare namespace admin.documentManagement.contactinfo {
    export interface IEnumDetail {
        description: string;
        enum: AuthenticationType;
        name: string;
    }

    export interface IEnumDetailsProvider {
        AuthenticationLookup: {
            [key: number]: IEnumDetail // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
        };
    }
}