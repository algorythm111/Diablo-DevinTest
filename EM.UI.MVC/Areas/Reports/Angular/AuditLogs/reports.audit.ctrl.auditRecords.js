
(function () {
    'use strict';

    angular.module('reports.audit').controller('auditRecordsController', dirFn);

    dirFn.$inject = ["auditSvc", "$scope", "$uibModal", "$state", "$location", "$sessionStorage"];

    function dirFn(auditSvc, $scope, $uibModal, $state, $location, $sessionStorage) {
        var vm = this;
        vm.service = auditSvc;
        vm.pageName = "Audit Records";
        vm.actionList = [];
        vm.filters = {};
        vm.dataTypes = {};
        vm.service.isInitialized = false;
        $scope.selectedRows = { rows: [] };

        if (!vm.service.currentNode) {
            $state.go("Trees");
        }

        var storagePrefix = "ui-grid-" + $location.absUrl();
        $sessionStorage[storagePrefix] = null;

        Object.values(vm.service.filterValues).forEach(function(entry) {
            Object.entries(entry).forEach(function (keyVal) {
                if (keyVal[0] && keyVal[1]) {
                    vm.filters[keyVal[0]] = [keyVal[1]];
                    vm.dataTypes[keyVal[0]] = vm.service.dataTypes[keyVal[0].toUpperCase()];
                };
            });
        });
        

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
        
        vm.dataSourcePromise = vm.service.loadAuditRecords(vm.filters, vm.dataTypes);
        vm.dataSourcePromise.then(function (results) {
            vm.service.isInitialized = true;
        });

        vm.applyColumnSelection(vm.service.selectedCols, vm.service.availableCols);
    }

})();