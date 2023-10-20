module account {
    import ILocationService = ng.ILocationService;

    function resetPasswordController(acctProfileGatewaySvc: any, $window: ng.IWindowService, accountConstants: AccountConstants, $location: ILocationService): void {
        var vm = this;

        vm.gateway = acctProfileGatewaySvc;
        vm.resetPasswordToken = "";
        vm.newPassword = "";
        vm.confirmPassword = "";
        vm.errMessage = "";
        vm.loginId = ""
        vm.changeDisabled = false;
        vm.spinnerActive = false;
        vm.passwordResetSuccessfully = false;
        vm.constants = accountConstants;

        vm.$onInit = (): void => {
            vm.resetPasswordToken = vm.getResetPasswordKey();
        }

        vm.getResetPasswordKey = () => {
            const matchResult = $location.absUrl().match(/key=([^&]*)/);
            return matchResult.length >= 2 ? matchResult[1] : null;
        }

        vm.allChanges = () => {
            this.errMessage = "";
            this.passwordChangedSuccessfully = false;
        };

        vm.resetPassword = () => {
            if (this.confirmPassword !== this.newPassword) {
                this.errMessage = this.constants.changePassword.errorMessage.passwordDoNotMatch;
                return;
            }

            this.errMessage = "";

            const dto = {
                resetPasswordToken: this.resetPasswordToken,
                loginId: this.loginId,
                newPassword: this.newPassword,
                confirmPassword: this.confirmPassword
            };

            this.spinnerActive = true;

            this.gateway.resetPassword(dto)
                .then((result: any) => {
                    if (result.successful) {
                        vm.passwordChangedSuccessfully = true;
                    }
                }).catch((result: any) => {
                    vm.errMessage = result.data.errors[0];
                }).finally(() => {
                    vm.changeDisabled = false;
                    vm.spinnerActive = false;
                });
        };

        vm.goToLogin = () => {
            $window.location.href = this.constants.changePassword.loginUrl;
        };
    }

    resetPasswordController.$inject = ["acctProfileGatewaySvc", "$window", "accountConstants", "$location"];
    accountModule.controller("resetPasswordController", resetPasswordController);
}
