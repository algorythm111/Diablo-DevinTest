(function () {
    angular.module('reports').controller('logiReportBuilderController', ctrlFn);

    ctrlFn.$inject = ["validationService", "reportSvc", "$state"];

    function ctrlFn(validationService, reportSvc, $state,) {
        var me = this;
        
        me.validationSvc = validationService;
        me.reportSvc = reportSvc;
        
        me.reportSvc.validationContext.activeForm = "CreateSource";

        $state.go('CreateSource');
        
    }
})();
