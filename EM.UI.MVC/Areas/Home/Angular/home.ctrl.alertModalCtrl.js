"use strict";
(function () {
    angular.module("home").controller("alertModalCtrl", ctrlFn);
    //Injection notation needed for proper minification
    ctrlFn.$inject = ["homeAlertSvc", "$scope", "$uibModalInstance", "$window", "accountSvc", "roleEnum"];
    function ctrlFn(homeAlertSvc, $scope, $uibModalInstance, $window, accountSvc, roleEnum) {
        var vm = this;
        vm.redirectToLogout = function () {
            $window.location.href = '/EM/account/logout';
        };
        $scope.ok = function () {
            accountSvc.getAccountPromise().then(function (user) {
                if (user != null && user.role != null && (user.role.id === roleEnum.ESPP_Plan_Admin || user.role.id === roleEnum.ESPP_ACCOUNTING_ADMIN)) {
                    homeAlertSvc.ackESPPError();
                }
                else {
                    homeAlertSvc.ackCompanyError();
                }
            });
            $uibModalInstance.close();
        };
        $scope.cancel = function () {
            vm.redirectToLogout();
            $uibModalInstance.dismiss('cancel');
        };
    }
})();
//# sourceMappingURL=home.ctrl.alertModalCtrl.js.map