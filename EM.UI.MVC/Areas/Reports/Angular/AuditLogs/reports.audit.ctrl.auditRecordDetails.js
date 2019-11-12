
(function () {
    angular.module('reports.audit').controller('auditRecordDetailsController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$state", "auditSvc", "$uibModalInstance", "record"];
    function ctrlFn($scope, $state, auditSvc, $uibModalInstance, record) {
        var vm = this;
        vm.service = auditSvc;
        vm.record = record;

        vm.cancel = function () {
            $uibModalInstance.dismiss();
        }
    }

})();