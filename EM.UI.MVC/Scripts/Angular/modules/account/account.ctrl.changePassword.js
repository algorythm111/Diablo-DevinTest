(function () {
    angular.module('account').controller('changePasswordController', ctrlFn);

    ctrlFn.$inject = ["acctProfileGatewaySvc", "$window"];
    function ctrlFn(acctProfileGatewaySvc, $window) {
        var me = this;
        me.gateway = acctProfileGatewaySvc;
        me.loginId = '';
        me.currentPassword = '';
        me.newPassword = '';
        me.confirmPassword = '';
        me.errMessage = '';
        me.changeDisabled = false;
        me.spinnerActive = false;
        me.passwordChangedSuccessfully = false;

        me.changePassword = function () {
            if (me.confirmPassword !== me.newPassword) {
                me.errMessage = "Password does not match";
                return;
            }
            if (me.loginId === '') {
                me.errMessage = "Login ID required";
                return;
            }

            me.errMessage = '';

            var dto = {
                loginId: me.loginId,
                oldPassword: me.currentPassword,
                newPassword: me.newPassword,
                confirmPassword: me.confirmPassword
            };
            var promise = me.gateway.changePassword(dto);
            me.spinnerActive = true;
            promise.then(function (result) {
                if (result.successful) {
                    me.passwordChangedSuccessfully = true;
                } 
            });

            promise.catch(function(result) {
                me.errMessage = result.data.errors[0];
            });

            promise.finally(function () {
                me.changeDisabled = false;
                me.spinnerActive = false;
            });
        }

        me.goToLogin = function() {
            $window.location.href = '/EM/Account/Login';
        }


    }

})();