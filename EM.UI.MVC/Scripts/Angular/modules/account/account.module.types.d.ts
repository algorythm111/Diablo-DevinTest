declare module account {
    export interface AccountConstants {
        changePassword: {
            errorMessage: {
                loginIdRequired: string;
                passwordDoNotMatch: string;
                tempPasswordExpired: string;
                passwordComplexity: string;
            }
            loginUrl: string;
        }
    }
}
