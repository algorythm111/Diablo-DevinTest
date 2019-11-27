
(function () {
    angular.module('reports.audit').controller('auditRecordDetailsController', ctrlFn);

    ctrlFn.$inject = ["auditSvc", "$uibModalInstance", "records", "columns", "isCompare", "keys"];
    function ctrlFn(auditSvc, $uibModalInstance, records, columns, isCompare, keys) {
        var vm = this;
        vm.service = auditSvc;
        vm.record = records;
        vm.columns = columns;
        vm.isCompare = isCompare;
        vm.filters = [];
        vm.current = {
            transtype: 'U'
        };

        keys.forEach(function (key) {
            if (isCompare) {
                vm.filters.push({ key: records[0][key] });
            } else {
                vm.filters.push({ key: records[key] });
            }
        });

        vm.service.loadCurrentRecord(vm.filters).then(function (result) {
            if (result.data) {
                vm.current = result.data[0];
            }
        }).catch(function (err) {

        });

        vm.cancel = function () {
            $uibModalInstance.dismiss();
        }
    }

})();