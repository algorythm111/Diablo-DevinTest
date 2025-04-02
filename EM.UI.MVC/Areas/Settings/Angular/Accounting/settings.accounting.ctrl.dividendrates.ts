(function () {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctDividendRatesController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "accountingGatewaySvc", "uiAlertsService", "$q", "$scope", "validationService", "$confirm", "deleteService", "$localStorage"];

    function controllerFn(accountingSvc, accountingGatewaySvc, uiAlertsService, $q, $scope, validationService, $confirm, deleteService, $localStorage) {

        $scope.forms = {};

        var vm = this;
        vm.dividendRate = {};
        vm.dividendRate.accountingStandard = "FAS";
        vm.addingNew = false;
        vm.selectedDividends = [];
        vm.fasOrIrsfExpenseRewrite = $localStorage.userProfileLocal.fasOrIrsfExpenseRewrite;

        var accountingOptionsPromise = accountingGatewaySvc.getAccountingOptions();
        accountingOptionsPromise.then(function (data) {
            vm.accountingOptions = accountingSvc.massageOptionsData(data);
        });

        vm.getSecurities = function () {
            return vm.accountingOptions.securities;
        }

        vm.getAccountingStandardGroupOptions = function () {
            return [                
                {
                    id: "FAS",
                    value: "FAS"
                },
                {
                    id: "IFRS",
                    value: "IFRS"
                }
            ];
        };

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2 && !accountingSvc.accessRestrictionConfigurations.readonlyGroups.includes(AccessRestrictionGroupComponents.AccountingValuationAssumptions);

        vm.isInitialized = false;
        vm.gridOptions = {
            columnDefs: [
                {
                    field: 'asOfDate', displayName: 'Effective Date', enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, enableCellEdit: vm.safeForReadOnly, type: 'date', cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"asOfDate\" input-name=\"asOfDate\" date-model=\"MODEL_COL_FIELD\" no-button=\"true\"></date-picker-inline-edit>" +
                        "</form></div>"
                },
                {
                    field: 'securityName', displayName: 'Security', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly,
                    editDropdownOptionsFunction: vm.getSecurities,
                    editableCellTemplate: "<div>" +
                                            "<form name=\"inputForm\">" +
                                                "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.securityId\" ng-change=\"MODEL_COL_FIELD=row.entity.securityId.value\" " +
                                                    "ng-options=\"field as field.value CUSTOM_FILTERS " +
                                                    "for field in editDropdownOptionsArray\">" +
                                                "</select>" +
                                            "</form>" +
                                        "</div>"
                    , filter: { type: 'select' }
                },
                { field: 'rate', displayName: 'Dividend Yield', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly },
                { field: 'originalSecurityId', displayName: '', visible: false }
            ]
        }

        if (vm.fasOrIrsfExpenseRewrite) {
            vm.gridOptions.columnDefs.push({
                field: 'accountingStandard',
                displayName: 'Accounting Standard',
                enableColumnMenu: false,
                enableCellEdit: true,
                editableCellTemplate: "<div>" +
                    "<form name=\"inputForm\">" +
                    "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"MODEL_COL_FIELD\" " +
                    "ng-options=\"field.value as field.value CUSTOM_FILTERS " +
                    "for field in editDropdownOptionsArray\">" +
                    "</select>" +
                    "</form>" +
                    "</div>",
                editDropdownOptionsFunction: vm.getAccountingStandardGroupOptions,
                filter: { type: 'select' }
            });
        }

        vm.reloadData = function () {
            var dataPromise = accountingSvc.getDividendRatesListPromise();
            dataPromise.then(function (data) {
                vm.isInitialized = true;
                data.forEach(function (item) {
                    item.asOfDate = new Date(item.asOfDate);
                    item.originalSecurityId = item.securityId;
                });
                vm.gridOptions.data = data;
            });
        }

        // Get data
        var dataPromise = accountingSvc.getDividendRatesListPromise();
        dataPromise.then(function (data) {
            vm.isInitialized = true;
            console.log(data);
            data.forEach(function (item) {
                item.asOfDate = new Date(item.asOfDate);
                item.originalSecurityId = item.securityId;
            });
            vm.gridOptions.data = data;
        });

        // Create 
        vm.createDividendRate = function () {
            vm.addingNew = true;
            vm.isInitialized = false;
            var activeForm = $scope.forms.dividendRatesForm;

            if (activeForm.$invalid) {

                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                if (vm.dividendRate.rate == undefined) {
	                uiAlertsService.createErrorAlert("Rate cannot be less than zero.");
                } else {
	                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                }
                vm.isInitialized = true;
            }
            else {

                var createPromise = accountingSvc.createDividendRatePromise(vm.dividendRate);
                createPromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        vm.dividendRate.id = result.createdIds[0];
                        vm.reloadData();
                        vm.isInitialized = true;
                    }
                });
                createPromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });

                createPromise.finally(function () {
                    vm.addingNew = false;
                    activeForm.$setPristine();
                    vm.isInitialized = true;
                });
            }
        }

        // Update
        vm.saveChangesFn = function (rowEntity, oldValue, colDef) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            console.log(rowEntity);
            var deletePromise;
            if (colDef.field === 'securityName') {
                rowEntity.securityId = rowEntity.securityId.id;
                deletePromise = accountingSvc.deleteDividendRatePromise(rowEntity.originalSecurityId, rowEntity.asOfDate, rowEntity.accountingStandard);
            }
            if (colDef.field === 'asOfDate') {
                deletePromise = accountingSvc.deleteDividendRatePromise(rowEntity.securityId, oldValue, rowEntity.accountingStandard);
            }
            if (colDef.field === 'accountingStandard') {
                deletePromise = accountingSvc.deleteDividendRatePromise(rowEntity.securityId, rowEntity.asOfDate, oldValue);
            }
            if (deletePromise) {
                deletePromise.then(function () { });
            }
            var dividendRate = {
                securityId: rowEntity.securityId,
                asOfDate: rowEntity.asOfDate,
                rate: rowEntity.rate,
                accountingStandard: rowEntity.accountingStandard
            }
            var savePromise = accountingSvc.updateDividendRatePromise(dividendRate);
            savePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
            savePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            savePromise.finally(function () {
                vm.reloadData();
                vm.isInitialized = true;
            });            
        }

        // Delete
        vm.deleteSelected = function () {
            var success = deleteService.confirmAndDelete(
                'Deleting the selected dividend rates cannot be reversed. Continue?',
                'sm',
                vm.selectedDividends,
                'dividend rates',
                vm,
                vm.isInitialized,
                uiAlertsService,
                accountingSvc.deleteDividendRatePromise,
                ['securityId', 'asOfDate', 'accountingStandard'],
                function (res) {
                    vm.selectedDividends = [];
                }
                );
        }
    }

})();