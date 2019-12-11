
(function() {
    angular.module('reports.audit').controller('reportAuditHeaderController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$state", "auditSvc", "$localStorage"];
    function ctrlFn($scope, $state, auditSvc, $localStorage)   {
        var vm = this;
        vm.service = auditSvc;
        vm.unauthorizedMessage = "";
        vm.enableAuditUI = $localStorage.userProfileLocal.enableAuditUI;

        if(!vm.enableAuditUI) {
            vm.unauthorizedMessage = "UNAUTHORIZED";
        }
    }

})();