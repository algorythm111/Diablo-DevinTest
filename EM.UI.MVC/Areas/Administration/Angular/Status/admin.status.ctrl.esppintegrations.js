(function () {
    'use strict';

    angular.module("admin.status").controller("esppIntegrationsController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "statusGateway", "$uibModal", "$q", "$location", "profileState", "uiAlertsService", "$window", "$state"];
    function headerControlFunction($scope, statusGateway, $uibModal, $q, $location, profileState, uiAlertsService, $window, $state) {
        var me = this;
        me.gateway = statusGateway;
        me.profileState = profileState;
        me.connectorCompanyId = 0;
        me.esppProfile = {};
        me.esppProfileLoading = true;
        me.esppCompanyFileFilters = [];

        me.spinner = {
            active: true
        };

        var alert = {};
        uiAlertsService.clearAlerts();

        // initialize our profile
        var profilePromise = me.profileState.reload();
        profilePromise.then(function () {

            var promises = [];

            // initialize company file filter info
            var esppCompanyFileFiltersPromise = me.gateway.getEsppCompanyFileFilters();
            promises.push(esppCompanyFileFiltersPromise);

            // initialize broker profile
            var loadBrokerProfilePromise = me.gateway.getBrokerProfile();
            promises.push(loadBrokerProfilePromise);

            loadBrokerProfilePromise.then(function (result) {
                me.esppProfile = result;
                me.connectorInterfaceType = result.connectorInterfaceType;
                me.connectorCompanyId = result.connectorCompanyId;

                if (result.connectorCompanyName.substr(0, 3) === "UBS") {
                    currentContext.set("ADMINISTRATION.STATUS.BROKERINTERFACE.UBS");
                }
                if (result.connectorCompanyName.substr(0, 4) === "BAML") {
                    currentContext.set("ADMINISTRATION.STATUS.BROKERINTERFACE.BAML");
                }
                if (result.connectorCompanyName === "Schwab") {
                    currentContext.set("ADMINISTRATION.STATUS.BROKERINTERFACE.SCHWAB");
                }
                if (result.connectorCompanyName === "Fidelity Investments Corporate Account") {
                    currentContext.set("ADMINISTRATION.STATUS.BROKERINTERFACE.FIDELITY");
                }
                if (result.connectorCompanyName === "TD Ameritrade") {
                    currentContext.set("ADMINISTRATION.STATUS.BROKERINTERFACE.TDA");
                }
                if (result.connectorCompanyName === "Morgan Stanley") {
                    currentContext.set("ADMINISTRATION.STATUS.BROKERINTERFACE.MS");
                }

                if (me.esppProfile.importScheduleStart) {
                    me.esppProfile.importScheduleStart = new Date(me.esppProfile.importScheduleStart);
                }
                if (me.esppProfile.importScheduleEnd) {
                    me.esppProfile.importScheduleEnd = new Date(me.esppProfile.importScheduleEnd);
                }
                if (me.esppProfile.exportScheduleStart) {
                    me.esppProfile.exportScheduleStart = new Date(me.esppProfile.exportScheduleStart);
                }
                if (me.esppProfile.exportScheduleEnd) {
                    me.esppProfile.exportScheduleEnd = new Date(me.esppProfile.exportScheduleEnd);
                }

                me.esppProfile.connectorDataFilters.forEach(function (item) {
                    if (item.startDate) {
                        item.startDate = new Date(item.startDate);
                    }
                    if (item.endDate) {
                        item.endDate = new Date(item.endDate);
                    }
                });

                if (me.connectorInterfaceType == "UDBI") {
                    // BAML & Schwab fields
                    me.connectorCompanyName = me.esppProfile.connectorCompanyName;
                    me.udbiDescription = me.esppProfile.udbiDescription;
                    me.releaseStartDate = me.esppProfile.releaseStartDate;
                    me.releaseEndDate = me.esppProfile.releaseEndDate;
                    me.fileDestination = me.esppProfile.fileDestination;
                    me.approvalDateTime = me.esppProfile.approvalDateTime;
                    me.approvedBy = me.esppProfile.approvedBy;
                    me.approvedFlag = me.esppProfile.approvedFlag == "Y";
                    me.lastRunDate = me.esppProfile.lastRunDate;
                }

                me.hideESPP = me.esppProfile.enableESPP == false;
                me.hasAutomaticApproval = me.esppProfile.automaticApproval === true;
                me.oneTimeApproval = me.esppProfile.oneTimeApproval;
            });

            esppCompanyFileFiltersPromise
                .then(function (result) {
                    me.esppCompanyFileFilters = result.data;
                });

            $q.all(promises)
                .then(function () {
                    me.esppProfile.esppCompanyFileFilters = me.esppCompanyFileFilters;
                    me.esppProfileLoading = false;
                });
        });

        // data to be passed into the list page directive
        me.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        me.pageName = "ESPP Integration";

        me.dataPager = function (pageSize, pageNum, theDate) {
            var deferredValue = $q.defer();
            var promises = {};
            promises.transfers = me.gateway.getEsppTransfers(me.connectorCompanyId, pageSize, pageNum);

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
            { field: 'fileType', width: 300, displayName: 'FILE TYPE', visible: true, filter: { type: 'select' } },
            { field: 'transferType', width: 150, displayName: 'TRANSFER TYPE', visible: true, filter: { type: 'select' } },
            { field: 'status', width: 150, displayName: 'STATUS', visible: true, filter: { type: 'select' } },
            { field: 'retries', width: 100, displayName: 'RETRIES', visible: true, type: 'number' },
            { field: 'lastAttemptedTime', width: 200, displayName: 'LAST ATTEMPTED TIME', visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'message', displayName: 'MESSAGE', visible: true, minWidth: 500, cellTemplate: '<div class="ui-grid-cell-contents" title="{{row.entity.message}}"><a href="" ng-if="row.entity.hasErrors">{{row.entity.message}} &nbsp;&nbsp; <b style="color:red;">See Validation Log</b></a><span ng-if="!row.entity.hasErrors">{{row.entity.message}}</span></div>' }

        ];

        // template locator
        var protocol = $location.protocol();
        var host = $location.host();
        var detailTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.brokererrordetail.html";
        var exportTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.brokerexport.html";
        var importTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.brokerimport.html";
        var allocTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.deliveresppfiles.html";
        var enableDisableTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.enabledisablefiletransfer.html";

        // the grid will use this function to fire on-click
        me.onclickfunc = function (row) {
            if (!row.hasErrors) {
                return;
            }
            var modalInstance = $uibModal.open({
                templateUrl: detailTemplate,
                controller: 'statusBrokerErrModalController',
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

        me.exportNow = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: exportTemplate,
                controller: 'statusEsppExportModalController',
                controllerAs: 'ctrl',
                size: 'sm',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    profile: function () {
                        return me.esppProfile;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                alert.type = "info";
                alert.message = "Submitting Export...";
                uiAlertsService.addNewAlert(alert);

                var connectorId = result.connectorId;
                var exportType = result.exportType;
                var asOfDate = result.asOfDate;
                var startDate = result.exportStart;
                var endDate = result.exportEnd;
                var includePrevious = result.includePrevious;
                var exportAllFiles = result.exportAllFiles;
                var selectedExportFileIds = result.selectedExportFileIds;
                var exportPromise = exportAllFiles || !selectedExportFileIds
                    ? me.gateway.esppIntegrationExport(connectorId, me.profileState.brokerId, exportType, asOfDate, includePrevious, startDate, endDate)
                    : me.gateway.esppIntegrationExportByFileId(selectedExportFileIds, connectorId, me.profileState.brokerId, exportType, asOfDate, includePrevious, startDate, endDate);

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

        me.exportAllocation = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: allocTemplate,
                controller: 'statusEsppExportModalController',
                controllerAs: 'ctrl',
                size: 'sm',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    profile: function () {
                        return me.esppProfile;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                alert.type = "info";
                alert.message = "Submitting Export...";
                uiAlertsService.addNewAlert(alert);

                var connectorId = result.connectorId;
                var exportType = result.exportType;
                var asOfDate = result.asOfDate;
                var startDate = result.exportStart;
                var endDate = result.exportEnd;
                var includePrevious = result.includePrevious;

                var allocPromise = me.gateway.esppExportForce(result);

                allocPromise.then(function () {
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
                controller: 'statusEsppImportModalController',
                controllerAs: 'ctrl',
                size: 'sm',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    userProfile: function () {
                        return me.profileState;
                    },
                    esppProfile: function () {
                        return me.esppProfile;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                alert.type = "info";
                alert.message = "Submitting Import File...";
                uiAlertsService.addNewAlert(alert);

                var importPromise = me.gateway.esppIntegrationImport(result.connectorId, result.fileType.id, result.file);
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
            $state.go('ESPPExportFilter');
        }

        me.enableDisableFileTransfer = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: enableDisableTemplate,
                controller: 'statusEnableDisableFileModalController',
                controllerAs: 'ctrl',
                size: 'sm',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    profile: function () {
                        return me.esppProfile;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                alert.type = "info";
                alert.message = "Updating company file status...";
                uiAlertsService.addNewAlert(alert);

                var connectorId = result.connectorId;
                var enabledFileIds = result.selectedFileIds;
                var enableDisableFilePromise = me.gateway.enableDisableFiles(connectorId, enabledFileIds);

                enableDisableFilePromise.then(function () {
                    $window.location.reload();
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
                displayName: 'Import Now',
                action: me.importNow,
                hide: me.esppProfileLoading,
                safeForReadOnly: false
            },
            {
                displayName: 'Export Now',
                action: me.exportNow,
                hide: me.esppProfileLoading,
                safeForReadOnly: false
            },
            {
                displayName: 'Export Allocation',
                action: me.exportAllocation,
                hide: !me.enableBamlExports,
                safeForReadOnly: false
            },
            {
                displayName: 'Configure Interface',
                action: me.configureInterface,
                safeForReadOnly: false
            },
            {
                displayName: 'Enable/Disable File Transfer',
                action: me.enableDisableFileTransfer,
                hide: me.esppProfileLoading,
                safeForReadOnly: false
            }
        ];

        $scope.$watch(function () {
            return me.esppProfileLoading;
        }, function () {
            me.actionList[0].hide = me.esppProfileLoading;
            me.actionList[1].hide = me.esppProfileLoading;
            me.actionList[2].hide = me.esppProfileLoading && !me.enableBamlExports;
            me.actionList[4].hide = me.esppProfileLoading;
            me.actionList[0].disabled = (me.esppProfile.importCount <= 0) || (me.esppProfile.queueCount > 0);
            me.actionList[1].disabled = (me.esppProfile.exportCount <= 0) || (me.esppProfile.queueCount > 0);
            me.actionList[2].disabled = (me.esppProfile.exportCount <= 0) || (me.esppProfile.queueCount > 0);
            me.actionList[4].disabled = (me.esppProfile.exportCount <= 0) && (me.esppProfile.importCount <= 0);
        });
    }

})();