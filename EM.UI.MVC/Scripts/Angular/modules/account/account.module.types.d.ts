declare module account {
    export const accountModule: ng.IModule;

    export interface AccountConstants {
        changePassword: {
            errorMessage: {
                loginIdRequired: string;
                passwordDoNotMatch: string;
                tempPasswordExpired: string;
            }
            loginUrl: string;
        }
    }
}
