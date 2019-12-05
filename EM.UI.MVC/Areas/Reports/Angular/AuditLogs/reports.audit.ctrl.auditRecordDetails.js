
(function () {
    angular.module('reports.audit').controller('auditRecordDetailsController', ctrlFn);

    ctrlFn.$inject = ["auditSvc", "$uibModalInstance", "records", "columns", "isCompare", "keys"];
    function ctrlFn(auditSvc, $uibModalInstance, records, columns, isCompare, keys) {
        var vm = this;
        vm.service = auditSvc;
        vm.record = records;
        vm.columns = columns;
        vm.isCompare = isCompare;
        vm.filters = {};
        vm.current = {};
        vm.modalInitialized = false;
        vm.currentRecordDeleted = false;

        keys.forEach(function (key) {
            if (isCompare) {
                vm.filters[key] = records[0][key];
            } else {
                vm.filters[key] = records[key];
            }
        });

        vm.service.loadCurrentRecord(vm.service.activeTab.nodeId, vm.filters).then(function (result) {
            if (result.data) {
                vm.current = result.data[0];
                if (!vm.current) {
                    vm.currentRecordDeleted = true;
                }
            }
        }).catch(function (err) {

        }).finally(function () {
            vm.modalInitialized = true;
        });

        vm.cancel = function() {
            $uibModalInstance.dismiss();
        };
    }

})();