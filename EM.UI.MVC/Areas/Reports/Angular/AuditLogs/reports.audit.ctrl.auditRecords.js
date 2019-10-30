
(function () {
    'use strict';

    angular.module('reports.audit').controller('auditRecordsController', dirFn);

    dirFn.$inject = ["auditSvc", "$scope", "$uibModal"];

    function dirFn(auditSvc, $scope, $uibModal) {
        var vm = this;
        vm.service = auditSvc;
        vm.pageName = "Audit Records";
        vm.actionList = [];
        vm.service.isInitialized = false;
        $scope.selectedRows = { rows: [] };

        vm.documentDetail = function (rowEntity) {
            $uibModal.open({
                templateUrl: "/em/Areas/Reports/Angular/AuditLogs/reports.audit.modal.auditRecordDetails.html",
                controller: "auditRecordDetailsController",
                controllerAs: "ctrl",
                keyboard: false,
                size: 'medium',
                resolve: {
                    record: function () {
                        return rowEntity;
                    }
                }
            });
        };

        vm.findWithAttr = function (array, attr, value) {
            for (var i = 0; i < array.length; i += 1) {
                if (array[i][attr] === value) {
                    return i;
                }
            }
            return null;
        }

        vm.applyColumnSelection = function (selectedColumns, availableColumns) {
            var sortedDefs = [];
            var colLocations = [];
            selectedColumns.forEach(function (col) {
                var defIndex = vm.findWithAttr(vm.service.columnDefs, 'displayName', col);
                var def = vm.service.columnDefs[defIndex];
                def.visible = true;
                sortedDefs.push(def);
                colLocations.push(defIndex);
            });

            availableColumns.forEach(function (col) {
                var defIndex = vm.findWithAttr(vm.service.columnDefs, 'displayName', col);
                var def = vm.service.columnDefs[defIndex];
                def.visible = false;
                sortedDefs.push(def);
            });
            vm.service.columnDefs = sortedDefs;
        }
        
        vm.dataSourcePromise = vm.service.loadAuditRecords();
        vm.dataSourcePromise.then(function (results) {
            vm.service.isInitialized = true;
        });

        vm.applyColumnSelection(vm.service.selectedCols, vm.service.availableCols);
    }

})();