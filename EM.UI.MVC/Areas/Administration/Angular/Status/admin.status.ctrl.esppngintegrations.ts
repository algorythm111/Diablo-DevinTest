(function () {
    'use strict';

    angular.module("admin.status").controller("esppNGIntegrationsController", esppNGIntegrationsController);

    esppNGIntegrationsController.$inject = ["$scope", "statusGateway", "$uibModal", "$q", "profileState", "uiAlertsService", "$window"];
    function esppNGIntegrationsController($scope, statusGateway, $uibModal, $q, profileState, uiAlertsService, $window) {
        var vm = this;
        vm.gateway = statusGateway;
        vm.profileState = profileState;
        vm.connectorCompanyId = 0;
        vm.esppProfile = {};
        vm.esppProfileLoading = true;

        vm.spinner = {
            active: true
        };

        var alert = {
            type: "info",
            message: "Scheduling Export..."
        };
        uiAlertsService.clearAlerts();

        // initialize our profile
        var profilePromise = vm.profileState.reload();
        profilePromise.then(function () {

            var promises = [];

            // initialize broker profile
            var loadBrokerProfilePromise = vm.gateway.getBrokerProfile();
            promises.push(loadBrokerProfilePromise);

            loadBrokerProfilePromise.then(function (result) {
                vm.esppProfile = result;
                vm.connectorInterfaceType = result.connectorInterfaceType;
                vm.connectorCompanyId = result.connectorCompanyId;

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
            });

            $q.all(promises)
                .then(function () {
                    vm.esppProfileLoading = false;
                });
        });

        // data to be passed into the list page directive
        vm.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        vm.pageName = "ESPP Integration";

        vm.dataPager = function (pageSize, pageNum) {
            var deferredValue = $q.defer();
            var promises = {
                transfers: vm.gateway.getEsppTransfers(pageSize, pageNum)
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

                    combined.data.push(item);
                });
                deferredValue.resolve(combined);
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

        // the grid will use this function to fire on-click
        vm.onclickfunc = function (row) {
            if (!row.hasErrors) {
                return;
            }
            var modalInstance = $uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Status/admin.status.modal.brokererrordetail.html',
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

        vm.scheduleExport = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: "/em/Areas/Administration/Angular/Status/admin.status.modal.scheduleexport.html",
                controller: 'adminStatusEsppNGIntegrationsScheduleExportModalController',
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

                var exportType = result.exportType;
                var purchaseDate = result.purchaseDate;
                var ticker = result.ticker;
                var selectedFileType = result.selectedFileType;
                var asOfDate = result.asOfDate;
                var includeCorrection = result.includeCorrection;

                if (!includeCorrection) {
                    var exportPromise = vm.gateway.esppIntegrationScheduleExport(selectedFileType.connectorCompanyFileId, asOfDate, exportType, purchaseDate, ticker);

                    exportPromise.then(function (result) {
                        uiAlertsService.success('Successfully Scheduled ESPP Purchase export. Please, refresh the page to update the list.');
                    })
                        .catch(function (err) {
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createErrorAlert(err);
                        });
                }
                else {
                    var exportCorrectionPromise = vm.gateway.esppIntegrationScheduleCorrectionExport(asOfDate, exportType, purchaseDate, ticker);
                    exportCorrectionPromise.then(function (result) {
                        uiAlertsService.success('Successfully Scheduled ESPP Purchase Correction export. Please, refresh the page to update the list.');
                    })
                        .catch(function (err) {
                            uiAlertsService.clearAlerts();
                            uiAlertsService.createErrorAlert(err);
                        });
                }
                return;
            });
        }

        vm.exportNow = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: "/em/Areas/Administration/Angular/Status/admin.status.modal.esppngbrokerexport.html",
                controller: 'statusEsppNGBrokerExportModalController',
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
                uiAlertsService.addInfo("Submitting Export...");

                var exportRequest: BrokerExportRequestDTO = {
                    connectorId: result.connectorId,
                    brokerId: vm.profileState.brokerId,
                    exportType: result.exportType,
                    asOfDate: result.asOfDate,
                    startDate: result.exportStart,
                    endDate: result.exportEnd,
                    includePrevious: result.includePrevious,
                    isDelta: result.isDelta,
                    includeFilters: result.includeFilters,
                    esppFile: true,
                    selectedFileTypeId: result.selectedFileType.id
                };

                var exportPromise = vm.gateway.brokerExportWithRequest(result.connectorId, exportRequest);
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

        vm.enableDisableFileTransfer = () => {
            uiAlertsService.clearAlerts();

            var modalInstance = $uibModal.open({
                templateUrl: "/em/Areas/Administration/Angular/Status/admin.status.modal.enableDisableEsppNGFileTransferMode.html",
                controller: 'statusEnableDisableEsppNGFileTransferModeModalController',
                controllerAs: 'ctrl',
                size: 'multiselect',
                scope: $scope,
                resolve: {
                    profile: () => vm.esppProfile
                }
            });

            modalInstance.result.then(function (result) {
                uiAlertsService.info("Updating company file status...");

                var connectorId = result.connectorId;

                if (vm.esppProfile.connectorClientCompanyId === 'NEXTGEN111111') {
                    const data: Record<string, any> = {};
                    if (result.scheduledExportSelectedFileIds != null) {
                        data.scheduledExportFileIds = result.scheduledExportSelectedFileIds;
                    }

                    if (result.manualExportSelectedFileIds != null) {
                        data.manualExportFileIds = result.manualExportSelectedFileIds;
                    }

                    // Add hold export options to the data payload
                    data.holdIndefinitely = result.holdIndefinitely;
                    data.holdUntilTime = result.holdUntilTime;

                    data.esppFile = true;

                    var enableDisableFilePromise = vm.gateway.enableDisableFilesTransferMode(connectorId, data);
                }
                enableDisableFilePromise.then(function () {
                    uiAlertsService.success("Update Successful");
                    $window.location.reload();
                })
                    .catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                    });
                return;
            });
        };

        vm.actionList = [
            {
                displayName: 'Schedule Export',
                action: vm.scheduleExport,
                hide: vm.esppProfileLoading
            },
            {
                displayName: 'Export Now',
                action: vm.exportNow,
                hide: vm.esppProfileLoading
            },
            {
                displayName: 'Enable/Disable File Transfer',
                action: vm.enableDisableFileTransfer,
                hide: vm.esppProfileLoading
            },
        ];

        $scope.$watch(function () {
            return vm.esppProfileLoading;
        }, function () {
            vm.actionList[0].hide = vm.esppProfileLoading;
            vm.actionList[1].hide = vm.esppProfileLoading;
            vm.actionList[2].hide = vm.esppProfileLoading;
        });
    }

})();