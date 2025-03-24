(function () {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctVolatilityRatesController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "uiAlertsService", "accountingGatewaySvc", "$q", "$uibModal", "$scope", "validationService", "$confirm", "deleteService", "$localStorage", "$timeout", "uiGridConstants"];

    function controllerFn(accountingSvc, uiAlertsService, accountingGatewaySvc, $q, $uibModal, $scope, validationService, $confirm, deleteService, $localStorage, $timeout, uiGridConstants) {

        $scope.forms = {};

        var vm = this;
        vm.volatilityRate = {};
        vm.volatilityRate.accountingStandard = "FAS";
        vm.volatilityRate.expectedTerm = null;
        vm.selectedVolatilities = [];
        vm.isInitialized = false;
        vm.enableStatisticalVolatality = $localStorage.userProfileLocal.enableStatisticalVolatality;
        vm.fasOrIrsfExpenseRewrite = $localStorage.userProfileLocal.fasOrIrsfExpenseRewrite;

        function gettingAccountingOptions() {
            vm.isInitialized = false;

            var accountingOptionsPromise = accountingGatewaySvc.getAccountingOptions();

            accountingOptionsPromise.then(function (data) {

                vm.accountingOptions = accountingSvc.massageOptionsData(data);
                if (angular.isDefined(vm.accountingOptions.securities) && vm.accountingOptions.securities.length === 1) {
                    vm.volatilityRate.securityId = vm.accountingOptions.securities[0].id;
                }
            });
            accountingOptionsPromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            accountingOptionsPromise.finally(function () {
                vm.isInitialized = true;
            });
        }

        gettingAccountingOptions();

        vm.getSecurities = function () {
            return vm.accountingOptions.securities;
        }

        vm.getExpectedLives = function () {
            var expectedTerms = [
                {
                    id: null,
                    value: "--ALL--"
                }
            ];
            expectedTerms = expectedTerms.concat(vm.accountingOptions.expectedTerms);
            return expectedTerms;
        };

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
        vm.gridScope = null;
        vm.gridOptions = {
            columnDefs: [
                {
                    field: 'effectiveDate',
                    displayName: 'Effective Date',
                    filterCellFiltered: true,
                    enableColumnMenu: false,
                    cellFilter: 'date:"MM/dd/yyyy"',
                    enableCellEdit: vm.safeForReadOnly,
                    type: 'date',
                    cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div>" +
                            "<form name=\"inputForm\">" +
                            "<date-picker-inline-edit input-id=\"effectiveDate\" input-name=\"effectiveDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                            "</form>" +
                            "</div>",
                    sort: {
                        direction: uiGridConstants.DESC,
                        priority: 0
                    }
                },
                {
                    field: 'expectedTerm',
                    displayName: 'Expected Term',
                    enableColumnMenu: false,
                    enableCellEdit: vm.safeForReadOnly,
                    editableCellTemplate: 'ui-grid/dropdownEditor',
                    editDropdownOptionsFunction: vm.getExpectedLives,
                    filter: { type: 'select' }
                },
                {
                    field: 'securityName',
                    displayName: 'Security',
                    enableColumnMenu: false,
                    enableCellEdit: vm.safeForReadOnly,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.securityId\" ng-change=\"MODEL_COL_FIELD=row.entity.securityId.value\" " +
                        "ng-options=\"field as field.value CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    editDropdownOptionsFunction: vm.getSecurities,
                    filter: { type: 'select' },
                    minWidth: 500
                },
                {
                    field: 'rate',
                    displayName: 'Volatility Percentage',
                    enableColumnMenu: false,
                    enableCellEdit: vm.safeForReadOnly,
                    cellClass: 'grid-align-number-right',
                    headerCellClass: 'grid-align-number-right-header',
                    type: "number"
                }
            ]
        };

        if (vm.fasOrIrsfExpenseRewrite) {
            vm.gridOptions.columnDefs.push({
                field: 'accountingStandard',
                displayName: 'Accounting Standard',
                enableColumnMenu: false,
                enableCellEdit: vm.safeForReadOnly,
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

        if(vm.enableStatisticalVolatality) {
            vm.gridOptions.columnDefs.push({
                    field: 'statisticalVolatilityRate',
                    displayName: 'Statistical Volatility Percentage',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    cellClass: 'grid-align-number-right',
                    headerCellClass: 'grid-align-number-right-header',
                    type: "number"
                })
        }



        vm.openCalculationModal = function () {
            var activeForm = $scope.forms.volatilityRateForm;

            if (!vm.volatilityRate.effectiveDate || !vm.volatilityRate.securityId) {
                validationService.setFieldDirty(activeForm.effectiveDate);
                validationService.setFieldDirty(activeForm.security);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("Effective date and security are required.");
                return;
            }

            var modalInstance = $uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/Accounting/settings.accounting.tmpl.statisticalVolatilityCalculation.html",
                controller: "settingsAcctStatVolatilityCalcController",
                controllerAs: 'ctrl',
                size: 'lg',
                resolve: {
                    securityId: function () {
                        return vm.volatilityRate.securityId;
                    },
                    asOfDate: function () {
                        return vm.volatilityRate.effectiveDate;
                    }
                }
            });
            modalInstance.result.then(function (result) {
                vm.volatilityRate.statisticalVolatilityRate = angular.isDefined(result.calculatedValue) && (result.calculatedValue * 100).toFixed(4);
                vm.volatilityRate.rate = vm.volatilityRate.statisticalVolatilityRate;
            });
        }

        vm.reloadData = function () {
            var reloadDataPromise = accountingSvc.getVolatilityRatesPromise();
            reloadDataPromise.then(function (data) {
                vm.isInitialized = true;
                data.forEach(function (item) {
                    item.effectiveDate = new Date(item.effectiveDate);
                    if (!item.expectedTerm) {
                        item.expectedTerm = "--ALL--";
                    }
                });
                vm.gridOptions.data = data;
            });
        }

        // Get data
        var dataPromise = accountingSvc.getVolatilityRatesPromise();
        dataPromise.then(function (data) {
            vm.isInitialized = true;
            data.forEach(function (item) {
                item.effectiveDate = new Date(item.effectiveDate);
                if (!item.expectedTerm) {
                    item.expectedTerm = "--ALL--";
                }
            });
            vm.gridOptions.data = data;
            if (vm.gridScope) {
                vm.gridScope.gridApi.core.refresh();
            }
        });

        dataPromise.finally(function () {
            vm.isInitialized = true;
        });

        // Create 
        vm.createVolatilityRate = function () {

            vm.isInitialized = false;
            var activeForm = $scope.forms.volatilityRateForm;

            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();

            if (activeForm.$invalid) {

                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                vm.isInitialized = true;
            }
            else {

                if (vm.volatilityRate.expectedTerm === null) {
                    vm.volatilityRate.allExpectedTerms = true;
                } else {
                    vm.volatilityRate.allExpectedTerms = false;
                }

                var createPromise = accountingSvc.createVolatilityRatesPromise(vm.volatilityRate);
                createPromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        vm.reloadData();
                        vm.isInitialized = true;
                        //reset controls
                        vm.volatilityRate = {};
                        vm.volatilityRate.expectedTerm = null;
                        vm.volatilityRate.effectiveDate = null;
                        if (angular.isDefined(vm.accountingOptions.securities) && vm.accountingOptions.securities.length === 1) {
                            vm.volatilityRate.securityId = vm.accountingOptions.securities[0].id;
                        }
                        vm.volatilityRate.rate =  null;
                        vm.volatilityRate.statisticalVolatilityRate = null;
                        vm.volatilityRate.accountingStandard = "FAS";
                    }
                });
                createPromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });

                createPromise.finally(function () {
                    activeForm.$setPristine();
                    vm.isInitialized = true;
                });
            }
        }

        // Update
        vm.saveChangesFn = function (rowEntity, oldValue, colDef) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            // Only when we're changing the column will we have an object as the value. Otherwise, we shall have the Id
            if (colDef.name === "securityName") {
                rowEntity.securityId = rowEntity.securityId.id;
            }

            var volatilityRate = {
                id: rowEntity.id,
                effectiveDate: rowEntity.effectiveDate,
                expectedTerm: rowEntity.expectedTerm === "--ALL--" ? null : rowEntity.expectedTerm,
                securityId: rowEntity.securityId,
                rate: rowEntity.rate,
                statisticalVolatilityRate: rowEntity.statisticalVolatilityRate,
                allExpectedTerms: (rowEntity.expectedTerm === "--ALL--" || rowEntity.expectedTerm == null) ? true : false,
                accountingStandard: rowEntity.accountingStandard
            }

            var savePromise = accountingSvc.updateVolatilityRatesPromise(volatilityRate);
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
            });
        }

        // Delete
        vm.deleteSelected = function () {
            deleteService.confirmAndDelete(
                'Deleting the volatility rate cannot be reversed. Continue?',
                'sm',
                vm.selectedVolatilities,
                'volatility rates',
                vm,
                vm.isInitialized,
                uiAlertsService,
                accountingSvc.deleteVolatilityRatesPromise,
                null,
                function () {
                    vm.selectedVolatilities = [];
                }
            );
        }

        $scope.$on('refreshVolatilityRates',
            function () {
                gettingAccountingOptions();
            });
    }
})();
