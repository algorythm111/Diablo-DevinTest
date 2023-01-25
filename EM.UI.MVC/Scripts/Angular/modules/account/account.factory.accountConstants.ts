module account {
    accountModule.factory("accountConstants", (): AccountConstants => {
        return {
            changePassword: {
                errorMessage: {
                    loginIdRequired: "Login ID required.",
                    passwordDoNotMatch: "Password does not match.",
                    tempPasswordExpired: "Temporary password has expired."
                },
                loginUrl: "/EM/Account/Login"
            }
        }
    });
}
