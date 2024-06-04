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
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.spinnerStatus = { active: false };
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
                            results.forEach(function (result) {
                                if (result.successful) successfulCount++;
                            });

                            uiAlertsService.clearAlerts();
                            if (successfulCount === vm.selectedTaxWithholding.length) {
                                uiAlertsService.success('Deleted ' + successfulCount + ' tax withholding(s).');
                            } else {
                                uiAlertsService.warning('Unable to delete all tax withholding(s).');
                            }
                            vm.selectedTaxWithholding = [];
                        },
                            function (err) {
                                uiAlertsService.clearAlerts();
                                uiAlertsService.createErrorAlert(err);
                                vm.spinnerStatus.active = false;

                            });
                    });

        }

        vm.getTaxFilterOptions = function () {
            return vm.participantService.taxItemOptions.map(item => { return { id: item, value: item.name, isoCurrencyCode: item.isoCurrencyCode }; });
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
                    displayName: 'YTD Amount',
                    cellFilter: 'customCurrency:2',
                    /*cellFilter: 'customCurrency:2 | suffix : row.entity.taxItem.isoCurrencyCode',*/
                    enableColumnMenu: false,
                    type: 'number',
                    headerCellClass: 'part-grid-align-number-right',
                    cellClass: 'part-grid-align-number-right',
                    enableCellEdit: vm.safeForReadOnly
                }
            ],

            onRegisterApi: function (gridApi) {
                gridApi.edit.on.beginCellEdit(null, function (rowEntity, colDef) {
                    if (colDef.field === 'ytdAmount') {
                        // Set the initial value for the cell being edited
                        gridApi.edit.raise.endCellEdit(rowEntity, colDef, rowEntity.ytdAmount);
                    }
                });
            }
        };


        // Save changes to a withholding
        vm.saveChangesFn = function (rowEntity, oldValue, colDef) {

            uiAlertsService.createSavingAlert();
            let savingItem = angular.copy(rowEntity);
            var savePromise = vm.validateAddUpdate(rowEntity, oldValue, colDef, savingItem);
            if (angular.isUndefined(savePromise)) return;
            savePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();

                    // check for dupes, and if none add to the grid
                    var shouldAdd = true;
                    if (rowEntity.taxItem.isoCurrencyCode) {
                        rowEntity.taxItem.isoCurrencyCode = rowEntity.taxItem.isoCurrencyCode.toUpperCase();
                    }

                    rowEntity.ytdAmount = Number(rowEntity.ytdAmount).toFixed(2);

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
                                    if (rowEntity.taxItem.isoCurrencyCode) {
                                        vm.gridOptions.data[i].isoCurrencyCode = rowEntity.taxItem.isoCurrencyCode;
                                    }
                                    vm.gridOptions.data[i].taxItem = rowEntity.taxItem;
                                    shouldAdd = false;
                                }
                            }
                            else if (colDef.field === 'ytdAmount') {
                                if (vm.gridOptions.data[i].taxYear === rowEntity.taxYear &&
                                    vm.gridOptions.data[i].taxItem.id === rowEntity.taxItem.id) {
                                    if (rowEntity.taxItem.isoCurrencyCode) {
                                        vm.gridOptions.data[i].isoCurrencyCode = rowEntity.taxItem.isoCurrencyCode;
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

        vm.validateAddUpdate = function (rowEntity, oldValue, colDef, savingItem) {
            if (!angular.isDefined(oldValue) || colDef.field === 'ytdAmount') {
                // No need to proceed if oldValue is not defined or the field is 'ytdAmount'
                return vm.participantService.saveTaxWithholding(savingItem, null, null);
            }

            let taxItem = vm.gridOptions.data.filter(item =>
                item.taxYear == savingItem.taxYear &&
                item.taxItem.id == savingItem.taxItem.id);

            //check for duplicate entry
            if (taxItem.length > 1)
            {
                const duplicateItemIndex = vm.gridOptions.data.findIndex(item =>
                    item.taxYear === rowEntity.taxYear &&
                    item.taxItem.id === rowEntity.taxItem.id &&
                    item.ytdAmount === rowEntity.ytdAmount);

                // Revert the changes in case of a duplicate entry
                if (colDef.field === 'taxYear') {
                    vm.gridOptions.data[duplicateItemIndex].taxYear = oldValue;
                } else if (colDef.field === 'taxItem') {
                    vm.gridOptions.data[duplicateItemIndex].taxItem = oldValue;
                }
                // Display error message 
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert('Tax withholding with the same year and the same tax item is already present in the grid');
                return;
            }

            // No duplicate entry, proceed to create api promise based on the column field
            switch (colDef.field) {
                case 'taxYear':
                    return vm.participantService.saveTaxWithholding(savingItem, colDef.field, oldValue);

                case 'taxItem':
                    return vm.participantService.saveTaxWithholding(savingItem, colDef.field, oldValue.id);

                default:
                    // User clicked and tabbed out on dropdown, clear alerts
                    uiAlertsService.clearAlerts();
                    return;
            }
        };


        // Get Data
        if (angular.isDefined(vm.participantService.equityHolder.taxWithholdings) && vm.participantService.equityHolder.taxWithholdings.length > 0) {
            vm.gridOptions.data = vm.participantService.equityHolder.taxWithholdings;
            vm.spinnerStatus.active = false;
        } else {
            var dataPromise = vm.participantService.getTaxWithholdingHistory(vm.participantService.equityHolderId);
            dataPromise.then(function (data) {
                vm.gridOptions.data = data.data;
            });
            dataPromise.finally(function () {
                vm.spinnerStatus.active = false;
            });
        }

        vm.formatDecimal = function () {
            if (angular.isNumber(vm.taxWithholding.ytdAmount) && Number(vm.taxWithholding.ytdAmount) >= 0) {
                vm.taxWithholding.ytdAmount = vm.taxWithholding.ytdAmount.toFixed(2);
            }
            else {
                vm.taxWithholding.ytdAmount = null;
            }
        }
    };
})();