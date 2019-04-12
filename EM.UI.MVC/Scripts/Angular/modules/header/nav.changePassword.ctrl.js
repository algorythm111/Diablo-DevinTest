(function() {
    angular.module('nav').controller('changePasswordCtrl', ctrlFn);

    ctrlFn.$inject = ["searchGatewaySvc", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "loginId"];
    function ctrlFn(searchGatewaySvc, $q, $scope, $uibModalInstance, gatewaySvc, loginId) {
        var me = this;
        me.spinnerActive = false;
        me.gateway = gatewaySvc;
        me.dataGateway = searchGatewaySvc;
        me.loginId = loginId;
        me.currentPassword = '';
        me.newPassword = '';
        me.confirmPassword = '';
        me.errMessage = '';

        me.ok = function () {
            if (me.confirmPassword !== me.newPassword) {
                me.errMessage = "Password does not match";
                return;
            }
            me.errMessage = '';

            var dto = {
                loginId: me.loginId,
                oldPassword: me.currentPassword,
                newPassword: me.newPassword,
                confirmPassword: me.confirmPassword
            };
            var promise = me.dataGateway.changePassword(dto);
            me.spinnerActive = true;
            promise.then(function (result) {
                me.spinnerActive = false;
                if (result.successful) {
                    $uibModalInstance.close();
                } else {
                    me.errMessage = result.data.errors[0];
                }
            });
            promise.catch(function (result) {
                me.errMessage = result.data.errors[0];
            });

            promise.finally(function () {
                me.changeDisabled = false;
                me.spinnerActive = false;
            });

            
        }

        me.cancel = function () {
            $uibModalInstance.dismiss();
        }

    }

})();