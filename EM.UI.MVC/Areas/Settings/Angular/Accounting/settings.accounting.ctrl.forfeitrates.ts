(function () {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctForfeitRatesController', controllerFn);

    controllerFn.$inject = ["$scope", "accountingSvc", "uiAlertsService", "accountingGatewaySvc", "$q", "validationService", "deleteService", "$localStorage"];

    function controllerFn($scope, accountingSvc, uiAlertsService, accountingGatewaySvc, $q, validationService, deleteService, $localStorage) {
        var vm = this;
        vm.addingNew = false;
        accountingSvc.isInitialized.initialized = false;
        uiAlertsService.alerts = [];
        vm.selectedRates = [];
        vm.forfeitureRate = { forfeitureMethod: 'Blank' };
        vm.accountingOptions = [];
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2 && !accountingSvc.accessRestrictionConfigurations.readonlyGroups.includes(AccessRestrictionGroupComponents.AccountingEstimatedForfeitures);

        vm.isPerformanceHybridEnabled = $localStorage.userProfileLocal.enabledHybridModel;
        vm.forfeitureMethods = {
            'Blank': "",
            'Hyperbolic': "Hyperbolic (Grant level)",
            'HyperbolicByTranche': "Hyperbolic by Tranche",
            'StaticCompounded': "Static compounded (Annualized)",
            'FlatEstimated': "Flat Estimated",
            'Actual': "Actual"
        };
        vm.forfeitureMethodsReverse = Object.fromEntries(Object.entries(vm.forfeitureMethods)
            .map(([key, value]) => [value, key])
        );
        vm.getForfeitureMethods = function () {
            const forfeitureMethodForEditDropdown = Object.keys(vm.forfeitureMethods)
                .map(key => ({ value: vm.forfeitureMethods[key], Id: key }));
            return forfeitureMethodForEditDropdown;
        }
        vm.getVestingPeriodOptions = function () {
            var vestingPeriods = [
                {
                    Id: null,
                    value: '--ALL--'
                }
            ];
            vestingPeriods = vestingPeriods.concat(vm.accountingOptions.vestingPeriods);
            return vestingPeriods;
        }
        vm.getExperienceGroupOptions = function () {
            var experienceGroups = [
                {
                    Id: null,
                    value: '--ALL--'
                }
            ];
            experienceGroups = experienceGroups.concat(vm.accountingOptions.experienceGroups);
            return experienceGroups;
        }
        vm.getAwardTypeOptions = function () {
            var awardTypes = [
                {
                    Id: null,
                    value: '--ALL--'
                }
            ];
            awardTypes = awardTypes.concat(vm.accountingOptions.awardTypes);
            return awardTypes;
        }
        vm.gridOptions = {
            columnDefs: [
                {
                    field: 'experienceGroup',
                    displayName: 'Experience Group',
                    enableColumnMenu: false,
                    enableCellEdit: vm.safeForReadOnly,
                    editDropdownOptionsFunction: vm.getExperienceGroupOptions,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"MODEL_COL_FIELD\" " +
                        "ng-options=\"field.value as field.value CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    filter: { type: 'select' }
                },
                {
                    field: 'asOfDate',
                    displayName: 'Effective Date',
                    enableColumnMenu: false,
                    cellFilter: 'date:"MM/dd/yyyy"',
                    filterCellFiltered: true,
                    type: 'date',
                    enableCellEdit: vm.safeForReadOnly,
                    cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"asOfDate\" input-name=\"asOfDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                        "</form>" +
                        "</div>"
                },
                {
                    field: 'vestingPeriod',
                    displayName: 'Vesting Period',
                    enableColumnMenu: false,
                    enableCellEdit: vm.safeForReadOnly,
                    editableCellTemplate: 'ui-grid/dropdownEditor',
                    editDropdownOptionsFunction: vm.getVestingPeriodOptions,
                    filter: { type: 'select' }
                },
                {
                    field: 'awardType',
                    displayName: 'Award Type',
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
                    editDropdownOptionsFunction: vm.getAwardTypeOptions,
                    filter: { type: 'select' }
                },
                {
                    field: 'forfeitureExperiencePercentage',
                    displayName: 'Forfeiture Rate',
                    enableColumnMenu: false,
                    enableCellEdit: vm.safeForReadOnly,
                    type: 'number'
                },
                {
                    field: 'forfeitureMethod',
                    displayName: 'Forfeiture Method',
                    enableColumnMenu: false,
                    visible: vm.isPerformanceHybridEnabled,
                    filter: { type: 'select' },
                    enableCellEdit: vm.safeForReadOnly,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"MODEL_COL_FIELD\" " +
                        "ng-options=\"field.value as field.value CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    editDropdownOptionsFunction: vm.getForfeitureMethods,
                }
            ]
        };

        vm.getKey = function (item) {
            return Object.keys(item)[0];
        }

        //Add new
        vm.createForfeitureRate = function () {
            vm.addingNew = true;
            accountingSvc.isInitialized.initialized = false;

            var activeForm = $scope.forfeitureRateForm;
            if (activeForm.$invalid) {

                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                accountingSvc.isInitialized.initialized = true;
                vm.addingNew = false;
            }
            else {

                var forfeitureRate = {
                    experienceGroup: vm.forfeitureRate.experienceGroup ? vm.forfeitureRate.experienceGroup : null,
                    asOfDate: vm.forfeitureRate.asOfDate,
                    vestingPeriod: vm.forfeitureRate.vestingPeriod ? vm.forfeitureRate.vestingPeriod.value : null,
                    awardType: vm.forfeitureRate.awardType ? vm.forfeitureRate.awardType.value : null,
                    forfeitureExperiencePercentage: vm.forfeitureRate.forfeitureExperiencePercentage,
                    forfeitureMethod: vm.forfeitureRate.forfeitureMethod
                }
                var createPromise = accountingSvc.createEstimatedForfeitureRate(forfeitureRate);
                createPromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        vm.forfeitureRate.id = result.createdIds[0];
                        vm.reloadData();
                        accountingSvc.isInitialized.initialized = true;
                        vm.forfeitureRate = { forfeitureMethod: 'Blank' };
                    }
                });
                createPromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });

                createPromise.finally(function () {
                    vm.addingNew = false;
                    $scope.forfeitureRateForm.$setPristine();
                    accountingSvc.isInitialized.initialized = true;
                });
            }
        }

        // Update
        vm.saveChangesFn = function (rowEntity) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            var taxEntity = {
                id: rowEntity.id,
                companyId: rowEntity.companyId,
                experienceGroup: rowEntity.experienceGroup === "--ALL--" ? null : rowEntity.experienceGroup,
                vestingPeriod: rowEntity.vestingPeriod === "--ALL--" ? null : rowEntity.vestingPeriod,
                awardType: rowEntity.awardType === "--ALL--" ? null : rowEntity.awardType,
                asOfDate: rowEntity.asOfDate,
                forfeitureExperiencePercentage: rowEntity.forfeitureExperiencePercentage,
                forfeitureMethod: vm.forfeitureMethodsReverse[rowEntity.forfeitureMethod]
            }
            var savePromise = accountingSvc.updateEstimatedForfeitureRate(taxEntity);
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
                'Deleting an Estimated Forfeiture Rate value is permanent and cannot be undone. The Rate will no longer be available for expense calculations. Continue?',
                'sm',
                vm.selectedRates,
                'forfeiture rates',
                vm,
                vm.isInitialized,
                uiAlertsService,
                accountingSvc.deleteEstimatedForfeitureRate,
                null,
                function () {
                    vm.selectedRates = [];
                }
            );
        }

        var accountingOptionsPromise = accountingGatewaySvc.getAccountingOptions();
        accountingOptionsPromise.then(function (data) {
            vm.accountingOptions = accountingSvc.massageOptionsData(data);
        });

        function formatDataToShow(data) {
            data.forEach(function (item) {
                item.asOfDate = new Date(item.asOfDate);
                if (!item.vestingPeriod || item.vestingPeriod === null) {
                    item.vestingPeriod = '--ALL--';
                }
                if (!item.experienceGroup || item.experienceGroup === null) {
                    item.experienceGroup = '--ALL--';
                }
                if (!item.awardType || item.awardType === null) {
                    item.awardType = '--ALL--';
                }
                item.forfeitureMethod = vm.forfeitureMethods[item.forfeitureMethod];
            });
            return data;
        };

        vm.reloadData = function () {
            var reloadDataPromise = accountingSvc.getEstimatedForfeitureRatesList();
            reloadDataPromise.then(function (data) {
                vm.gridOptions.data = formatDataToShow(data);
            });

            reloadDataPromise.finally(function () {
                accountingSvc.isInitialized.initialized = true;
            });
        };

        var dataPromise = accountingSvc.getEstimatedForfeitureRatesList();
        dataPromise.then(function (data) {
            vm.gridOptions.data = formatDataToShow(data);
        });
        dataPromise.finally(function () {
            accountingSvc.isInitialized.initialized = true;
        });
    }

})();