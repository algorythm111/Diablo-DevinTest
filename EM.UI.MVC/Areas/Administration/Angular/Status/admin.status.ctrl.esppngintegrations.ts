(function () {
    'use strict';

    angular.module("admin.status").controller("esppNGIntegrationsController", esppNGIntegrationsController);

    esppNGIntegrationsController.$inject = ["$scope", "statusGateway", "$uibModal", "$q", "$location", "profileState", "uiAlertsService", "$window", "$state"];
    function esppNGIntegrationsController($scope, statusGateway, $uibModal, $q, $location, profileState, uiAlertsService, $window, $state) {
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
                console.log('broker profile', result);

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

        vm.dataPager = function (pageSize, pageNum, theDate) {
            var deferredValue = $q.defer();
            var promises = {
                transfers: vm.gateway.getEsppNGTransfers(pageSize, pageNum)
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
        var scheduleExportTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.scheduleexport.html";

        vm.scheduleExport = function () {
            uiAlertsService.clearAlerts();
            var modalInstance = $uibModal.open({
                templateUrl: scheduleExportTemplate,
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

                var connectorId = result.connectorId;
                var exportType = result.exportType;
                var purchaseDate = result.purchaseDate;
                var ticker = result.ticker;
                var selectedFileType = result.selectedFileType;
                var asOfDate = result.asOfDate;

                var exportPromise = vm.gateway.esppNGIntegrationScheduleExport(selectedFileType.connectorCompanyFileId, asOfDate, exportType, purchaseDate, ticker);

                exportPromise.then(function (result) {
                    uiAlertsService.success('Successfully Scheduled ESPP Purchase export. Please, refresh the page to update the list.');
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
                displayName: 'Schedule Export',
                action: vm.scheduleExport,
                hide: vm.esppProfileLoading
            },
        ];

        $scope.$watch(function () {
            return vm.esppProfileLoading;
        }, function () {
            vm.actionList[0].hide = vm.esppProfileLoading;
        });
    }

})();