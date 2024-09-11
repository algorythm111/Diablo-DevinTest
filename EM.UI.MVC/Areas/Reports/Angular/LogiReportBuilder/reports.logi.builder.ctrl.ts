(function () {
    angular.module('reports').controller('logiReportBuilderController', ctrlFn);

    ctrlFn.$inject = ["validationService", "reportSvc", "$state", "$localStorage"];

    function ctrlFn(validationService, reportSvc, $state, $localStorage) {
        var me = this;
        
        me.validationSvc = validationService;
        me.reportSvc = reportSvc;
        
        me.reportSvc.validationContext.activeForm = "CreateReport";

        $state.go('CreateReport');

        reportSvc.isInitialized.initialized = false;
        let promise = reportSvc.getInfoForLogiReport();
        promise.then(function (response) {
            $localStorage["LogiSessionTimeout"] = response.logiSessionTimeout;
            $localStorage["LogiDiscoveryURL"] = response.logiBaseUrl + "/discovery";
        });
        
    }
})();
