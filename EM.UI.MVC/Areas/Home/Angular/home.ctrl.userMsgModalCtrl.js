"use strict";
(function () {
    angular.module("home").controller("userMsgModalCtrl", ctrlFn);
    //Injection notation needed for proper minification
    ctrlFn.$inject = ["homeAlertSvc", "$scope", "$uibModalInstance", "$window"];
    function ctrlFn(homeAlertSvc, $scope, $uibModalInstance, $window) {
        var me = this;
        me.redirectToLogout = function () {
            $window.location.href = '/EM/account/logout';
        };
        $scope.ok = function () {
            homeAlertSvc.ackUserMsgError();
            $uibModalInstance.close();
        };
        $scope.cancel = function () {
            me.redirectToLogout();
            $uibModalInstance.dismiss('cancel');
        };
    }
})();
//# sourceMappingURL=home.ctrl.userMsgModalCtrl.js.map