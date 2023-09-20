(function () {
    'use strict';

    angular.module('reports.audit').controller('auditRecordsController', dirFn);

    dirFn.$inject = ["auditSvc", "$scope", "$uibModal", "$state", "$location", "$sessionStorage", "uiAlertsService", "$q"];
    function dirFn(auditSvc, $scope, $uibModal, $state, $location, $sessionStorage, uiAlertsService, $q) {
        var vm = this;
        vm.service = auditSvc;
        vm.tabs = [];
        vm.columnDefs = [];
        vm.filters = {};
        vm.lastDataLoadTotalResults = 0;
        vm.windowWidth = $(window).width();
        $scope.selectedRows = { rows: [] };
        vm.gridSpinnerStatus = { active: false };

        vm.reloadList = function () {
            $state.reload();
        };

        vm.documentDetail = function (rowEntity, isCompare) {
            uiAlertsService.clearAlerts();
            var columns = [];
            var entityKeys = rowEntity;
            var keys = [];
            var canCompare = true;

            vm.service.treePlugin.getNodes().forEach(function (node) {
                if (node.data.nodeId === vm.service.activeTab.nodeId) {
                    keys = node.data.keys;
                }
            });

            if (isCompare) {
                entityKeys = rowEntity[0];
                keys.forEach(function (item) {
                    if (rowEntity[0][item] !== rowEntity[1][item]) {
                        uiAlertsService.clearAlerts();

                        var toUpper = function (x) {
                            return x.toUpperCase();
                        };

                        keys = keys.map(toUpper);
                        uiAlertsService.addNew("validation", null, "Cannot compare records unless the following fields match: " + keys.join(', ') + ".");
                        canCompare = false;
                        return;
                    }
                });
            }

            if (canCompare) {
                Object.keys(entityKeys).forEach(function (val) {
                    if (!['$$hashKey', 'roW_NUMBER', '$$UIGRIDINDEX'].includes(val)) {
                        columns.push(val);
                    }
                });

                $uibModal.open({
                    templateUrl: "/em/Areas/Reports/Angular/AuditLogs/reports.audit.modal.auditRecordDetails.html",
                    controller: "auditRecordDetailsController",
                    controllerAs: "ctrl",
                    keyboard: false,
                    size: isCompare ? 'auditHistoryCompare' : 'lg',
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

        // loads the data - only gets called once columndefs gets loaded (via html template)
        vm.dataPager = function (pageSize, pageNum, asOfDate, filters, sort) {
            if (!filters) {
                filters = vm.filters;
            }

            if (filters) {
                if (filters.hasOwnProperty("transdate")) {
                    switch (filters.transdate.length) {
                        case 1:
                            if (filters.transdate[0] === "" ||
                                filters.transdate[0] === null ||
                                angular.isUndefined(filters.transdate[0])) {
                                delete filters.transdate;
                            }
                        break;
                        default:
                            if (filters.transdate[0] === "" ||
                                filters.transdate[0] === null ||
                                angular.isUndefined(filters.transdate[0])) {
                                filters.transdate[0] = null;
                            }
                            if (filters.transdate[1] === "" ||
                                filters.transdate[1] === null ||
                                angular.isUndefined(filters.transdate[1])) {
                                filters.transdate[1] = null;
                            }
                            if (filters.transdate[0] === null && filters.transdate[1] === null) {
                                delete filters.transdate;
                            }
                    }
                }
            }

            var promise = vm.service.loadAuditRecords(vm.service.rootNodeId || vm.service.activeTab.nodeId, vm.service.activeTab.nodeId, pageSize, pageNum, filters, sort);
            promise.then(function (results) {
                uiAlertsService.clearAlerts();
                results.data.forEach(function (row) {
                    switch (row.transtype) {
                    case "U":
                        row.transtype = "UPDATE";
                        break;
                    case "D":
                        row.transtype = "DELETE";
                        break;
                    case "I":
                        row.transtype = "INSERT";
                        break;
                    }

                    if (!row.ahloginid && row.ahuserid <= 0) {
                        row.ahloginid = "SYSTEM PROCESS";
                    }
                });
                vm.lastDataLoadTotalResults = results.totalResults;
            }).catch(function (err) {
                vm.service.isInitialized = true;
                vm.gridSpinnerStatus.active = false;

                uiAlertsService.clearAlerts();
                uiAlertsService.addNew("validation", null, "An error occurred while processing your request. (" + err.data + ")");

                console.error(err.status + " Error. " + err.data);
            });

            return promise;
        };

        var formatColumnDef = function (dataType) {
            switch (dataType.toLowerCase()) {
                case "varchar":
                case "string":
                case "varchar2":
                case "nvarchar":
                case "nvarchar2":
                case "clob":
                case "raw":
                    return 'text';
                case "date":
                case "datetime":
                    return 'date';
                case "int":
                case "integer":
                case "number":
                    return 'number';
                default:
                    return 'text';
            }
        };

        //builds out the column definitions
        vm.buildColumns = function (auditTableName, isTabChange) {
            vm.columnDefs.length = 0;

            var promise = vm.service.loadColumnDef(auditTableName)
                .then(function (results) {
                    results.data.forEach(function (item, index) {
                        vm.columnDefs.push(
                            {
                                field: item.columN_NAME.toLowerCase(),
                                displayName: item.columN_NAME,
                                visible: item.columN_NAME.toLowerCase().startsWith("ah") && item.columN_NAME.toLowerCase() !== "ahloginid" ? false : true,
                                enableCellEdit: false,
                                enableColumnMenu: false,
                                minWidth: 150,
                                width: "*",
                                type: formatColumnDef(item.datA_TYPE)
                            }
                        );
                        if (isTabChange) {
                            vm.service.isInitialized = true;
                        }
                    });
                }).catch(function (err) {
                    vm.service.isInitialized = true;
                    vm.gridSpinnerStatus.active = false;

                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNew("validation", null, "An error occurred while processing your request. (" + err.data + ")");

                    console.error(err.status + " Error. " + err.data);
                });

            return promise;
        };

        vm.removeCachedColumns = function () {
            var storagePrefix = "ui-grid-" + $location.absUrl();
            $sessionStorage[storagePrefix] = {
                availableCols: [],
                columnDefs: [],
                selectedCols: []
            };
        };

        // builds the tabs
        vm.loadTabs = function (filters) {
            var promise = vm.service.loadTabCounts(vm.service.nodeSelected.nodeDataItem.data.nodeId, filters)
                .then(function (results) {
                    vm.tabs = results.data;
                }).catch(function (err) {
                    vm.service.isInitialized = true;
                    vm.gridSpinnerStatus.active = false;

                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNew("validation", null, "An error occurred while processing your request. (" + err.data + ")");

                    console.error(err.status + " Error. " + err.data);
                });

            return promise;
        };

        vm.buildFilters = function () {
            vm.filters = {};

            Object.entries(vm.service.filterValues).forEach(function (keyVal) {
                if (keyVal[0] && keyVal[1]) {
                    var temp;
                    if (keyVal[0] === "transdate") {
                        var tempArr = [];
                        if (keyVal[1].hasOwnProperty("0")) {
                            tempArr.push(keyVal[1][0] && keyVal[1][0]);
                        } else {
                            tempArr.push(null);
                        }
                        if (keyVal[1].hasOwnProperty("1")) {
                            tempArr.push(keyVal[1][1] && keyVal[1][1]);
                        } else {
                            tempArr.push(null);
                        }
                        vm.filters[keyVal[0]] = tempArr;
                    } else {
                        if (keyVal[0].indexOf('date') >= 0 && keyVal[1]) {
                            temp = keyVal[1];
                        } else {
                            temp = keyVal[1];
                        }
                        vm.filters[keyVal[0]] = [temp];
                    }
                }
            });
        };

        vm.init = function () {
            vm.service.isInitialized = false;
            uiAlertsService.clearAlerts();
            vm.removeCachedColumns();

            var promises = [];
            vm.buildFilters();

            //load the tabs
            var buildTabsPromise = vm.loadTabs(vm.filters);
            promises.push(buildTabsPromise);

            //load the columns
            var buildColumnsPromise = vm.buildColumns(vm.service.activeTab.auditTableName);
            promises.push(buildColumnsPromise);

            $q.all(promises)
                .then(function () {
                    // check if we have data on the default node - if not, change tab to first tab in the list that WAS returned now that we have it
                    if (!(vm.lastDataLoadTotalResults > 0) && vm.tabs.length > 0) {
                        vm.changeTab(vm.tabs[0]);
                    } else {
                        vm.service.isInitialized = true;
                    }
                });

        };

        vm.detailsCompare = function () {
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

        vm.changeTab = function (tab) {
            vm.service.isInitialized = false;
            vm.service.activeTab = tab;
            vm.buildColumns(tab.auditTableName, true);
        };

        vm.actionList = [
            {
                displayName: 'Compare',
                action: vm.detailsCompare,
                safeForReadOnly: true
            }
        ];

        if (!vm.service.nodeSelected) {
            $state.go('Filters');
        } else {
            vm.init();
        }
    }
})();