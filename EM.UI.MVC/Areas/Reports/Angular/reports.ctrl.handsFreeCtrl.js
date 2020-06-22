(function () {
    angular.module("reports").controller("handsFreeCtrl", handsFreeCtrlFn);

    handsFreeCtrlFn.$inject = ["$uibModalInstance", "reportSvc", "uiAlertsService", "$localStorage"];

    function handsFreeCtrlFn($uibModalInstance, reportSvc, uiAlertsService, $localStorage) {

        var me = this;
        me.reportService = reportSvc;

        me.userProfile = $localStorage["userProfileLocal"] || {};
        me.companyName = me.userProfile.companyName;
        me.isBaml = /BAML/.test(me.companyName)

        me.run = function () {
            me.reportService.runHandsFree();
            $uibModalInstance.dismiss("close");
        };

        me.close = function() {
            $uibModalInstance.dismiss("close");
        };
    }
})();