declare var useTotango: boolean;
declare var usePendo: boolean;
declare var useContivio: boolean;


declare const currentContext: ApplicationContext;
declare const totango: TotangoContext;
//declare var userProfile: UserProfile;
declare type AccessibleMenus = string[];
declare var totangoModules: ITotangoModules;


interface ITotangoModules {
    dashboard: string,
    grant: string,
    participant: string,
    report: string,
    setting: string
}

interface ApplicationContext {
    set: (value: string) => void;
}

interface TotangoContext {
    track: (area: string, module: string) => void;
}

interface UserProfile {
    readonly accessibleMenus?: AccessibleMenus;
    readonly brokerId?: number;
    readonly certentEmployee?: boolean;
    readonly channelPartnerId?: number;
    readonly clientCompanyId?: number;
    readonly companyCity?: string;
    readonly enableTotango?: boolean;
    readonly lastload?: Date | string;

    readonly roleId: number;
    readonly suid: string;
    readonly userId: number;
    readonly userName: string;
}