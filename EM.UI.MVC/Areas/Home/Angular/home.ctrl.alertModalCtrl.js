(function() {
    angular.module("home").controller("alertModalCtrl", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["homeAlertSvc", "$scope", "$uibModalInstance", "$window", "accountSvc"];
    function ctrlFn(homeAlertSvc, $scope, $uibModalInstance, $window, accountSvc) {
        var me = this;

        me.redirectToLogout = function() {
            $window.location.href = '/EM/account/logout';
        };

        $scope.ok = function () {
            // ESPP is role 23
            accountSvc.getAccountPromise().then(function (user) {
                if (user != null && user.role != null && user.role.id === 23) {
                    homeAlertSvc.ackESPPError();
                } else {
                    homeAlertSvc.ackCompanyError();
                }
            });
            $uibModalInstance.close();
        };

        $scope.cancel = function () {
            me.redirectToLogout();
            $uibModalInstance.dismiss('cancel');
        };

     }

})();