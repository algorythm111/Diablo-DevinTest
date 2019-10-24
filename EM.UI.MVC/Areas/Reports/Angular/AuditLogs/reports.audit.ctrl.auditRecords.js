
(function () {
    'use strict';

    angular.module('reports.audit').controller('auditRecordsController', dirFn);

    dirFn.$inject = ["reportAuditHeaderController"];

    function dirFn(reportAuditHeaderController) {
        var vm = this;
        vm.header = reportAuditHeaderController;
      
    }

})();