(function () {
    angular.module('account').controller('changePasswordController', ctrlFn);

    ctrlFn.$inject = ["acctProfileGatewaySvc", "$window", "accountConstants"];
    function ctrlFn(acctProfileGatewaySvc, $window, accountConstants) {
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
        me.tempPasswordExpired = false;
        me.constants = accountConstants;

        me.allChanges = function() {
            me.errrMessage = '';
            me.passwordChangedSuccessfully = false;
            me.tempPasswordExpired = false;
        };

        me.changePassword = function() {
            if (me.confirmPassword !== me.newPassword) {
                me.errMessage = me.constants.changePassword.errorMessage.passwordDoNotMatch;
                return;
            }
            if (me.loginId === '') {
                me.errMessage = me.constants.changePassword.errorMessage.loginIdRequired;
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
            promise.then(function(result) {
                if (result.successful) {
                    me.passwordChangedSuccessfully = true;
                }
            });

            promise.catch(function(result) {
                me.errMessage = result.data.errors[0];
                if (me.errMessage.indexOf(me.constants.changePassword.errorMessage.tempPasswordExpired) >= 0) {
                    me.tempPasswordExpired = true;
                }
            });

            promise.finally(function() {
                me.changeDisabled = false;
                me.spinnerActive = false;
            });
        };

        me.goToLogin = function() {
            $window.location.href = me.constants.changePassword.loginUrl;
        };


    }

})();