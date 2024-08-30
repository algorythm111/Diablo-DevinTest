(function () {
    angular.module('reports').controller('logiReportBuilderController', ctrlFn);

    ctrlFn.$inject = ["validationService", "reportSvc", "$localStorage"];

    function ctrlFn(validationService, reportSvc, $localStorage) {
        var me = this;
        
        me.validationSvc = validationService;
        me.reportSvc = reportSvc;
        
        me.reportSvc.validationContext.activeForm = "Source";

        
        
    }
})();
