(function () {
    'use strict';

    angular.module("admin.esppProviders").controller("configurationController", ctrlFn);

    ctrlFn.$inject = ["$state", "$stateParams", "esppProviderService", "uiAlertsService"];
    function ctrlFn($state, $stateParams, esppProviderService, uiAlertsService) {
        var vm = this;

        if (!$stateParams.providerInfo) {
            $state.go('ProviderList');
        } else {
            vm.info = $stateParams.providerInfo;
            vm.spinner = { active: false };

            if (!vm.info.importSchedule) {
                vm.info.importSchedule = {};
            } else {
                if (vm.info.importSchedule.startTime) {
                    vm.importStartTime = moment(vm.info.importSchedule.startTime, "HH:mm").toDate();
                }
                if (vm.info.importSchedule.endTime) {
                    vm.importEndTime = moment(vm.info.importSchedule.endTime, "HH:mm").toDate();
                }
            }

            if (!vm.info.exportSchedule.scheduleSubCode) {
                vm.info.exportSchedule.scheduleSubCode = '';
            }

            if (!vm.info.exportSchedule) {
                vm.info.exportSchedule = {};
            } else {
                if (vm.info.exportSchedule.startTime) {
                    vm.exportStartTime = moment(vm.info.exportSchedule.startTime, "HH:mm").toDate();
                }
                if (vm.info.exportSchedule.endTime) {
                    vm.exportEndTime = moment(vm.info.exportSchedule.endTime, "HH:mm").toDate();
                }
            }

            if (!vm.info.exportSchedule.scheduleSubCode) {
                vm.info.exportSchedule.scheduleSubCode = '';
            }

            vm.relationships = esppProviderService.getConnectorRelationships();

            vm.selectedRelationship =
                vm.relationships.filter(function(x) { return x.code === vm.info.relationship; }).length
                ? vm.relationships.filter(function(x) { return x.code === vm.info.relationship; })[0]
                : {};

            clearAlerts();
        }

        vm.save = function () {
            clearAlerts();
            var error = validateData();

            if (error) {
                uiAlertsService.addNewAlert({
                    type: "danger",
                    message: "There are missing or invalid fields required for save. See field(s) indicated below."
                });
            } else {
                vm.spinner.active = true;
                esppProviderService.saveConfiguration(vm.info)
                    .then(function(result) {
                        vm.spinner.active = false;
                        $state.go('ProviderList');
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
                        vm.spinner.active = false;
                    });
            }
        }

        vm.cancel = function () {
            clearAlerts();
            $state.go('ProviderList');
        }

        function validateData() {
            var error = false;
            if (vm.selectedRelationship.code) {
                vm.info.relationship = vm.selectedRelationship.code;
            } else {
                error = true;
                vm.relationshipError = true;
            }

            if (!vm.info.importSchedule.scheduleSubCode) {
                error = true;
                vm.importFrequencyError = true;
            }

            if (vm.importStartTime) {
                vm.info.importSchedule.startTime = moment(vm.importStartTime).format("HH:mm");
            } else {
                error = true;
                vm.importStartError = true;
            }

            if (vm.importEndTime && vm.importEndTime > vm.importStartTime) {
                vm.info.importSchedule.endTime = moment(vm.importEndTime).format("HH:mm");
            } else {
                error = true;
                vm.importEndError = true;
            }

            if (!vm.info.exportSchedule.scheduleSubCode) {
                error = true;
                vm.exportFrequencyError = true;
            }

            if (vm.exportStartTime) {
                vm.info.exportSchedule.startTime = moment(vm.exportStartTime).format("HH:mm");
            } else {
                error = true;
                vm.exportStartError = true;
            }

            if (vm.exportEndTime && vm.exportEndTime > vm.exportStartTime) {
                vm.info.exportSchedule.endTime = moment(vm.exportEndTime).format("HH:mm");
            } else {
                error = true;
                vm.exportEndError = true;
            }

            if (!vm.info.importSchedule.companyId) {
                vm.info.importSchedule.companyId = vm.info.companyId;
            }

            if (!vm.info.importSchedule.scheduleName) {
                vm.info.importSchedule.scheduleName = 'IntegerationBrokerBoomiImport';
            }

            if (!vm.info.importSchedule.scheduleCode) {
                vm.info.importSchedule.scheduleCode = 'Daily';
            }

            if (!vm.info.importSchedule.description) {
                vm.info.importSchedule.description = 'Import files from connector';
            }

            if (!vm.info.exportSchedule.companyId) {
                vm.info.exportSchedule.companyId = vm.info.companyId;
            }

            if (!vm.info.exportSchedule.scheduleName) {
                vm.info.exportSchedule.scheduleName = 'IntegerationBrokerBoomiExport';
            }

            if (!vm.info.exportSchedule.scheduleCode) {
                vm.info.exportSchedule.scheduleCode = 'Daily';
            }

            if (!vm.info.exportSchedule.description) {
                vm.info.exportSchedule.description = 'Export files from connector';
            }

            return error;
        }

        function clearAlerts() {
            uiAlertsService.clearAlerts();

            vm.relationshipError = false;
            vm.importFrequencyError = false;
            vm.importStartError = false;
            vm.importEndError = false;
            vm.exportFrequencyError = false;
            vm.exportStartError = false;
            vm.exportEndError = false;
        }
    }
})();