(function () {
    'use strict';

    angular.module("admin.esppProviders").controller("transferListController", ctrlFn);

    ctrlFn.$inject = ["esppProviderService", "$scope", "$state", "$http", "$interval", "$location", "uiAlertsService", "uiGridConstants", "uiGridGroupingConstants"];

    function ctrlFn(esppProviderService, $scope, $state, $http, $interval, $location, uiAlertsService, uiGridConstants, uiGridGroupingConstants) {
        var me = this;
        me.providerService = esppProviderService;
        me.companyList = [];
        me.spinnerActive = false;
        me.expandInitialRow = true;
        me.dateSelectors = ['Today', 'Yesterday', 'Date Range'];
        me.allCompanies = { COMPANYID: 0, COMPANYNAME: 'All Companies' };
        me.selectedCompany = me.allCompanies;
        me.dateSelector = 'Yesterday';
        me.startDate = moment(new Date()).subtract(1, 'days').toDate();
        me.endDate = me.startDate;
        $scope.gridHeight = '420px';
        $scope.rowHeight = 30;
        // This priority combines event log statuses with transfer queue statuses (and will depend on whether they retrieved event log status for any files).
        $scope.aggregatePriority = {
            'Error': 0,
            'Failed': 1,
            'Warning': 2,
            'Information': 3,
            'Started': 4,
            'WaitingDependency': 5,
            'WaitingCache': 6,
            'WaitingDelayed': 7,
            'Pending': 8,
            'Transforming': 9,
            'PreImporting': 10,
            'Importing': 11,
            'Retry': 12,
            'Complete': 13,
            'Completed': 14,
            '': 15 };

        me.companyListPromise = me.providerService.getEsppCompanyList();
        me.companyListPromise.then(function (result) {

            me.companyList = JSON.parse(result.data);
            me.companyList.unshift(me.allCompanies);
            me.selectedCompany = me.allCompanies;

        }, function (err) {
            uiAlertsService.clearAlerts();
            var alert = {
                type: 'danger',
                message: err.data && err.data.exceptionMessage
                    ? 'Unexpected exception from server: ' + err.data.exceptionMessage
                    : err.statusText
                    ? err.statusText
                    : 'Unexpected exception received from server'
            }
            uiAlertsService.addNewAlert(alert);
        });

        $scope.gridOptions = {
            multiSelect: false,
            enableColumnMenus: false,
            enableRowHeaderSelection: true,
            enableFullRowSelection: true,
            enableFiltering: false,
            treeRowHeaderAlwaysVisible: true,
            enableVerticalScrollbar: uiGridConstants.scrollbars.WHEN_NEEDED,
            enableHorizontalScrollbar: uiGridConstants.scrollbars.WHEN_NEEDED,
            columnDefs: [{
                name: 'provider',
                width: '220', // 19 + 6 = 25 * 8 = 200
                enableSorting: false,
                grouping: {
                    groupPriority: 0
                },
                sort: {
                    priority: 0,
                    direction: 'asc'
                },
                customTreeAggregationFinalizerFn: function (aggregation, row) {
                    aggregation.rendered = $scope.finalAggregateParentCount(aggregation, row);
                },
                cellTemplate: '<div><div ng-if="!col.grouping || col.grouping.groupPriority === undefined || col.grouping.groupPriority === null || ( row.groupHeader && col.grouping.groupPriority === row.treeLevel )" class="ui-grid-cell-contents" title="TOOLTIP">{{COL_FIELD CUSTOM_FILTERS}}</div></div>'
            }, {
                name: 'company',
                width: '300', // 32 + 6 = 38 * 8 = 304
                enableSorting: false,
                grouping: {
                    groupPriority: 1
                },
                sort: {
                    priority: 1,
                    direction: 'asc'
                },
                customTreeAggregationFinalizerFn: function (aggregation, row) {
                    aggregation.rendered = $scope.finalAggregateParentCount(aggregation, row);
                },
                cellTemplate: '<div><div ng-if="!col.grouping || col.grouping.groupPriority === undefined || col.grouping.groupPriority === null || ( row.groupHeader && col.grouping.groupPriority === row.treeLevel )" class="ui-grid-cell-contents" title="TOOLTIP">{{COL_FIELD CUSTOM_FILTERS}}</div></div>'
            }, {
                name: 'file',
                width: '300', // 44 + 6 = 50 * 8 = 400
                enableSorting: false,
                grouping: {
                    groupPriority: 2
                },
                sort: {
                    priority: 2,
                    direction: 'asc'
                },
                customTreeAggregationFinalizerFn: function (aggregation, row) {
                    aggregation.rendered = $scope.finalAggregateParentCount(aggregation, row);
                },
                cellTemplate: '<div><div ng-if="!col.grouping || col.grouping.groupPriority === undefined || col.grouping.groupPriority === null || ( row.groupHeader && col.grouping.groupPriority === row.treeLevel )" class="ui-grid-cell-contents" title="TOOLTIP">{{COL_FIELD CUSTOM_FILTERS}}</div></div>',
                cellTooltip: function (row, col) {
                    if (row.treeNode.children && row.treeNode.children.length) {
                        return row.treeNode.children[0].row.entity.fileTemplate;
                    }
                    return null;
                }
            }, {
                name: 'source',
                width: '80',
                enableSorting: false
            }, {
                name: 'type',
                width: '80',
                enableSorting: false
            }, {
                name: 'destination',
                width: '80',
                enableSorting: false
            }, {
                name: 'asofdate',
                width: '90',
                enableSorting: false,
                cellFilter: 'date',
                type: 'date'
            }, {
                name: 'event',
                width: '80',
                enableSorting: false
            }, {
                name: 'status',
                width: '90',
                enableSorting: false,
                customTreeAggregationFn: function (aggregation, fieldValue, numValue, row) {
                    aggregation.value = fieldValue;

                    // Take the last one as the aggregate value.
                    // We have to keep track of each column (provider, company, file).
                    if (aggregation && fieldValue) {
                        $scope.aggregateParentStatus(aggregation, row);
                    }
                },
                customTreeAggregationFinalizerFn: function (aggregation, row) {
                    aggregation.rendered = $scope.finalAggregateParentStatus(aggregation, row);
                }
            }, {
                name: 'retries',
                width: '80',
                enableSorting: false
            }, {
                name: 'time',
                width: '180', // 22 * 8 = 176
                enableSorting: false,
                cellFilter: 'date',
                type: 'date'
            }, {
                name: 'message',
                width: '400', // 90 * 8 = 720
                enableSorting: false
            }],
            onRegisterApi: function (gridApi) {
                $scope.gridApi = gridApi;
                $scope.gridApi.core.on.rowsRendered($scope, $scope.rowsChanged);
                $scope.gridApi.core.on.rowsVisibleChanged($scope, $scope.rowsVisible);
                $scope.gridApi.treeBase.on.rowExpanded($scope, $scope.rowExpanded);
            }
        };

        $scope.aggregateParentStatus = function (aggregation, row) {
            $scope.aggregateFile = row.entity.file;
            $scope.aggregateCompany = row.entity.company;
            $scope.aggregateProvider = row.entity.provider;

            $scope.aggregateFileStatuses[row.entity.file] = aggregation.value;
        };

        $scope.finalAggregateParentStatus = function (aggregation, row) {
            var result = aggregation.value;
            if (row.treeLevel === 0) {
                result = $scope.calcAggregateStatusValue($scope.aggregateProviderStatuses);
                $scope.aggregateProviderStatuses = {};
            }
            else if (row.treeLevel === 1) {
                var company = $scope.aggregateCompany;
                result = $scope.calcAggregateStatusValue($scope.aggregateCompanyStatuses);
                $scope.aggregateProviderStatuses[company] = result;
                $scope.aggregateCompanyStatuses = {};
            }
            else if (row.treeLevel === 2) {
                var file = $scope.aggregateFile;
                result = $scope.calcAggregateStatusValue($scope.aggregateFileStatuses);
                $scope.aggregateCompanyStatuses[file] = result;
                $scope.aggregateFileStatuses = {};
            }
            return result;
        };

        $scope.finalAggregateParentCount = function (aggregation, row) {
            var result = aggregation.label ? aggregation.label + aggregation.value : aggregation.value;
            
            if (row.treeLevel === 0) {
                result = $scope.aggregateProvider +
                    (row.treeNode.children ? ' (' + row.treeNode.children.length + ')' : '');
            }
            else if (row.treeLevel === 1) {
                result = $scope.aggregateCompany +
                    (row.treeNode.children ? ' (' + row.treeNode.children.length + ')' : '');
            }
            else if (row.treeLevel === 2) {
                result = $scope.aggregateFile +
                    (row.treeNode.children ? ' (' + row.treeNode.children.length + ')' : '');
            }
            return result;
        }

        $scope.calcAggregateStatusValue = function (aggregateStatuses) {
            var result = '';
            var priority = $scope.aggregatePriority[''];
            for (var key in aggregateStatuses) {
                var status = aggregateStatuses[key];
                var priority2 = $scope.aggregatePriority[status];
                if (priority2 < priority) {
                    result = status;
                    priority = priority2;
                }
            }
            return result;
        }

        $scope.rowsChanged = function() {
            $scope.gridHeight = $scope.gridApi.core.getVisibleRows().length > 10
                ? ($scope.gridApi.core.getVisibleRows().length + 4) * 30 + 'px'
                : '420px';
        };

        $scope.rowsVisible = function () {
            if (me.expandInitialRow && $scope.gridApi.grid.renderContainers.body.visibleRowCache.length > 0) {
                me.expandInitialRow = false;
                $scope.gridApi.treeBase.expandRow($scope.gridApi.grid.renderContainers.body.visibleRowCache[0], false);
            }
        };

        $scope.rowExpanded = function (row) {
            // if we are at the file level (0=provider,1=company,2=file), then check and fill the event log status if we have not already
            if (row && row.treeLevel === 2) {
                if (row.treeNode.children.length > 0) {
                    var last = row.treeNode.children[row.treeNode.children.length - 1];
                    if (!last.row.entity.event) {
                        var companyId = row.treeNode.children[0].row.entity.companyId;
                        var fileId = row.treeNode.children[0].row.entity.fileId;
                        $scope.collectEventStatus(companyId, fileId);
                    }
                }
            }
        };

        me.selector = function (value) {
            if (value === 'Today') {
                me.startDate = new Date();
                me.endDate = me.startDate;
            }
            else if (value === 'Yesterday') {
                me.startDate = moment(new Date()).subtract(1, 'days').toDate();
                me.endDate = me.startDate;
            }
        }

        me.refresh = function () {
            me.spinnerActive = true;
            me.expandInitialRow = true;
            $scope.aggregateFileStatuses = {};
            $scope.aggregateCompanyStatuses = {};
            $scope.aggregateProviderStatuses = {};
            var start = moment(me.startDate).hours(0).minutes(0).seconds(0).toDate();
            var end = moment(me.endDate).hours(23).minutes(59).seconds(59).toDate();
            var transferFilesPromise = me.providerService.getEsppTransferFiles(me.selectedCompany.COMPANYID, start, end);
            transferFilesPromise
                .then(function (result) {

                    $scope.gridOptions.data = [];
                    var provider;

                    for (var i = 0; i < result.data.length; i++) {
                        var data = {};
                        data.provider = result.data[i].providerName;
                        data.company = result.data[i].companyName;
                        data.companyId = result.data[i].companyId;
                        data.file = result.data[i].fileName;
                        data.fileTemplate = result.data[i].fileNameTemplate;
                        data.fileId = result.data[i].fileId;
                        data.source = result.data[i].manuallyQueued ? 'Manual' : 'Automatic';
                        data.type = result.data[i].transferType;
                        data.status = result.data[i].transferStatus;
                        data.retries = result.data[i].retryCount + '/' + result.data[i].maxRetryCount;
                        data.destination = result.data[i].destination;
                        data.asofdate = moment(result.data[i].asOfDate).format("M/D/YYYY");
                        data.time = moment(result.data[i].transferTime).format("M/D/YYYY h:mm:ss a");

                        $scope.gridOptions.data.push(data);

                        // If mulitple providers, do not expand the inital row.
                        // If there is only one provider, then start the view with the provider row expanded to show all the companies.
                        if (provider && provider !== data.provider) {
                            me.expandInitialRow = false;
                        }
                        provider = data.provider;
                    }
                    me.spinnerActive = false;
                },
                function (err) {
                    error = true;
                    var alert = {
                        type: 'danger',
                        message: err.data && err.data.exceptionMessage
                            ? 'Unexpected exception from server: ' + err.data.exceptionMessage
                            : err.statusText
                                ? err.statusText
                                : 'Unexpected exception received from server'
                    }
                    uiAlertsService.addNewAlert(alert);
                    vm.spinnerActive = false;
                });
        }

        $scope.collectEventStatus = function (companyId, fileId) {
            me.spinnerActive = true;
            var start = moment(me.startDate).hours(0).minutes(0).seconds(0).toDate();
            var end = moment(me.endDate).hours(23).minutes(59).seconds(59).toDate();
            var transferEventsPromise = me.providerService.getEsppTransferStatus(companyId, fileId, start, end);
            transferEventsPromise
                .then(function (result) {

                    for (var i = 0; i < result.data.length; i++) {
                        var data = {};
                        data.provider = result.data[i].providerName;
                        data.company = result.data[i].companyName;
                        data.companyId = result.data[i].companyId;
                        data.file = result.data[i].fileName;
                        data.fileTemplate = result.data[i].fileNameTemplate;
                        data.fileId = result.data[i].fileId;
                        data.event = result.data[i].eventName;
                        data.status = result.data[i].eventStatus;
                        data.retries = result.data[i].retryCount + '/' + result.data[i].maxRetryCount;
                        data.time = moment(result.data[i].eventTime).format("M/D/YYYY h:mm:ss a");
                        data.message = result.data[i].eventMessage;

                        $scope.gridOptions.data.push(data);
                    }
                    me.spinnerActive = false;
                },
                function (err) {
                    error = true;
                    var alert = {
                        type: 'danger',
                        message: err.data && err.data.exceptionMessage
                            ? 'Unexpected exception from server: ' + err.data.exceptionMessage
                            : err.statusText
                                ? err.statusText
                                : 'Unexpected exception received from server'
                    }
                    uiAlertsService.addNewAlert(alert);
                    vm.spinnerActive = false;
                });
        }

        me.refresh();
    }

})();