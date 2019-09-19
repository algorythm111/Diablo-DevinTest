(function () {
    angular.module('account').controller('changePasswordController', ctrlFn);

    ctrlFn.$inject = ["acctProfileGatewaySvc", "$window", "accountConstants"];
    function ctrlFn(acctProfileGatewaySvc, $window, accountConstants) {
        var vm = this;
        vm.gateway = acctProfileGatewaySvc;
        vm.loginId = '';
        vm.currentPassword = '';
        vm.newPassword = '';
        vm.confirmPassword = '';
        vm.errMessage = '';
        vm.changeDisabled = false;
        vm.spinnerActive = false;
        vm.passwordChangedSuccessfully = false;
        vm.tempPasswordExpired = false;
        vm.constants = accountConstants;

        vm.allChanges = function() {
            vm.errMessage = '';
            vm.passwordChangedSuccessfully = false;
            vm.tempPasswordExpired = false;
        };

        vm.changePassword = function() {
            if (vm.confirmPassword !== vm.newPassword) {
                vm.errMessage = vm.constants.changePassword.errorMessage.passwordDoNotMatch;
                return;
            }
            if (vm.loginId === '') {
                vm.errMessage = vm.constants.changePassword.errorMessage.loginIdRequired;
                return;
            }

            vm.errMessage = '';

            var dto = {
                loginId: vm.loginId,
                oldPassword: vm.currentPassword,
                newPassword: vm.newPassword,
                confirmPassword: vm.confirmPassword
            };
            var promise = vm.gateway.changePassword(dto);
            vm.spinnerActive = true;
            promise.then(function(result) {
                if (result.successful) {
                    vm.passwordChangedSuccessfully = true;
                }
            });

            promise.catch(function(result) {
                vm.errMessage = result.data.errors[0];
                if (vm.errMessage.indexOf(vm.constants.changePassword.errorMessage.tempPasswordExpired) >= 0) {
                    vm.tempPasswordExpired = true;
                }
            });

            promise.finally(function() {
                vm.changeDisabled = false;
                vm.spinnerActive = false;
            });
        };

        vm.goToLogin = function() {
            $window.location.href = vm.constants.changePassword.loginUrl;
        };


    }

})();