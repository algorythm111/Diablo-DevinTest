module account {
    function changePasswordController(acctProfileGatewaySvc: any, $window: ng.IWindowService, accountConstants: AccountConstants): void {
        var vm = this;
        
        vm.gateway = acctProfileGatewaySvc;
        vm.loginId = "";
        vm.currentPassword = "";
        vm.newPassword = "";
        vm.confirmPassword = "";
        vm.errMessage = "";
        vm.changeDisabled = false;
        vm.spinnerActive = false;
        vm.passwordChangedSuccessfully = false;
        vm.tempPasswordExpired = false;
        vm.constants = accountConstants;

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
                oldPassword: this.currentPassword,
                newPassword: this.newPassword,
                confirmPassword: this.confirmPassword
            };

            this.spinnerActive = true;

            this.gateway.changePassword(dto)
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

    changePasswordController.$inject = ["acctProfileGatewaySvc", "$window", "accountConstants"];
    accountModule.controller("changePasswordController", changePasswordController);
}
