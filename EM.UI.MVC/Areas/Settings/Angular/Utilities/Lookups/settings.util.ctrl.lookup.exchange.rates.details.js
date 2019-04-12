(function () {
    angular.module("settings.util")
    .controller("settingsLookupExchangeRatesDetailsController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["$stateParams", "lookupSvc", "uiAlertsService", "$state", "$scope", "validationService", "$confirm", "uiGridConstants"];
    function ctrlFn($stateParams, lookupSvc, uiAlertsService, $state, $scope, validationService, $confirm, uiGridConstants) {

        var vm = this;
        vm.state = $stateParams.state;
        if (vm.state === '') {
            vm.state = 'new';
        }
        vm.date = new Date($stateParams.date);

        vm.lookupService = lookupSvc;
        vm.valSvc = validationService;
        //vm.lookupService.isNewExchangeRate = true;

        // column definitions to be passed into the list page directive
        vm.columnDefs = [
            {
                field: 'currencyDescription',
                displayName: 'CURRENCY',
                visible: true,
                enableColumnMenu: false,
                enableCellEdit: false
            },
            {
                field: 'sunday.exchangeRate',
                displayName: 'SUNDAY',
                visible: true,
                enableColumnMenu: false,
                cellFilter: 'currency :"$": "5"',
                enableCellEdit: true,
                editableCellTemplate:
                    '<div class=\'form-group\'><form name="inputForm"><input type="number" ng-class="\'colt\' + col.uid" ui-grid-editor ng-model="MODEL_COL_FIELD"></form></div>'
            },
            {
                field: 'monday.exchangeRate',
                displayName: 'MONDAY',
                visible: true,
                enableColumnMenu: false,
                cellFilter: 'currency :"$": "5"',
                enableCellEdit: true,
                editableCellTemplate:
                    '<div class=\'form-group\'><form name="inputForm"><input type="number" ng-class="\'colt\' + col.uid" ui-grid-editor ng-model="MODEL_COL_FIELD"></form></div>'
            },
            {
                field: 'tuesday.exchangeRate',
                displayName: 'TUESDAY',
                visible: true,
                enableColumnMenu: false,
                cellFilter: 'currency :"$": "5"',
                enableCellEdit: true,
                editableCellTemplate:
                    '<div class=\'form-group\'><form name="inputForm"><input type="number" ng-class="\'colt\' + col.uid" ui-grid-editor ng-model="MODEL_COL_FIELD"></form></div>'
            },
            {
                field: 'wednesday.exchangeRate',
                displayName: 'WEDNESDAY',
                visible: true,
                enableColumnMenu: false,
                cellFilter: 'currency :"$": "5"',
                enableCellEdit: true,
                editableCellTemplate:
                    '<div class=\'form-group\'><form name="inputForm"><input type="number" ng-class="\'colt\' + col.uid" ui-grid-editor ng-model="MODEL_COL_FIELD"></form></div>'
            },
            {
                field: 'thursday.exchangeRate',
                displayName: 'THURSDAY',
                visible: true,
                enableColumnMenu: false,
                cellFilter: 'currency :"$": "5"',
                enableCellEdit: true,
                editableCellTemplate:
                    '<div class=\'form-group\'><form name="inputForm"><input type="number" ng-class="\'colt\' + col.uid" ui-grid-editor ng-model="MODEL_COL_FIELD"></form></div>'
            },
            {
                field: 'friday.exchangeRate',
                displayName: 'FRIDAY',
                visible: true,
                enableColumnMenu: false,
                cellFilter: 'currency :"$": "5"',
                enableCellEdit: true,
                editableCellTemplate:
                    '<div class=\'form-group\'><form name="inputForm"><input type="number" ng-class="\'colt\' + col.uid" ui-grid-editor ng-model="MODEL_COL_FIELD"></form></div>'
            },
            {
                field: 'saturday.exchangeRate',
                displayName: 'SATURDAY',
                visible: true,
                enableColumnMenu: false,
                cellFilter: 'currency :"$": "5"',
                enableCellEdit: true,
                editableCellTemplate:
                    '<div class=\'form-group\'><form name="inputForm"><input type="number" ng-class="\'colt\' + col.uid" ui-grid-editor ng-model="MODEL_COL_FIELD"></form></div>'
            }
        ];

        vm.gridOptions = {
            columnDefs: vm.columnDefs,
            enableSelectAll: false,
            enableCellEditOnFocus: true,
            onRegisterApi: function (gridApi) {
                vm.gridApi = gridApi;
            }
        };

        vm.saveExchange = function () {
            vm.lookupService.utilitiesMainService.isInitialized.intialized = false;
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            vm.persistExchange(false);
        };

        vm.saveLookupAndExit = function () {
            vm.lookupService.utilitiesMainService.isInitialized.intialized = false;
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            vm.persistExchange(true);
        };

        vm.persistExchange = function (shouldExit) {

            var isValid = vm.lookupService.validationContext.isValid();
            //variable to store alerts
            if (isValid) {

                var data = [];

                vm.lookupService.exchangeRateDetail.data.forEach(function (obj) {
                    var countryCode = '';
                    var asOf = null;
                    for (var k in obj) {
                        if (obj.hasOwnProperty(k)) {
                            if (k === 'countryCode') {
                                countryCode = obj[k].toUpperCase();;
                            } else if (k !== 'currencyDescription' && k !== '$$hashKey') {
                                var innerObj = obj[k];
                                for (var key in innerObj) {
                                    if (innerObj.hasOwnProperty(key)) {
                                        if (key === 'asOf') asOf = innerObj[key];
                                        if (key === 'exchangeRate') {
                                            var item = { countryCode: countryCode, asOf: asOf, exchangeRate: innerObj[key] };
                                            data.push(item);
                                        }
                                    }
                                }
                            }
                        }
                    }

                });

                var dto = { state: vm.lookupService.exchangeRateDetail.state, data: data };

                var promise = vm.lookupService.saveExchangeRateChanges(dto);
                promise.then(function result() {
                    if (shouldExit) {
                        vm.lookupService.exchangeRateDetail = { state: 'new', exchangeRateDate: null, data: [] };
                        $state.go("LookupTables.ExchangeRates", null, { reload: true });
                    }
                    //vm.lookupService.isNewExchangeRate = false;
                    vm.lookupService.exchangeRateDetail.state = 'edit';
                    vm.state = 'edit';

                    var dates = vm.lookupService.getWeekdays(vm.lookupService.exchangeRateDetail.exchangeRateDate);
                    if (dates.length > 0) {
                        var sunday = dates[0].toLocaleDateString('en-US');
                        var saturday = dates[6].toLocaleDateString('en-US');
                        vm.lookupService.exchangeRateDetail.displayAsOf = sunday + " - " + saturday;
                    }

                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                });
                promise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                promise.finally(function () {
                    vm.lookupService.utilitiesMainService.isInitialized.intialized = true;
                });
            } else {
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "There are a missing fields or fields that should be entered in a correct format before saving.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }

            vm.lookupService.utilitiesMainService.isInitialized.intialized = true;
        };

        vm.exit = function () {
            $state.go("LookupTables.ExchangeRates", null, { reload: true });
        };

        vm.actionList = [
            {
                displayName: "Save",
                action: vm.saveExchange
            },
            {
                displayName: "Save & Exit",
                action: vm.saveLookupAndExit
            },
            {
                displayName: "Exit without Saving",
                action: vm.exit
            }
        ];

        vm.loadExchangeRateData = function () {
            if (vm.date) {
                vm.lookupService.utilitiesMainService.isInitialized.initialized = false;
                var promise = vm.lookupService.initializeExchangeRatesData(vm.state, vm.date);
                promise.then(function () {
                    vm.gridOptions.data = vm.lookupService.exchangeRateDetail.data;
                    if (vm.columnDefs.length > 0) {

                        var date = vm.lookupService.exchangeRateDetail.exchangeRateDate;
                        var dates = vm.lookupService.getWeekdays(date);

                        for (var i = 1; i < vm.columnDefs.length; i++) {
                            var dateString = dates[i - 1].toLocaleDateString('en-US');
                            vm.columnDefs[i].displayName = dateString;
                        }

                        vm.gridApi.core.notifyDataChange(uiGridConstants.dataChange.COLUMN);

                        //            var weekdays = new Array(7);
                        //            weekdays[0] = "SUNDAY";
                        //            weekdays[1] = "MONDAY";
                        //            weekdays[2] = "TUESDAY";
                        //            weekdays[3] = "WEDNESDAY";
                        //            weekdays[4] = "THURSDAY";
                        //            weekdays[5] = "FRIDAY";
                        //            weekdays[6] = "SATURDAY";

                    }

                    vm.lookupService.utilitiesMainService.isInitialized.initialized = true;

                });
            };

        };

        $scope.$watch(function() {
                return vm.date;
            },
            function () {
                vm.loadExchangeRateData();
            });

        //add watch for validation
        $scope.$watch('exchangeRatesForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.lookupService.validationContext.exchangeRatesForm = value;
            }
        });

        ////broadcast
        $scope.$on("manualValidation", function () {
            vm.valSvc.setFormDirty($scope.exchangeRatesForm);
        });
    }
})();
