(function () {
    angular.module("admin.participants")
        .controller("adminParticipantTaxController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["participantSvc", "participantGatewaySvc", "$scope", "validationService", "$location", "$uibModal", "uiAlertsService", "uiGridConstants", "$localStorage", "$confirm", "$q", "$filter"];
    function ctrlFn(participantSvc, participantGatewaySvc, $scope, validationService, $location, $uibModal, uiAlertsService, uiGridConstants, $localStorage, $confirm, $q, $filter) {
        var vm = this;
        uiAlertsService.alerts = [];
        vm.valSvc = validationService;
        vm.participantGateway = participantGatewaySvc;
        vm.participantService = participantSvc;
        vm.participantService.validationContext.activeForm = 'Tax';
        vm.taxWithholding = {};
        vm.taxWithholding.taxYear = new Date().getFullYear();
        vm.taxWithholding.taxItem = null;
        vm.taxWithholding.ytdAmount = 0;
        vm.taxWithholding.ytdAmountDisplay = '0';
        vm.taxWithholding.isoCode = '';
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.countryCurrencyOptions = {};
        vm.spinnerStatus = { active: false };

        // validation
        $scope.$watch('taxForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.participantService.validationContext.taxForm = value;

                //Force the field validation
                if (vm.participantService.validationContext.persistTabErrors) {
                    vm.valSvc.setFormDirty($scope.taxForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.valSvc.setFormDirty($scope.taxForm);
        });

        vm.initialize = function () {
            //set options
            setCountryCurrencyOptions();
        };

        vm.clearFn = function () {
            vm.taxWithholding = {};
            vm.taxWithholding.taxYear = new Date().getFullYear();
            vm.taxWithholding.taxItem = null;
            vm.taxWithholding.ytdAmount = 0;
            vm.taxWithholding.ytdAmountDisplay = null;
            vm.taxWithholding.isoCode = null;
        }


        vm.setTaxWithholding = function () {
            uiAlertsService.clearAlerts();
            if (vm.taxWithholding.taxItem == null) {
                uiAlertsService.createErrorAlert('Tax item required');
            }
            if (vm.taxWithholding.ytdAmount < 0 || angular.isUndefined(vm.taxWithholding.ytdAmount)) {
                uiAlertsService.createErrorAlert('Withholding must be 0 or greater');
            }
            vm.saveChangesFn(vm.taxWithholding);
        }

        vm.deleteTaxWithholding = function () {
            var promises = [];

            $confirm({
                text:
                    'Deleting a Tax Withhholding is permanent and cannot be undone. The Tax Withholding will be permanently deleted. Do you want to proceed?'
            },
                { size: 'sm' }).then(
                    function () {
                        let alert;
                        uiAlertsService.clearAlerts();
                        vm.spinnerStatus.active = true;

                        vm.selectedTaxWithholding.forEach(function (taxWithholdings) {
                            promises.push(vm.participantService.deleteTaxWithholding(taxWithholdings.taxItem.id, vm.participantService.equityHolderId, taxWithholdings.taxYear, taxWithholdings.ytdAmount));
                            vm.gridOptions.data.splice(vm.gridOptions.data.indexOf(taxWithholdings), 1);
                        });

                        $q.all(promises).then(function (results) {
                            var successfulCount = 0;
                            vm.spinnerStatus.active = false;

                            results.forEach(function (result) {
                                if (result.successful) successfulCount++;
                            });

                            if (successfulCount === vm.selectedTaxWithholding.length) {
                                alert.type = 'success';
                                alert.message = 'Deleted ' + successfulCount + ' tax withholding(s).';
                            } else {
                                alert.type = 'warning';
                                alert.message = 'Unable to delete all tax withholding(s).';
                            }
                            uiAlertsService.clearAlerts();
                            uiAlertsService.addNewAlert(alert);

                            vm.participantService.equityHolder.taxWithholdings = vm.gridOptions.data;

                            vm.selectedTaxWithholding = [];

                        },
                            function (err) {
                                uiAlertsService.clearAlerts(alert);
                                uiAlertsService.createErrorAlert(err);
                                vm.spinnerStatus.active = false;

                            });
                    });

        }

        vm.getTaxFilterOptions = function () {
            var opts = [];
            var shiftedoptions = vm.participantService.taxItemOptions;
            shiftedoptions.forEach(function (item) {
                var thing = { id: item, value: item.name, country: item.country };
                opts.push(thing);
            });
            return opts;
        }


        vm.gridOptions = {
            columnDefs: [
                { field: 'taxYear', displayName: 'Tax Year', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly, sort: { direction: uiGridConstants.DESC } },
                { field: 'taxItem', displayName: 'Tax Item', cellTemplate: '<div class="ui-grid-cell-contents">{{row.entity.taxItem.name}}</div>', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly, editableCellTemplate: 'ui-grid/dropdownEditor', editDropdownOptionsFunction: vm.getTaxFilterOptions },
                {
                    field: 'ytdAmount', displayName: 'YTD Amount', enableColumnMenu: false, cellClass: 'part-grid-align-number-left', headerCellClass: 'grid-align-left', enableCellEdit: vm.safeForReadOnly,
                    editableCellTemplate: `<div class="form-group">
              <form name="inputForm" class="ng-pristine ng-valid">
              <input type="text" ng-class="'colt' + col.uid" ui-grid-editor="" ng-model="row.entity['ytdAmount']" class="ng-pristine ng-untouched ng-valid ng-scope ng-not-empty coltuiGrid-0006" aria-invalid="false" style="font-size: 80%">
              </form><span style="font-size: 80%" readonly >{{row.entity.isoCode}}</span></div>`
                    , cellTemplate: `<div>{{row.entity.ytdAmount}} <span style="font-size: 80%">{{row.entity.isoCode}}</span></div>`,
                }
            ]
        }



        vm.formatDecimal = function () {
            var isocode = '';

            if (vm.countryCurrencyOptions && vm.taxWithholding.taxItem != null && vm.taxWithholding.taxItem.country) {
                var taxItemCountry = vm.taxWithholding.taxItem.country.toLowerCase();
                isocode = vm.countryCurrencyOptions[taxItemCountry];
            }

            if (vm.taxWithholding.ytdAmountDisplay) {
                if (vm.taxWithholding.ytdAmountDisplay.toString().includes('|')) {
                    vm.taxWithholding.ytdAmount = Number(vm.taxWithholding.ytdAmountDisplay.split('|')[0]).toFixed(2);
                }
                else {
                    vm.taxWithholding.ytdAmount = Number(vm.taxWithholding.ytdAmountDisplay).toFixed(2);
                }
                vm.taxWithholding.ytdAmountDisplay = $filter('currency')(vm.taxWithholding.ytdAmount, '', 2);
                vm.taxWithholding.ytdAmountDisplay = isocode ? vm.taxWithholding.ytdAmount + '|' + isocode : vm.taxWithholding.ytdAmount;
            }
        };


        // Save changes to a withholding
        vm.saveChangesFn = function (rowEntity, oldValue, colDef) {
            uiAlertsService.createSavingAlert();

            var savingItem = rowEntity;
            delete savingItem.$$hashKey;
            delete savingItem.taxItem.$$hashKey;
            //update call
            if (angular.isDefined(oldValue)) {
                var deletePromise;
                if (colDef.field === 'taxYear' && oldValue !== rowEntity.taxYear ) {
                    deletePromise = vm.participantService.deleteTaxWithholding(rowEntity.taxItem.id, vm.participantService.equityHolderId, oldValue, rowEntity.ytdAmount);
                }
                else if (colDef.field === 'taxItem' && oldValue.id !== rowEntity.taxItem.id) {
                    deletePromise = vm.participantService.deleteTaxWithholding(oldValue.id, vm.participantService.equityHolderId, rowEntity.taxYear, rowEntity.ytdAmount);
                }
                else if (colDef.field === 'ytdAmount' && oldValue !== rowEntity.ytdAmount) {
                    deletePromise = vm.participantService.deleteTaxWithholding(rowEntity.taxItem.id, vm.participantService.equityHolderId, rowEntity.taxYear, oldValue);
                }

                if (deletePromise) {
                    deletePromise.then(function () { });
                }
            }
            var savePromise = vm.participantService.saveTaxWithholding(savingItem);
            savePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();

                    // check for dupes, and if none add to the grid
                    var shouldAdd = true;
                    var taxItemCountry = rowEntity.taxItem.country.toLowerCase();
                    var isoCode = vm.countryCurrencyOptions[taxItemCountry];
                    rowEntity.isoCode = isoCode;
                    
                    for (var i = 0; i < vm.gridOptions.data.length; i++) {
                        if (angular.isDefined(oldValue))
                        {

                            if (colDef.field === 'taxYear') {
                                if (vm.gridOptions.data[i].ytdAmount === rowEntity.ytdAmount &&
                                    vm.gridOptions.data[i].taxItem.id === rowEntity.taxItem.id) {
                                    vm.gridOptions.data[i].taxYear = rowEntity.taxYear;
                                    shouldAdd = false;
                                }
                            }
                            else if (colDef.field === 'taxItem') {
                                if (vm.gridOptions.data[i].taxYear === rowEntity.taxYear &&
                                    vm.gridOptions.data[i].ytdAmount === rowEntity.ytdAmount) {
                                    vm.gridOptions.data[i].isoCode = isoCode;
                                    vm.gridOptions.data[i].taxItem = rowEntity.taxItem;
                                    shouldAdd = false;
                                }
                            }
                            else if (colDef.field === 'ytdAmount') {
                                if (vm.gridOptions.data[i].taxYear === rowEntity.taxYear &&
                                    vm.gridOptions.data[i].taxItem.id === rowEntity.taxItem.id) {
                                    vm.gridOptions.data[i].isoCode = isoCode;
                                    vm.gridOptions.data[i].ytdAmount = rowEntity.ytdAmount;
                                    shouldAdd = false;
                                }
                            }
                        }
                        else
                        {
                            if (vm.gridOptions.data[i].taxYear === rowEntity.taxYear &&
                                vm.gridOptions.data[i].taxItem.id === rowEntity.taxItem.id) {
                                shouldAdd = false;
                                vm.gridOptions.data[i].ytdAmount = rowEntity.ytdAmount;
                            }
                        }
                    }
                  
                }

                vm.clearFn();

                if (shouldAdd) {
                    vm.gridOptions.data.push(rowEntity);
                }
            }).catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
            });
        }

        vm.onTaxItemUpdate = function () {
            vm.formatDecimal();
        };

        function setCountryCurrencyOptions() {
            if (vm.countryCurrencyOptions.length == undefined) {

                var isocodePromise = vm.participantService.getOptions();
                vm.spinnerStatus.active = true;
                isocodePromise.then(function (result) {
                    if (result.countryCurrency) {
                        uiAlertsService.clearAlerts();
                        vm.countryCurrencyOptions = result.countryCurrency;
                        // Get Data
                        if (angular.isDefined(vm.participantService.equityHolder.taxWithholdings) && vm.participantService.equityHolder.taxWithholdings.length > 0) {
                            vm.gridOptions.data = formatData(vm.participantService.equityHolder.taxWithholdings);
                            vm.spinnerStatus.active = false;
                        } else {
                            var dataPromise = vm.participantService.getTaxWithholdingHistory(vm.participantService.equityHolderId);
                            dataPromise.then(function (data) {
                                vm.gridOptions.data = formatData(data.data);
                                vm.spinnerStatus.active = false;
                            });
                        }
                    }
                    else { vm.spinnerStatus.active = false; }
                    vm.clearFn();

                })
                    .catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                        vm.spinnerStatus.active = false;
                    });
            }
        }

        // Function to format data to append YTD amount with iso code
        function formatData(data) {

            var countryCurrency = vm.countryCurrencyOptions;
            data.forEach(function (item) {
                var taxItemCountry = item.taxItem.country.toLowerCase();
                var isoCode = countryCurrency[taxItemCountry];
                item.isoCode = isoCode;
                item.ytdAmount = item.ytdAmount.toFixed(2);
            });

            return data;
        }
    };
})();