(function () {
    angular.module('reports.batch').controller('batchReportsCtrl', ctrlFn);

    ctrlFn.$inject = ["validationService", "batchReportSvc", "$scope", "$localStorage"];

    function ctrlFn(validationService, batchReportSvc, $scope, $localStorage) {
        var me = this;
        
        me.validationSvc = validationService;
        me.batchReportSvc = batchReportSvc;
        
        me.batchReportSvc.validationContext.activeForm = "Admin";
        me.batchReportDetailSection = {};
        me.batchReportDetailSection.open = true;

        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        me.localStorage = $localStorage["userProfileLocal"];
        me.accessibleMenus = me.localStorage["accessibleMenus"];
    }

})();