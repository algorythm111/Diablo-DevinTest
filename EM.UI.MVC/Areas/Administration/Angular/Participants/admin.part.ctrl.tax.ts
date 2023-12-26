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
        vm.taxWithholding.isoCurrencyCode = '';
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.spinnerStatus = { active: false };
        vm.isMultiCurrencyEnabled = vm.participantService.getIsMulticurrencyEnabled();
        vm.selectedTaxWithholding = [];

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

        vm.clearFn = function () {
            vm.taxWithholding = {};
            vm.taxWithholding.taxYear = new Date().getFullYear();
            vm.taxWithholding.taxItem = null;
            vm.taxWithholding.ytdAmount = 0;
            vm.taxWithholding.isoCurrencyCode = null;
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
                        var alert;
                        uiAlertsService.clearAlerts();
                        vm.spinnerStatus.active = true;

                        vm.selectedTaxWithholding.forEach(function (taxWithholdings) {
                            promises.push(vm.participantService.deleteTaxWithholding(taxWithholdings.taxItem.id, vm.participantService.equityHolderId, taxWithholdings.taxYear, taxWithholdings.ytdAmount));
                            vm.gridOptions.data.splice(vm.gridOptions.data.indexOf(taxWithholdings), 1);
                        });

                        $q.all(promises).then(function (results) {
                            var successfulCount = 0;
                            vm.spinnerStatus.active = false;
                            vm.participantService.equityHolder.taxWithholdings = vm.gridOptions.data;
                            vm.selectedTaxWithholding = [];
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
                var thing = { id: item, value: item.name, isoCurrencyCode: item.isoCurrencyCode };
                opts.push(thing);
            });
            return opts;
        }


        vm.gridOptions = {
            columnDefs: [
                {
                    field: 'taxYear',
                    displayName: 'Tax Year',
                    enableColumnMenu: false,
                    enableCellEdit: vm.safeForReadOnly,
                    sort: { direction: uiGridConstants.DESC }
                },
                {
                    field: 'taxItem',
                    displayName: 'Tax Item',
                    cellTemplate: '<div class="ui-grid-cell-contents">{{row.entity.taxItem.name}}</div>',
                    enableColumnMenu: false,
                    enableCellEdit: vm.safeForReadOnly,
                    editableCellTemplate: 'ui-grid/dropdownEditor',
                    editDropdownOptionsFunction: vm.getTaxFilterOptions
                },
                {
                    field: 'ytdAmount',
                    displayName: 'YTD AMOUNT',
                    cellFilter: 'customCurrency | suffix : row.entity.taxItem.isoCurrencyCode', 
                    enableColumnMenu: false,
                    type: 'number',
                    cellClass: 'part-grid-align-number-right',
                    enableCellEdit: vm.safeForReadOnly
                }
            ]
        };




        vm.formatDecimal = function () {
            if (angular.isNumber(vm.taxWithholding.ytdAmount)) {
                vm.taxWithholding.ytdAmount = vm.taxWithholding.ytdAmount.toFixed(2);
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
                if (colDef.field === 'taxYear' && oldValue !== rowEntity.taxYear) {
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
                    if (vm.isMultiCurrencyEnabled) {
                        var isoCurrencyCode = rowEntity.taxItem.isoCurrencyCode.toUpperCase();
                        rowEntity.isoCurrencyCode = isoCurrencyCode;
                    }
             

                    for (var i = 0; i < vm.gridOptions.data.length; i++) {
                        if (angular.isDefined(oldValue)) {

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
                                    if (vm.isMultiCurrencyEnabled) {
                                        vm.gridOptions.data[i].isoCurrencyCode = isoCurrencyCode;
                                    }
                                    vm.gridOptions.data[i].taxItem = rowEntity.taxItem;
                                    shouldAdd = false;
                                }
                            }
                            else if (colDef.field === 'ytdAmount') {
                                if (vm.gridOptions.data[i].taxYear === rowEntity.taxYear &&
                                    vm.gridOptions.data[i].taxItem.id === rowEntity.taxItem.id) {
                                    if (vm.isMultiCurrencyEnabled) {
                                        vm.gridOptions.data[i].isoCurrencyCode = isoCurrencyCode;
                                    }
                                    vm.gridOptions.data[i].ytdAmount = rowEntity.ytdAmount;
                                    shouldAdd = false;
                                }
                            }
                        }
                        else {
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
                vm.participantService.equityHolder.taxWithholdings = vm.gridOptions.data;
            }).catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
        }

        vm.onTaxItemUpdate = function () {
            vm.formatDecimal();
        };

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

        // Function to format data to append YTD amount with iso code
        function formatData(data) {
            data.forEach(function (item) {
                if (vm.isMultiCurrencyEnabled) {
                    item.isoCurrencyCode = item.taxItem.isoCurrencyCode.toUpperCase();
                }
                item.ytdAmount = item.ytdAmount.toFixed(2);
            });

            return data;
        }
    };
})();