
(function() {
    angular.module('reports.audit').controller('reportAuditHeaderController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$state", "auditSvc"];
    function ctrlFn($scope, $state, auditSvc) {
        var vm = this;
        vm.service = auditSvc;

    }

})();