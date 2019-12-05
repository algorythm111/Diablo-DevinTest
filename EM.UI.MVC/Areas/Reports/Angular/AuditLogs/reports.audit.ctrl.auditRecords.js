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
        vm.service.isInitialized = false;

        vm.reloadList = function() {
            $state.reload();
        };
        
        vm.documentDetail = function (rowEntity, isCompare) {
            uiAlertsService.clearAlerts();
            var columns = [];
            var entityKeys = rowEntity;
            var keys = [];
            var canCompare = true; 

            vm.service.treePlugin.getNodes().forEach(function (node) {
                if (node.data.nodeId === vm.service.activeTab) {
                    keys = node.data.keys;
                }
            });

            if (isCompare) {
                entityKeys = rowEntity[0];
                keys.forEach(function (item){
                    if (rowEntity[0][item] !== rowEntity[1][item]) {
                        uiAlertsService.clearAlerts();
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
                    size: 'lg',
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
            var promise = vm.service.loadAuditRecords(vm.service.activeTab, pageSize, pageNum, filters, sort);
            return promise;
        };

        vm.columnDef = function (tableName) {
            vm.service.loadColumnDef(tableName).then(function (results) {
                //vm.columnDefs.length = 0;
                results.data.forEach(function (item, index) {
                    var column = ['DATE', 'DATETIME'].indexOf(item.datA_TYPE) < 0
                        ? {
                            field: item.columN_NAME.toLowerCase(),
                            displayName: item.columN_NAME,
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            minWidth: 150,
                            width: "*"
                        }
                        : {
                            field: item.columN_NAME.toLowerCase(),
                            displayName: item.columN_NAME,
                            visible: true,
                            enableCellEdit: false,
                            enableColumnMenu: false,
                            cellFilter: "date:'MM/dd/yyyy'",
                            filterCellFiltered: true,
                            type: 'date',
                            minWidth: 150,
                            width: "*"
                        };
                    vm.columnDefs.push(column);
                });
            }).catch(function(err){
                vm.service.isInitialized = true;
            });
        };

        vm.removeCachedColumns = function() {
            var storagePrefix = "ui-grid-" + $location.absUrl();
            $sessionStorage[storagePrefix] = {
                availableCols: [],
                columnDefs: [],
                selectedCols: []
            };
        };

        vm.init = function() {
            uiAlertsService.clearAlerts();
            vm.removeCachedColumns();
            var currentFilters = [];
            var allFilters = {};

            vm.service.treeSelected.forEach(function (node) {
                if (node.nodeId === vm.service.activeTab) {
                    currentFilters = node.filters;
                }
            });

            Object.entries(vm.service.filterValues).forEach(function(keyVal) {
                if (keyVal[0] && keyVal[1]) {
                    var temp;
                    if (currentFilters.includes(keyVal[0]) || ['transdate', 'ahloginid', 'ahfirstname', 'ahlastname'].includes(keyVal[0])) {
                        if (keyVal[0] === "transdate") {

                            var tempArr = [];

                                if (keyVal[1].hasOwnProperty("0")) {
                                    tempArr.push(keyVal[1][0] && keyVal[1][0].toLocaleString());
                                } else {
                                    tempArr.push(null);
                                }
                                if (keyVal[1].hasOwnProperty("1")) {
                                    tempArr.push(keyVal[1][1] && keyVal[1][1].toLocaleString());
                                } else {
                                    tempArr.push(null);
                                }
                                vm.filters[keyVal[0]] = tempArr;
                                allFilters[keyVal[0]] = tempArr;
                        } else {
                            if (keyVal[0].indexOf('date') >= 0) {
                                temp = keyVal[1].toLocaleDateString();
                            } else {
                                temp = keyVal[1];
                            }
                            vm.filters[keyVal[0]] = [temp];
                            allFilters[keyVal[0]] = [temp];
                        }
                    } else {
                        if (keyVal[0].indexOf('date') >= 0 && keyVal[1]) {
                            temp = keyVal[1].toLocaleDateString();
                        } else {
                            temp = keyVal[1];
                        }
                        allFilters[keyVal[0]] = [temp];
                    }

                }
            });

            vm.service.loadTabCounts(vm.service.nodeSelected.nodeDataItem.data.nodeId, allFilters).then(function (results) {
                vm.tabs = results.data;
                var currName = "";
                vm.tabs.forEach(function (item) {
                    if (item.nodeId === vm.service.activeTab) {
                        currName = item.tableName;
                    }
                });
                if (!currName && vm.tabs && vm.tabs.length > 0) {
                    vm.service.activeTab = vm.tabs[0].nodeId;
                    currName = vm.tabs[0].tableName;
                }
                if (currName) {
                    vm.columnDef(currName);
                }
                vm.service.isInitialized = true;
            }).catch(function (err) {

            });
        };

        vm.detailsCompare = function() {
            if ($scope.selectedRows.rows.length === 0) {
                uiAlertsService.clearAlerts();
                uiAlertsService.addNew("validation", null, "Must select at least one record for comparison.");
                return;
            }

            if ($scope.selectedRows.rows.length > 2) {
                uiAlertsService.clearAlerts();
                uiAlertsService.addNew("validation", null, "Maximum of two records can be selected for comparison.");
                return;
            }
            vm.documentDetail($scope.selectedRows.rows.length > 1 ? $scope.selectedRows.rows : $scope.selectedRows.rows[0], $scope.selectedRows.rows.length === 2);
        };

        vm.deleteFilter = function (key, isTransDate) {
            if (isTransDate) {
                delete vm.service.filterValues.transdate[key];
                if (!vm.service.filterValues.transdate[0] && !vm.service.filterValues.transdate[1]) {
                    delete vm.service.filterValues.transdate;
                }
            } else {
                delete vm.service.filterValues[key];
            }
            vm.reloadList();
        };

        vm.actionList = [
            {
                displayName: 'Compare',
                action: vm.detailsCompare,
                safeForReadOnly: true
            }
        ];

        vm.changeTab = function (tab) {
            vm.service.activeTab = tab.nodeId;
            vm.reloadList();
        };

        if(!vm.service.nodeSelected) {
            $state.go('Filters');
        } else {
            vm.init();
        }
    }
})();