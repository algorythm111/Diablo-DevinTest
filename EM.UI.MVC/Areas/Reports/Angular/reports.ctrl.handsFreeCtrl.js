(function () {
    angular.module("reports").controller("handsFreeCtrl", handsFreeCtrlFn);

    handsFreeCtrlFn.$inject = ["$uibModalInstance", "reportSvc", "uiAlertsService"];

    function handsFreeCtrlFn($uibModalInstance, reportSvc, uiAlertsService) {

        var me = this;
        me.reportService = reportSvc;

        me.run = function () {
            me.reportService.runHandsFree();
            $uibModalInstance.dismiss("close");
        };

        me.close = function() {
            $uibModalInstance.dismiss("close");
        };
    }
})();