
(function() {
    angular.module('reports.audit').controller('reportAuditHeaderController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$state", "auditSvc", "$localStorage", "$window"];
    function ctrlFn($scope, $state, auditSvc, $localStorage, $window)   {
        var vm = this;
        vm.service = auditSvc;
        vm.enableAuditUI = $localStorage.userProfileLocal.enableAuditUI;

        if(!vm.enableAuditUI) {
            $window.location.href = '/EM/Error/Unauthorized';
        }
    }

})();