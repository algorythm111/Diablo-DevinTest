(function () {
    'use strict';

    angular.module("admin.esppProviders").config(cnfgFn);

    cnfgFn.$inject = ["$mdThemingProvider"];
    function cnfgFn($mdThemingProvider) {
        // #0052C2, baml color
        $mdThemingProvider.definePalette('baml', {
            '50': '#e3f2fd',
            '100': '#bbdefb',
            '200': '#90caf9',
            '300': '#64b5f6',
            '400': '#42a5f5',
            '500': '#2196f3', // #2196f3
            '600': '#0052C2', // #1e88e5
            '700': '#003fac', // #1976d2
            '800': '#0035a0', // #1565c0
            '900': '#00238d', // #0d47a1
            'A100': '#82b1ff', // #edd9b0
            'A200': '#448aff', // #e2c17d
            'A400': '#3d5afe', // #d199s8
            'A700': '#304ffe', // #c27100
            'contrastDefaultColor': 'light',
            'contrastDarkColors': '50 100 200 300 400 A100',
            'contrastStrongLightColors': '500 600 700 A200 A400 A700'
        });

        $mdThemingProvider.theme('default')
            .primaryPalette('baml',
                {
                    'default': '600', // by default use shade 400 from the certent palette for primary intentions
                    'hue-1': '200', // use shade 100 for the <code>md-hue-1</code> class
                    'hue-2': '700', // use shade 600 for the <code>md-hue-2</code> class
                    'hue-3': 'A200' // use shade A100 for the <code>md-hue-3</code> class
                });

        // #FF7130, certent-color
        //$mdThemingProvider.definePalette('certent', {
        //    '50': '#fce9e5',
        //    '100': '#ffccb7',
        //    '200': '#ffab88',
        //    '300': '#ff8b58',
        //    '400': '#ff7230',
        //    '500': '#f35a00',
        //    '600': '#f35400',
        //    '700': '#e64c00',
        //    '800': '#d84500',
        //    '900': '#bf3700',
        //    'A100': '#ffd180', //#b5e8ff
        //    'A200': '#ffab40', //#84d9ff
        //    'A400': '#ff9100', //#30bdff
        //    'A700': '#ff6d00', //#1290db
        //    'contrastDefaultColor': 'dark',
        //    'contrastLightColors': '800 900',
        //    'contrastStrongLightColors': '800 900'
        //});

        //$mdThemingProvider.theme('default')
        //    .primaryPalette('certent',
        //        {
        //            'default': '400', // by default use shade 400 from the certent palette for primary intentions
        //            'hue-1': '100', // use shade 100 for the <code>md-hue-1</code> class
        //            'hue-2': '600', // use shade 600 for the <code>md-hue-2</code> class
        //            'hue-3': 'A100' // use shade A100 for the <code>md-hue-3</code> class
        //        });
    }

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