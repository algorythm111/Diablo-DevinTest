(function () {
    'use strict';

    angular.module('reports.audit').controller('auditRecordsController', dirFn);

    dirFn.$inject = ["auditSvc", "$scope", "$uibModal", "$state", "$location", "$sessionStorage", "uiAlertsService"];
    function dirFn(auditSvc, $scope, $uibModal, $state, $location, $sessionStorage, uiAlertsService) {
        var vm = this;
        vm.service = auditSvc;
        vm.columnDefs = [
            { field: "_", displayName: "", visible: true, minWidth: 150 },
            { field: "_", displayName: "", visible: true, minWidth: 150 },
            { field: "_", displayName: "", visible: true, minWidth: 150 },
            { field: "_", displayName: "", visible: true, minWidth: 150 },
            { field: "_", displayName: "", visible: true, minWidth: 150 },
            { field: "_", displayName: "", visible: true, minWidth: 150 },
            { field: "_", displayName: "", visible: true, minWidth: 150 },
            { field: "_", displayName: "", visible: true, minWidth: 150 },
            { field: "_", displayName: "", visible: true, minWidth: 150 },
            { field: "_", displayName: "", visible: true, minWidth: 150 },
            { field: "_", displayName: "", visible: true, minWidth: 150 },
            { field: "_", displayName: "", visible: true, minWidth: 150 }];
        vm.filters = {};
        $scope.selectedRows = { rows: [] };
        vm.tabs = [];
        vm.activeTab = null;
        vm.service.isInitalized = false;

        //vm.updateSelectedTable = function () {
        //    $state.reload();
        //}
        
        vm.documentDetail = function (rowEntity, isCompare) {
            uiAlertsService.clearAlerts();
            var columns = [];
            var entityKeys = rowEntity;
            var keys = vm.service.nodeSelected.nodeDataItem.data.keys;
            var canCompare = true;

            if (isCompare) {
                entityKeys = rowEntity[0];
                keys.forEach(function (item){
                    if (rowEntity[0][item] !== rowEntity[1][item]) {
                        uiAlertsService.addNew("validation", null, "Selected records are not related.  Comparison is only allowed for records with common ancestry.");
                        canCompare = false;
                        return;
                    }
                });
            } 

            if (canCompare) {
                Object.keys(entityKeys).forEach(function (val) {
                    if (!['$$hashKey', 'roW_NUMBER'].includes(val)) {
                        columns.push(val);
                    }
                });

                $uibModal.open({
                    templateUrl: "/em/Areas/Reports/Angular/AuditLogs/reports.audit.modal.auditRecordDetails.html",
                    controller: "auditRecordDetailsController",
                    controllerAs: "ctrl",
                    keyboard: false,
                    size: 'medium',
                    resolve: {
                        records: function () {
                            return rowEntity;
                        },
                        columns: function () {
                            return columns;
                        },
                        isCompare: function () {
                            return isCompare;
                        },
                        keys: function () {
                            return keys;
                        }
                    }
                });
            }
        };
        
        vm.dataPager = function(pageSize, pageNum, asOfDate, filters, sort) { 
            if (!filters) {
                filters = vm.filters;
            }
            var promise = vm.service.loadAuditRecords(pageSize, pageNum, filters, sort);
            return promise;
        };

        vm.init = function() {
            uiAlertsService.clearAlerts();
            // Remove cached data
            var storagePrefix = "ui-grid-" + $location.absUrl();
            $sessionStorage[storagePrefix] = {
                availableCols: [],
                columnDefs: [],
                selectedCols: []
            };

            Object.entries(vm.service.filterValues).forEach(function(keyVal) {
                if (keyVal[0] && keyVal[1] && (vm.service.nodeSelected.nodeDataItem.data.keys.includes(keyVal[0]) || ['transdate', 'ahloginid', 'firstname', 'lastname'].includes(keyVal[0]))) {
                    if (keyVal[0] === "transdate") {
                        vm.filters[keyVal[0]] = keyVal[1];
                    } else {
                        vm.filters[keyVal[0]] = [keyVal[1]];
                    }
                } 
            });

            vm.service.loadColumnDef().then(function (results) {
                vm.columnDefs.length = 0;
                results.data.forEach(function (item, index) {
                    vm.columnDefs.push(
                        { 
                            field: item.columN_NAME.toLowerCase(), 
                            displayName: item.columN_NAME,
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150,
                            width: "*"
                        }
                    );
                });
            }).catch(function(err){}
            );

            vm.service.loadTabCounts(vm.filters).then(function (results) {
                vm.tabs = results.data;
                vm.activeTab = vm.tabs[0].nodeId;
            }).catch(function (err) {

            }).finally(function () {
                vm.service.isInitalized = true;
            });
        };

        vm.detailsCompare = function() {
            if ($scope.selectedRows.rows.length !== 2) {
                uiAlertsService.clearAlerts();
                uiAlertsService.addNew("validation", null, "Must select at least one (maximum of two) records for comparison.");
                return;
            }
            vm.documentDetail($scope.selectedRows.rows, true);
        };

        vm.actionList = [
            {
                displayName: 'Compare',
                action: vm.detailsCompare,
                safeForReadOnly: true
            }
        ];

        vm.changeTab = function (table) {
            vm.activeTab = table;
        };

        if(!vm.service.nodeSelected) {
            $state.go('Filters');
        } else {
            vm.init();
        }
    }
})();