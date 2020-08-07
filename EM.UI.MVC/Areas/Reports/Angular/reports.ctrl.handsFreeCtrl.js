(function () {
    angular.module("reports").controller("handsFreeCtrl", handsFreeCtrlFn);

    handsFreeCtrlFn.$inject = ["$uibModalInstance", "reportSvc", "uiAlertsService", "$localStorage"];

    function handsFreeCtrlFn($uibModalInstance, reportSvc, uiAlertsService, $localStorage) {

        var me = this;
        me.reportService = reportSvc;

        var userProfile = $localStorage["userProfileLocal"] || {};
        var configCompanyName = userProfile.configCompanyName;
        me.isBaml = /BAML/i.test(configCompanyName);
        me.isBamlAndCompanyNameNotABCESPP = me.isBaml && userProfile.companyId !== 664646;

        me.run = function () {
            me.reportService.runHandsFree();
            $uibModalInstance.dismiss("close");
        };

        me.close = function() {
            $uibModalInstance.dismiss("close");
        };
    }
})();