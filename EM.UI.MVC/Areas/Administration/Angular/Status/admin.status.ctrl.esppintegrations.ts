(function () {
    'use strict';

    angular.module("admin.status").controller("esppIntegrationsController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "statusGateway", "$uibModal", "$q", "$location", "profileState", "uiAlertsService", "$window", "$state"];
    function headerControlFunction($scope, statusGateway, $uibModal, $q, $location, profileState, uiAlertsService, $window, $state) {
        var vm = this;
        vm.gateway = statusGateway;
        vm.profileState = profileState;
        vm.connectorCompanyId = 0;
        vm.esppProfile = {};
        vm.esppProfileLoading = true;
        vm.esppCompanyFileFilters = [];

        vm.spinner = {
            active: true
        };

        var alert = {
            type: "info",
            message: "Submitting Export..."
        };
        uiAlertsService.clearAlerts();

        // initialize our profile
        var loadBrokerProfilePromise = vm.gateway.getBrokerProfile();
        var profilePromise = vm.profileState.reload();
        profilePromise.then(function () {

            var promises = [];

            // initialize company file filter info
            var esppCompanyFileFiltersPromise = vm.gateway.getEsppCompanyFileFilters();
            promises.push(esppCompanyFileFiltersPromise);

            // initialize broker profile
            promises.push(loadBrokerProfilePromise);

            loadBrokerProfilePromise.then(function (result) {
                vm.esppProfile = result;
                vm.connectorInterfaceType = result.connectorInterfaceType;
                vm.connectorCompanyId = result.connectorCompanyId;
                vm.connectorClientCompanyId = result.connectorClientCompanyId;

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

                if (vm.esppProfile.importScheduleStart) {
                    vm.esppProfile.importScheduleStart = new Date(vm.esppProfile.importScheduleStart);
                }
                if (vm.esppProfile.importScheduleEnd) {
                    vm.esppProfile.importScheduleEnd = new Date(vm.esppProfile.importScheduleEnd);
                }
                if (vm.esppProfile.exportScheduleStart) {
                    vm.esppProfile.exportScheduleStart = new Date(vm.esppProfile.exportScheduleStart);
                }
                if (vm.esppProfile.exportScheduleEnd) {
                    vm.esppProfile.exportScheduleEnd = new Date(vm.esppProfile.exportScheduleEnd);
                }

                vm.esppProfile.connectorDataFilters.forEach(function (item) {
                    if (item.startDate) {
                        item.startDate = new Date(item.startDate);
                    }
                    if (item.endDate) {
                        item.endDate = new Date(item.endDate);
                    }
                });

                if (vm.connectorInterfaceType == "UDBI") {
                    // BAML & Schwab fields
                    vm.connectorCompanyName = vm.esppProfile.connectorCompanyName;
                    vm.udbiDescription = vm.esppProfile.udbiDescription;
                    vm.releaseStartDate = vm.esppProfile.releaseStartDate;
                    vm.releaseEndDate = vm.esppProfile.releaseEndDate;
                    vm.fileDestination = vm.esppProfile.fileDestination;
                    vm.approvalDateTime = vm.esppProfile.approvalDateTime;
                    vm.approvedBy = vm.esppProfile.approvedBy;
                    vm.approvedFlag = vm.esppProfile.approvedFlag == "Y";
                    vm.lastRunDate = vm.esppProfile.lastRunDate;
                }

                vm.hideESPP = vm.esppProfile.enableESPP == false;
                vm.hasAutomaticApproval = vm.esppProfile.automaticApproval === true;
                vm.oneTimeApproval = vm.esppProfile.oneTimeApproval;
            });

            esppCompanyFileFiltersPromise
                .then(function (result) {
                    vm.esppCompanyFileFilters = result.data;
                });

            $q.all(promises)
                .then(function () {
                    vm.esppProfile.esppCompanyFileFilters = vm.esppCompanyFileFilters;
                    vm.esppProfileLoading = false;
                });
        });

        // data to be passed into the list page directive
        vm.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        vm.pageName = "ESPP Integration";

        vm.dataPager = function (pageSize, pageNum, theDate) {
            var deferredValue = $q.defer();

            loadBrokerProfilePromise.then(function () {
                var promises = {
                    transfers: vm.gateway.getEsppTransfersByConnectorCompanyId(vm.connectorCompanyId, pageSize, pageNum)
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
                                vm.hidePending = false;
                                vm.todayPendingCount = vm.todayPendingCount + 1;
                            }
                        }
                        if (item.status === 'Active' || item.status === 'Retrying') {
                            if (day1 === day2 && mon1 === mon2 && year1 === year2) {
                                vm.todayActiveCount = vm.todayActiveCount + 1;
                            }
                        }
                        if (item.isApproved) {
                            if (day1 === day2 && mon1 === mon2 && year1 === year2) {
                                vm.todayApprovalCount = vm.todayApprovalCount + 1;
                            }
                        }

                        combined.data.push(item);
                    });
                    deferredValue.resolve(combined);
                });
            });

            return deferredValue.promise;
        }

        // column definitions to be passed into the list page directive
        vm.columnDefs = [
            { field: 'scheduleTime', width: 200, displayName: 'SCHEDULED TIME', visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'fileTypeDiplayName', width: 300, displayName: 'FILE TYPE', visible: true, filter: { type: 'select' } },
            { field: 'transferType', width: 150, displayName: 'TRANSFER TYPE', visible: true, filter: { type: 'select' } },
            { field: 'status', width: 150, displayName: 'STATUS', visible: true, filter: { type: 'select' } },
            { field: 'retries', width: 100, displayName: 'RETRIES', visible: true, type: 'number' },
            { field: 'lastAttemptedTime', width: 200, displayName: 'LAST ATTEMPTED TIME', visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'message', displayName: 'MESSAGE', visible: true, minWidth: 500, cellTemplate: '<div class="ui-grid-cell-contents" title="{{row.entity.message}}"><a href="" ng-if="row.entity.hasErrors">{{row.entity.message}} &nbsp;&nbsp; <b class="color-red">See Validation Log</b></a><span ng-if="!row.entity.hasErrors">{{row.entity.message}}</span></div>' }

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
        vm.onclickfunc = function (row) {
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
                    brokerlog: row
                }
            });
            modalInstance.result.then(function (result) {
                return;
            });
        }

        vm.exportNow = function () {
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
                        return vm.esppProfile;
                    }
                }
            });
            modalInstance.result.then(function (result) {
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
                    ? vm.gateway.esppIntegrationExport(connectorId, vm.profileState.brokerId, exportType, asOfDate, includePrevious, startDate, endDate)
                    : vm.gateway.esppIntegrationExportByFileId(selectedExportFileIds, connectorId, vm.profileState.brokerId, exportType, asOfDate, includePrevious, startDate, endDate);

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

        vm.exportAllocation = function () {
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
                        return vm.esppProfile;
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

                var allocPromise = vm.gateway.esppExportForce(result);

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

        vm.importNow = function () {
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
                        return vm.profileState;
                    },
                    esppProfile: function () {
                        return vm.esppProfile;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                alert.type = "info";
                alert.message = "Submitting Import File...";
                uiAlertsService.addNewAlert(alert);

                var importPromise = vm.gateway.esppIntegrationImport(result.connectorId, result.fileType.id, result.file);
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

        vm.configureInterface = function () {
            uiAlertsService.clearAlerts();
            $state.go('ESPPExportFilter');
        }

        vm.enableDisableFileTransfer = function () {
            uiAlertsService.clearAlerts();
            const transferTypeCode = "ALL";
            var modalInstance = $uibModal.open({
                templateUrl: enableDisableTemplate,
                controller: 'statusEnableDisableFileModalController',
                controllerAs: 'ctrl',
                size: 'multiselect',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    profile: function () {
                        return vm.esppProfile;
                    },
                    transferTypeCode: () => transferTypeCode
                }
            });
            modalInstance.result.then(function (result) {
                alert.type = "info";
                alert.message = "Updating company file status...";
                uiAlertsService.addNewAlert(alert);

                var connectorId = result.connectorId;

                var enabledFiles = {
                    fileIds : result.selectedFileIds,
                    transferTypeCode : transferTypeCode
                }

                var enableDisableFilePromise = vm.gateway.enableDisableFiles(connectorId, enabledFiles);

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

        vm.actionList = [
            {
                displayName: 'Import Now',
                action: vm.importNow,
                hide: vm.esppProfileLoading
            },
            {
                displayName: 'Export Now',
                action: vm.exportNow,
                hide: vm.esppProfileLoading
            },
            {
                displayName: 'Export Allocation',
                action: vm.exportAllocation,
                hide: !vm.hideIncludePreviouslySentRecords
            },
            {
                displayName: 'Configure Interface',
                action: vm.configureInterface,
                safeForReadOnly: false
            },
            {
                displayName: 'Enable/Disable File Transfer',
                action: vm.enableDisableFileTransfer,
                hide: vm.esppProfileLoading
            }
        ];

        $scope.$watch(function () {
            return vm.esppProfileLoading;
        }, function () {
            vm.actionList[0].hide = vm.esppProfileLoading;
            vm.actionList[1].hide = vm.esppProfileLoading;
            vm.actionList[2].hide = vm.esppProfileLoading && !vm.hideIncludePreviouslySentRecords;
            vm.actionList[4].hide = vm.esppProfileLoading;
            vm.actionList[0].disabled = (vm.esppProfile.importCount <= 0) || (vm.esppProfile.queueCount > 0);
            vm.actionList[1].disabled = (vm.esppProfile.exportCount <= 0) || (vm.esppProfile.queueCount > 0);
            vm.actionList[2].disabled = (vm.esppProfile.exportCount <= 0) || (vm.esppProfile.queueCount > 0);
            vm.actionList[4].disabled = (vm.esppProfile.exportCount <= 0) && (vm.esppProfile.importCount <= 0);
        });
    }

})();