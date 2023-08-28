module account {
    import ILocationService = ng.ILocationService;

    function resetPasswordController(acctProfileGatewaySvc: any, $window: ng.IWindowService, accountConstants: AccountConstants, $location: ILocationService): void {
        var vm = this;

        vm.gateway = acctProfileGatewaySvc;
        vm.loginId = "";
        vm.resetPasswordToken = "";
        vm.newPassword = "";
        vm.confirmPassword = "";
        vm.errMessage = "";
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
            this.tempPasswordExpired = false;
        };

        vm.changePassword = () => {
            if (this.confirmPassword !== this.newPassword) {
                this.errMessage = this.constants.changePassword.errorMessage.passwordDoNotMatch;
                return;
            }

            if (this.loginId === "") {
                this.errMessage = this.constants.changePassword.errorMessage.loginIdRequired;
                return;
            }

            this.errMessage = "";

            const dto = {
                loginId: this.loginId,
                resetPasswordToken: this.resetPasswordToken,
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
                    if (vm.errMessage.indexOf(vm.constants.changePassword.errorMessage.tempPasswordExpired) >= 0) {
                        vm.tempPasswordExpired = true;
                    }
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
