declare namespace admin.documentManagement.contactinfo {
    export interface IEnumDetail {
        description: string;
        enum: AuthenticationType;
        name: string;
    }

    export interface IEnumDetailsProvider {
        AuthenticationTypes: IEnumDetail[];
        AuthenticationLookup: {
            [key: number]: IEnumDetail
        };
    }
}