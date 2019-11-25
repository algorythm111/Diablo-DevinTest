
(function () {
    angular.module('reports.audit').controller('auditRecordDetailsController', ctrlFn);

    ctrlFn.$inject = ["$scope", "$state", "auditSvc", "$uibModalInstance", "records", "columns", "isCompare"];
    function ctrlFn($scope, $state, auditSvc, $uibModalInstance, records, columns, isCompare) {
        var vm = this;
        vm.service = auditSvc;
        vm.record = records;
        vm.columns = columns;
        vm.isCompare = isCompare;
        vm.current = {
            transtype: 'U'
        };
        vm.cancel = function () {
            $uibModalInstance.dismiss();
        }
    }

})();