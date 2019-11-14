
(function () {
    angular.module('reports.audit').controller('auditRecordDetailsController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$state", "auditSvc", "$uibModalInstance", "record", "columns"];
    function ctrlFn($scope, $state, auditSvc, $uibModalInstance, record, columns) {
        var vm = this;
        vm.service = auditSvc;
        vm.record = record;
        vm.columns = columns;
        vm.cancel = function () {
            $uibModalInstance.dismiss();
        }
    }

})();