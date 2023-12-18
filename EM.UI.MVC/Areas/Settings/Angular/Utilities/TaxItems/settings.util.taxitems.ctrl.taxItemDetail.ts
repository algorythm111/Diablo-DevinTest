(function () {
    angular.module('settings.util').controller('settingsUtilTaxItemDetailController', ctrlFn);
    ctrlFn.$inject = ["$stateParams", "utilitiesMainSvc", "taxItemsSvc", "uiAlertsService", "$state", "$q", "$scope", "$confirm", "validationService", "$localStorage"];

    function ctrlFn($stateParams, utilitiesMainSvc, taxItemsSvc, uiAlertsService, $state, $q, $scope, $confirm, validationService, $localStorage) {
        var vm = this;
        $scope.stopNavigationOnUnsavedChanges = true;
        vm.showBrokerJurisdiction = false;
        if ($localStorage["userProfileLocal"] != null) {
            vm.showBrokerJurisdiction = $localStorage.userProfileLocal.showBrokerJurisdiction;
        }
        let allowMutliCurrency: boolean = $localStorage?.userProfileLocal?.companyCurrencySettings?.allowMultiCurrency;
        vm.countryCurrency;
        vm.taxItemId = $stateParams.id;
        vm.utilitiesMainService = utilitiesMainSvc;
        vm.utilitiesMainService.isInitialized.intialized = false;
        vm.taxItem = {};
        vm.taxItem.taxItemRates = [];
        vm.newTaxItemRate = {};
        vm.taxItemOptions = {};
        vm.countryOptions = [];
        vm.countryCurrencyOptions = [];
        vm.stateOptions = [];
        vm.districtOptions = [];
        uiAlertsService.clearAlerts();
        vm.selectedTaxItemRates = [];
        vm.valSvc = validationService;
        vm.isCreatingNew = isNewItem(vm.taxItemId);

        vm.validationContext = {};
        vm.validationContext.activeForm = "General"; // which form are we looking at?
        vm.validationContext.persistTabErrors = false; // should the tabs stay an ugly red due to errors?
        vm.validationContext.taxItemDetailForm = true;
        vm.validationContext.newTaxRateForm = true;
        vm.validationContext.isValid = function () {
            return vm.validationContext.taxItemDetailForm;
        }

        vm.updateTypeBasedOnSelection = function () {
            if (vm.taxItem.isFICAMedicare && vm.newTaxItemRate.rateOrAmountCode === "Amount") {
                vm.newTaxItemRate.rateOrAmountCode = "Rate";
            }
        }

        vm.updateDropdownsBasedOnSelection = function () {
            var currentCountry = vm.taxItem.country;
            var currentState = vm.taxItem.stateOrProvince;
            var possibleStates = [];
            var possibleDistricts = [];
            if (currentCountry) {
                vm.countryCurrency = '';
                vm.taxItemOptions.states.forEach(function (state) {
                    if (state.parentLookupValue && state.parentLookupValue.description === currentCountry) {
                        possibleStates.push(state);
                    }
                });
                if (allowMutliCurrency) {
                    if (isNewItem(vm.taxItemId)) {
                        setCountryCurrency(currentCountry);
                    }
                    else {
                        $confirm({ text: "Update in country will update existing tax item currency without any currency conversion. Continue?" }, { size: "sm" })
                            .then(function () {
                                setCountryCurrency(currentCountry);
                            });
                    }
                }
            }

            if (currentState) {
                possibleDistricts.push({ description: '', value: '--None--' });
                vm.taxItemOptions.districts.forEach(function (district) {
                    if (district.parentLookupValue && district.parentLookupValue.description === currentState) {
                        possibleDistricts.push(district);
                    }
                });
            }
            vm.stateOptions = possibleStates;
            vm.districtOptions = possibleDistricts;
        }

        vm.taxItemRateGridOptions = {
            columnDefs: [
                {
                    field: 'effectiveDate',
                    displayName: 'EFFECTIVE DATE',
                    type: 'date',
                    enableColumnMenu: false,
                    cellFilter: 'date:"MM/dd/yyyy"',
                    filterCellFiltered: true,
                    cellClass: 'grid-align-center'
                },
                { field: 'rate', displayName: 'RATE / AMOUNT', enableColumnMenu: false },
                { field: 'annualSalaryLimit', displayName: 'ANNUAL SALARY LIMIT', enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', cellFilter: 'customCurrency' }
            ],
            data: vm.taxItem.taxItemRates
        }

        vm.taxItemRateGridOptions.selectionRowHeaderWidth = 80;
        vm.taxItemRateGridOptions.rowHeight = 40;
        vm.taxItemRateGridOptions.enableRowSelection = true;
        vm.taxItemRateGridOptions.enableSelectAll = true;
        vm.taxItemRateGridOptions.enableFiltering = true;
        vm.taxItemRateGridOptions.onRegisterApi = function (gridApi) {
            $scope.gridApi = gridApi;
            gridApi.selection.on.rowSelectionChanged($scope,
                function () {
                    vm.selectedTaxItemRates = gridApi.selection.getSelectedRows();
                });
            gridApi.selection.on.rowSelectionChangedBatch($scope,
                function () {
                    vm.selectedTaxItemRates = gridApi.selection.getSelectedRows();
                });
        }
        vm.getOptions = function () {
            vm.utilitiesMainService.isInitialized.intialized = false;
            var statesPromise = taxItemsSvc.getLookUpCategoryValues(1);
            var countriesPromise = taxItemsSvc.getLookUpCategoryValues(6);
            var districtsPromise = taxItemsSvc.getLookUpCategoryValues(22);
            var countryCurrencyPromise = taxItemsSvc.getLookUpCategoryValues(21);//Getting the country currency data.
            $q.all([statesPromise, countriesPromise, districtsPromise, countryCurrencyPromise])
                .then(function (results) {
                    vm.taxItemOptions.states = _.sortBy(results[0].data.lookupValues, 'description');
                    vm.taxItemOptions.countries = _.sortBy(results[1].data.lookupValues, 'description');
                    vm.taxItemOptions.districts = _.sortBy(results[2].data.lookupValues, 'value');
                    vm.districtOptions = angular.copy(vm.taxItemOptions.districts);
                    vm.stateOptions = angular.copy(vm.taxItemOptions.states);
                    vm.countryOptions = angular.copy(vm.taxItemOptions.countries);
                    vm.countryCurrencyOptions = _.sortBy(results[3].data.lookupValues, 'description');
                    vm.utilitiesMainService.isInitialized.intialized = true;
                    vm.updateDropdownsBasedOnSelection();
                }, function () {
                    vm.utilitiesMainService.isInitialized.intialized = true;
                });
        }

        vm.loadData = function () {
            vm.utilitiesMainService.isInitialized.intialized = false;
            var getTaxItemDetailsPromise = taxItemsSvc.getTaxItemDetails(vm.taxItemId);

            getTaxItemDetailsPromise.then(function (result) {
                vm.taxItem = result.data;
                vm.taxItem.brokerJurisdictionDesc = GetBrokerJurisdiction(vm.taxItem.brokerJurisdictionId);
                vm.taxItemRateGridOptions.data = result.data.taxItemRates;
                vm.getOptions();
                updateFicaMedicare();
            });
            getTaxItemDetailsPromise.finally(function () {
                vm.utilitiesMainService.isInitialized.intialized = true;
            });
        }

        if (isNewItem(vm.taxItemId)) {
            vm.taxItem.brokerJurisdictionDesc = "None";
            vm.getOptions();
        } else {
            vm.loadData();
        }


        vm.addTaxItemRate = function () {
            var isValid = vm.validationContext.newTaxRateForm;
            if (isValid) {
                if (vm.taxItem.taxItemRates.some(function (rate) {
                    var date1 = new Date(rate.effectiveDate);
                    var date2 = new Date(vm.newTaxItemRate.effectiveDate);
                    return date1.getTime() == date2.getTime();
                })) {
                    var alert = {
                        type: "warning",
                        message: "Duplicate effective date is not allowed."
                    }
                    uiAlertsService.addNewAlert(alert);
                } else {
                    vm.taxItem.taxItemRates.push(vm.newTaxItemRate);
                    vm.newTaxItemRate = {};
                    $scope.newTaxRateForm.$setPristine();
                    updateFicaMedicare();
                }
            } else {
                uiAlertsService.clearAlerts();
                var alert = {
                    type: "danger",
                    message: "There are fields missing required for save. See the field(s) indicated below."
                }
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("newRateFormValidation", true);
            }
        }

        vm.deleteSelected = function () {
            $confirm({ text: 'Deleting the selected rates cannot be reversed. Continue?' },
                { size: 'sm' })
                .then(function () {
                    vm.selectedTaxItemRates.forEach(function (rate) {
                        var i = 0;
                        vm.taxItem.taxItemRates.forEach(function (existingRate) {
                            if (rate.rate == existingRate.rate &&
                                rate.effectiveDate == existingRate.effectiveDate &&
                                rate.withholdingSalaryLimit == existingRate.withholdingSalaryLimit) {
                                vm.taxItem.taxItemRates.splice(i, 1);
                                vm.taxItemRateGridOptions.data = vm.taxItem.taxItemRates;
                            }
                            i++;
                        });
                    });
                    updateFicaMedicare();
                });
        }

        vm.persistTaxItem = function (exitAfterSaving) {
            var isValid = vm.validationContext.isValid();
            const alert = {} as IAlert;
            if (isValid) {
                vm.utilitiesMainService.isInitialized.intialized = false;
                vm.taxItem.brokerJurisdictionId = GetBrokerJurisdictionId(vm.taxItem.brokerJurisdictionDesc);
                uiAlertsService.createSavingAlert();
                $scope.taxItemDetailForm.$setPristine();
                if (vm.taxItem.district === '--None--') {
                    vm.taxItem.district = null;
                }
                var savePromise;
                if (isNewItem(vm.taxItemId)) {
                    savePromise = taxItemsSvc.createTaxItem(vm.taxItem);
                } else {
                    savePromise = taxItemsSvc.updateTaxItem(vm.taxItem);
                }
                savePromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        if (isNewItem(vm.taxItemId)) {
                            vm.taxItemId = result.createdIds[0];
                        }
                        vm.loadData();
                    }
                });
                savePromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(function () {
                    vm.utilitiesMainService.isInitialized.intialized = true;
                    if (exitAfterSaving) {
                        $state.go("TaxItems", {}, { reload: true });
                    }
                });
            } else {
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "There are fields missing required for save. See the field(s) indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
        }


        vm.saveChanges = function () {
            vm.persistTaxItem(false);
        }

        vm.saveChangesAndExit = function () {
            vm.persistTaxItem(true);
        }

        vm.exitWithoutSaving = function () {
            $state.go("TaxItems", {}, { reload: true });
        }

        vm.deleteTaxItem = function () {
            var confirmMessage = "Deleting the Tax Item cannot be reversed.\n* Deleting this tax item will delete this tax from\n   all existing taxable event transactions.\nContinue?";
            $confirm({ text: confirmMessage },
                {
                    size: 'sm', template: '<div class="modal-header"><h3 class="modal-title">{{data.title}}</h3></div>' +
                        '<div class="modal-body" style="white-space: pre-wrap;">{{data.text}}</div>' +
                        '<div class="modal-footer">' +
                        '<button class="btn btn-primary" ng-click="ok()">{{data.ok}}</button>' +
                        '<button class="btn btn-secondary" ng-click="cancel()">{{data.cancel}}</button>' +
                        '</div>'
                }).then(function () {
                    uiAlertsService.clearAlerts();
                    var deleteTaxItemPromise = taxItemsSvc.deleteTaxItem(vm.taxItemId);
                    var alert = {
                        type: "info",
                        message: "Deleting Tax Item."
                    }
                    uiAlertsService.addNewAlert(alert);
                    deleteTaxItemPromise.then(function (result) {
                        if (result.successful) {
                            uiAlertsService.clearAlerts();
                            var alert = {
                                type: "success",
                                message: "Tax Item Deleted."
                            }
                            uiAlertsService.addNewAlert(alert);
                            $state.go("TaxItems", {}, { reload: true });
                        }
                    });

                    deleteTaxItemPromise.catch(function (resp) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErroAlert(resp);
                    });
                });
        }

        vm.actionList = [
            {
                displayName: "Save",
                action: vm.saveChanges,
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: vm.saveChangesAndExit,
                safeForReadOnly: false
            },
            {
                displayName: "Exit Without Saving",
                action: vm.exitWithoutSaving
            }
        ];


        // validation
        $scope.$watch('taxItemDetailForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.taxItemDetailForm = value;
            }
        });

        $scope.$watch('newTaxRateForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.validationContext.newTaxRateForm = value;
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.taxItemDetailForm);
        });

        $scope.$on("newRateFormValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.newTaxRateForm);
        });
        if (!isNewItem(vm.taxItemId)) {
            vm.actionList.push({
                displayName: "Delete Tax Item",
                action: vm.deleteTaxItem,
                safeForReadOnly: false
            });
        };
        function isNewItem(id) {
            return Number(id) <= 0;
        }

        function GetBrokerJurisdiction(brokerJurisdictionId) {
            var brokerJurisdictionDesc = "";
            switch (brokerJurisdictionId) {
                case 0:
                    brokerJurisdictionDesc = "None";
                    break;

                case 10:
                    brokerJurisdictionDesc = "Local 3";
                    break;

                case 11:
                    brokerJurisdictionDesc = "Local 4";
                    break;

                default:
                    brokerJurisdictionDesc = "None";
                    break;
            }
            return brokerJurisdictionDesc;
        }

        function GetBrokerJurisdictionId(brokerJurisdictionDesc) {
            var brokerJurisdictionId = null;
            switch (brokerJurisdictionDesc) {
                case "None":
                    brokerJurisdictionId = 0;
                    break;

                case "Local 3":
                    brokerJurisdictionId = 10;
                    break;

                case "Local 4":
                    brokerJurisdictionId = 11;
                    break;

                default:
                    brokerJurisdictionId = null;
                    break;
            }
            return brokerJurisdictionId;
        }

        function updateFicaMedicare() {
            vm.ficaMedicareDisabled = !vm.taxItem.isFICAMedicare && vm.taxItem.taxItemRates.some(function (rate) {
                return rate.rateOrAmountCode === "Amount";
            });
        }

        function setCountryCurrency(currentCountry: string) {
            let countryCode = vm.countryOptions.find(f => f.description === currentCountry).value;
            let countryCurrencyDetails = vm.countryCurrencyOptions.find(f => f.value === countryCode).description;
            if (countryCurrencyDetails && countryCurrencyDetails.includes('|')) {
                let splittedValues = countryCurrencyDetails.split('|');
                vm.countryCurrency = `${splittedValues[1]} (${splittedValues[0]}) - ${splittedValues[2]}`;
            }
        }
    }
})();