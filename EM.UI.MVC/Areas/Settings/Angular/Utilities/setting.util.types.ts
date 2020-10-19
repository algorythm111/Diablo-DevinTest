declare namespace settings.utilities {
    export interface UserAccount {
        id: number;
        loginId: string;
        displayLoginId: string;
        name: string;
        password: string;
        notUserAtLarge: boolean;
        roleName: string;
        securityLevel: string;
        upperName: string;
        lastLogin: Date;
        ssoEnabled: string;
        companyId: number;
        equityholderCode: string;
        status: string;
        passwordChangeEnabled: boolean;
        userAtLarge: string;
        changeSecurityLevel: string;
        passwordMustChange: string;
        accountDisabled: string;
        accountPermanentDisabled: string;

        actualPassword: string;
        accountDisabledStatus: string;

    }

}