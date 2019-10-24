
(function () {
    'use strict';

    angular.module('reports.audit').controller('auditColumnsController', dirFn);

    dirFn.$inject = ["reportAuditHeaderController"];

    function dirFn(reportAuditHeaderController) {
        var vm = this;
        vm.header = reportAuditHeaderController;

    }

})();