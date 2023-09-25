module account {
    accountModule.factory("accountConstants", (): AccountConstants => {
        return {
            changePassword: {
                errorMessage: {
                    loginIdRequired: "Login ID required.",
                    passwordDoNotMatch: "Password does not match.",
                    tempPasswordExpired: "Temporary password has expired.",
                    passwordComplexity: 'Passwords must be at least 10 characters long and must contain at least three of these four character types: uppercase letter, lowercase letter, number, and a special character (! @@ # $ % +).'
                },
                loginUrl: "/EM/Account/Login"
            }
        }
    });
}
