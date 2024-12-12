(function () {
    'use strict';

    angular.module("admin.status").controller("statusIntegrationsController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "statusGateway", "$uibModal", "$q", "$location", "profileState", "uiAlertsService", "$window"];
    function headerControlFunction($scope, statusGateway, $uibModal, $q, $location, profileState, uiAlertsService, $window) {
        var me = this;
        me.gateway = statusGateway;
        me.profileState = profileState;
        me.issuerProfile = {};
        me.issuerProfileLoading = true;

        me.spinner = {
            active: true
        };

        let alert;
        uiAlertsService.clearAlerts();

        // initialize our profile
        var profilePromise = me.profileState.reload();
        profilePromise.then(function () {
            var loadIssuerProfilePromise = me.gateway.getIssuerProfile();
            loadIssuerProfilePromise.then(function (result) {
                me.issuerProfile = result;
                if (me.issuerProfile.importScheduleStart) {
                    me.issuerProfile.importScheduleStart = new Date(me.issuerProfile.importScheduleStart);
                }
                if (me.issuerProfile.importScheduleEnd) {
                    me.issuerProfile.importScheduleEnd = new Date(me.issuerProfile.importScheduleEnd);
                }
                if (me.issuerProfile.exportScheduleStart) {
                    me.issuerProfile.exportScheduleStart = new Date(me.issuerProfile.exportScheduleStart);
                }
                if (me.issuerProfile.exportScheduleEnd) {
                    me.issuerProfile.exportScheduleEnd = new Date(me.issuerProfile.exportScheduleEnd);
                }
                me.issuerProfileLoading = false;
            });
        });

        // data to be passed into the list page directive
        me.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        me.pageName = "Issuer Integration Transfer Status";
        // grid scope methods
        me.gridScopeObjects = {
            showErrorRows: (item) => this.showErrorRows(item.entity)
        }

        
        me.dataPager = function (pageSize, pageNum, theDate) {
            var deferredValue = $q.defer();
            var promises = {
                transfers: me.gateway.getIssuerTransfers(me.connectorCompanyId, pageSize, pageNum)
            };

            $q.all(promises).then(function (results) {
                var combined = { data: [], totalResults: results.transfers.totalResults };

                results.transfers.data.forEach(function (item) {
                    if (item.scheduleTime) {
                        item.scheduleTime = new Date(item.scheduleTime);
                    }
                    if (item.lastAttemptedTime) {
                        item.lastAttemptedTime = new Date(item.lastAttemptedTime);
                    }

                    var today = new Date();
                    today.setHours(0, 0, 0, 0);
                    var compareDate = new Date(item.scheduleTime);
                    compareDate.setHours(0, 0, 0, 0);
                    var day1 = today.getDate();
                    var mon1 = today.getMonth();
                    var year1 = today.getFullYear();
                    var day2 = compareDate.getDate();
                    var mon2 = compareDate.getMonth();
                    var year2 = compareDate.getFullYear();

                    if (item.status === 'Pending') {
                        if (day1 === day2 && mon1 === mon2 && year1 === year2) {
                            me.hidePending = false;
                            me.todayPendingCount = me.todayPendingCount + 1;
                        }
                    }
                    if (item.status === 'Active' || item.status === 'Retrying') {
                        if (day1 === day2 && mon1 === mon2 && year1 === year2) {
                            me.todayActiveCount = me.todayActiveCount + 1;
                        }
                    }
                    if (item.isApproved) {
                        if (day1 === day2 && mon1 === mon2 && year1 === year2) {
                            me.todayApprovalCount = me.todayApprovalCount + 1;
                        }
                    }

                    combined.data.push(item);
                });
                deferredValue.resolve(combined);
            });
            return deferredValue.promise;
        }

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'scheduleTime', width: 200, displayName: 'SCHEDULED TIME', visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'fileTypeDiplayName', width: 300, displayName: 'FILE TYPE', visible: true, filter: { type: 'select' }, cellTemplate: '<div class="ui-grid-cell-contents"><a href="" ng-click="grid.appScope.showErrorRows(row)">{{row.entity.fileTypeDiplayName}}</a></div>' },
            { field: 'transferType', width: 150, displayName: 'TRANSFER TYPE', visible: true, filter: { type: 'select' } },
            { field: 'status', width: 150, displayName: 'STATUS', visible: true, filter: { type: 'select' } },
            { field: 'retries', width: 100, displayName: 'RETRIES', visible: true, type: 'number' },
            { field: 'lastAttemptedTime', width: 200, displayName: 'LAST ATTEMPTED TIME', visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'message', displayName: 'MESSAGE', visible: true, minWidth: 500, cellTemplate: '<div class="ui-grid-cell-contents" title="{{row.entity.message}}"><a href="" ng-if="row.entity.hasErrors">{{row.entity.message}} &nbsp;&nbsp; <b class="color-red">See Validation Log</b></a><span ng-if="!row.entity.hasErrors">{{row.entity.message}}</span></div>' }

        ];

        // template locator
        var protocol = $location.protocol();
        var host = $location.host();
        var detailTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.issuererrordetail.html";
        var errorRowTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.issuerrowerrordetail.html";
        var exportTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.issuerexport.html";
        var importTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.issuerimport.html";
        var issuerConfigureTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.issuerconfigureinterface.html";

        // the grid will use this function to fire on-click
        me.onclickfunc = function (row) {
            if (!row.hasErrors) {
                return;
            }
            var modalInstance = $uibModal.open({
                templateUrl: detailTemplate,
                controller: 'statusIssuerErrModalController',
                controllerAs: 'ctrl',
                size: 'bulk-edit',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    issuerlog: row
                }
            });
            modalInstance.result.then(function (result) {
                return;
            });
        }

        me.showErrorRows = function (row) {

            if (!row.hasErrors) {
                return;
            }
            var modalInstance = $uibModal.open({
                templateUrl: errorRowTemplate,
                controller: 'statusIssuerRowErrModalController',
                controllerAs: 'ctrl',
                size: 'bulk-edit',
                backdrop: 'static',
                keyboard: false,
                scope: $scope,
                // feed these into the controller
                resolve: {
                    issuerlog: row
                }
            });
            modalInstance.result.then(function (result) {
                return;
            });
        }

        me.exportNow = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: exportTemplate,
                controller: 'statusIssuerExportModalController',
                controllerAs: 'ctrl',
                size: 'sm',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    profile: function () {
                        return me.issuerProfile;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                uiAlertsService.addNewAlert({type: "info", message: "Submitting Export..."});

                var connectorId = result.connectorId;
                var exportType = result.exportType;
                var asOfDate = result.asOfDate;
                var startDate = result.exportStart;
                var endDate = result.exportEnd;

                var exportPromise = me.gateway.issuerExport(connectorId, exportType, asOfDate, startDate, endDate);
                exportPromise.then(function () {
                    $window.location.reload();
                })
                    .catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                return;
            });
        }

        me.importNow = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: importTemplate,
                controller: 'statusIssuerImportModalController',
                controllerAs: 'ctrl',
                size: 'sm',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    userProfile: function () {
                        return me.profileState;
                    },
                    issuerProfile: function () {
                        return me.issuerProfile;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                uiAlertsService.addNewAlert({type: "info", message: "Submitting Import File..."});

                var importPromise = me.gateway.issuerImport(result.connectorId, result.fileType.id, result.file);
                importPromise.then(function () {
                    $window.location.reload();
                })
                    .catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                return;
            });
        }

        me.configureInterface = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: issuerConfigureTemplate,
                controller: 'statusIssuerIntConfigModalController',
                controllerAs: 'ctrl',
                size: 'lg',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    issuerProfile: function () {
                        return me.issuerProfile;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                uiAlertsService.addNewAlert({type: "info", message: "Updating Configuration..."});
                var updatePromise = me.gateway.updateIssuerProfile(result.profile);
                updatePromise.then(function () {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert({type: "success", message: "Update Successful"});
                })
                    .catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                return;
            });
        }

        me.actionList = [
            {
                displayName: 'Export Now',
                action: me.exportNow,
                hide: me.issuerProfileLoading
            },
            {
                displayName: 'Import Now',
                action: me.importNow,
                hide: me.issuerProfileLoading
            },
            {
                displayName: 'Configure Interface',
                action: me.configureInterface,
                safeForReadOnly: false
            },
            {
                displayName: 'Show/Edit Rows with Errors',
                action: me.showErrorRows,
                safeForReadOnly: false
            }
        ];

        $scope.$watch(function () {
            return me.issuerProfileLoading;
        }, function () {
            me.actionList[0].hide = me.issuerProfileLoading;
            me.actionList[1].hide = me.issuerProfileLoading;
            me.actionList[0].disabled = (me.issuerProfile.exportCount <= 0) || (me.issuerProfile.queueCount > 0);
            me.actionList[1].disabled = (me.issuerProfile.importCount <= 0) || (me.issuerProfile.queueCount > 0);
        });
    }

})();