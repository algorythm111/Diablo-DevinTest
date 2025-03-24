(function() {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctExpectedLifeController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "accountingGatewaySvc", "uiAlertsService", "$q", "$scope", "validationService", "$confirm", "deleteService", "$localStorage"];

    function controllerFn(accountingSvc, accountingGatewaySvc, uiAlertsService, $q, $scope, validationService, $confirm, deleteService, $localStorage) {

        $scope.forms = {};

        var vm = this;
        vm.accountingOptions = {};
        vm.isInitialized = false;
        vm.createExpectedTerm = {};
        vm.expectedTerm = {};
        vm.expectedTerm.experienceGroup = null;
        vm.expectedTerm.vestingYears = null;
        vm.expectedTerm.accountingStandard = "FAS";
        vm.addingNew = false;
        vm.selectedLives = [];
        vm.fasOrIrsfExpenseRewrite = $localStorage.userProfileLocal.fasOrIrsfExpenseRewrite;

        vm.getVestingPeriodOptions = function() {
            var vestingPeriods = [
                {
                    id: null,
                    value: "--ALL--"
                }
            ];
            vestingPeriods = vestingPeriods.concat(vm.accountingOptions.vestingPeriods);
            return vestingPeriods;
        };

        vm.getExperienceGroupOptions = function () {
            var experienceGroups = [
                {
                    id: null,
                    value: "--ALL--"
                }
            ];
            experienceGroups = experienceGroups.concat(vm.accountingOptions.experienceGroups);
            return experienceGroups;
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

        vm.gridOptions = {
            columnDefs: [
                {
                    field: 'experienceGroup',
                    displayName: 'Experience Group',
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
                    editDropdownOptionsFunction: vm.getExperienceGroupOptions,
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
                        "<date-picker-inline-edit input-id=\"asOfDate\" input-name=\"asOfDate\" date-model=\"MODEL_COL_FIELD\" no-button=\"true\"></date-picker-inline-edit>" +
                        "</form></div>"
                },
                {
                    field: 'vestingYears',
                    displayName: 'Vesting Period',
                    enableColumnMenu: false,
                    enableCellEdit: vm.safeForReadOnly,
                    editableCellTemplate: 'ui-grid/dropdownEditor',
                    editDropdownOptionsFunction: vm.getVestingPeriodOptions,
                    filter: { type: 'select' }
                },
                {
                    field: 'expectedLife',
                    displayName: 'Expected Term',
                    enableColumnMenu: false,
                    enableCellEdit: vm.safeForReadOnly,
                    type: 'number'
                },
                {
                    field: 'daysAfterVest',
                    displayName: 'Days After Vest',
                    enableColumnMenu: false,
                    enableCellEdit: vm.safeForReadOnly,
                    type: 'number'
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

        //Create
        vm.createExpectedTerm = function () {
            vm.isInitialized = false;
            var activeForm = $scope.forms.expectedTermForm;
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();

            if (activeForm.$invalid) {

                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                vm.isInitialized = true;
            }

            if ((!vm.expectedTerm.expectedLife && !vm.expectedTerm.daysAfterVest) || (vm.expectedTerm.expectedLife && vm.expectedTerm.daysAfterVest)) {

                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("A value for Expected Term or Days After Vest Field must be selected");
                vm.isInitialized = true;
            }
            else {

                var createPromise = accountingSvc.createExpectedTermPromise(vm.expectedTerm);
                createPromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        vm.reloadData();
                        vm.isInitialized = true;

                        // refresh Volatility Rates panel so that users do not need to refresh the page and will be able to see the expect term info in dropdown menu
                        $scope.$emit('AnExpectedTermAdded');
                    }
                });
                createPromise.catch(function (err) {
                    console.log(err);
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });

                createPromise.finally(function () {
                    activeForm.$setPristine();
                    vm.isInitialized = true;
                });
            }
        }
        
        // Save Expected Term
        vm.saveChangesFn = function(rowEntity) {

            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();

            var invalid = false;

            var expectedLife = !rowEntity.expectedLife ||
                rowEntity.expectedLife && rowEntity.expectedLife === null || rowEntity.expectedLife && rowEntity.expectedLife.length === 0;

            var daysAfterVest = !rowEntity.daysAfterVest ||
                rowEntity.daysAfterVest && rowEntity.daysAfterVest === null || rowEntity.daysAfterVest && rowEntity.daysAfterVest.length === 0;

            if ((expectedLife===true && daysAfterVest===true) || (expectedLife===false && daysAfterVest===false)) {
                invalid = true;
            }

            if (invalid) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("You must enter a value for Expected Term or Days After Vest Field. A value can be entered in either the Expected Term field or the Days After Vest field, not both");
                vm.isInitialized = true;
            } else {
                var expectedTerm = {
                    id: rowEntity.id,
                    companyId: rowEntity.companyId,
                    experienceGroup: rowEntity.experienceGroup === "--ALL--" ? null : rowEntity.experienceGroup,
                    asOfDate: rowEntity.asOfDate,
                    vestingYears: rowEntity.vestingYears === "--ALL--" ? null : rowEntity.vestingYears,
                    expectedLife: rowEntity.expectedLife,
                    daysAfterVest: rowEntity.daysAfterVest,
                    accountingStandard: rowEntity.accountingStandard
                }
                var savePromise = accountingSvc.updateExpectedTermPromise(expectedTerm);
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
            
        }

        vm.deleteSelected = function () {
            deleteService.confirmAndDelete(
                'Deleting the expected term cannot be reversed. Continue?',
                'sm',
                vm.selectedLives,
                'expected lives',
                vm,
                vm.isInitialized,
                uiAlertsService,
                accountingSvc.deleteExpectedTermPromise,
                null,
                function() {
                    vm.selectedLives = [];
                }
            );
        }

        vm.formatDataToShow = function(data)
        {
            data.forEach(function(item) {
                if (item.vestingYears == null) {
                    item.vestingYears = '--ALL--';
                }
                if (item.experienceGroup == null) {
                    item.experienceGroup = '--ALL--';
                }
            });
            return data;
        }

        vm.reloadData = function() {
            var expectedTermListPromise = accountingSvc.getExpectedTermsListPromise();
            expectedTermListPromise.then(function (data) {
                data.forEach(function (item) {
                    item.asOfDate = new Date(item.asOfDate);
                });
                vm.gridOptions.data = vm.formatDataToShow(data);
            });

            expectedTermListPromise.finally(function () {
                vm.isInitialized = true;
            });
        }
        var dataPromise = accountingSvc.getExpectedTermsListPromise();
        dataPromise.then(function (data) {
            data.forEach(function (item) {
                item.asOfDate = new Date(item.asOfDate);
            });
            vm.gridOptions.data = vm.formatDataToShow(data);
        });

        dataPromise.finally(function () {
            vm.isInitialized = true;
        });

        var accountingOptionsPromise = accountingGatewaySvc.getAccountingOptions();
        accountingOptionsPromise.then(function (data) {
            vm.accountingOptions = accountingSvc.massageOptionsData(data);
        });
    }

})();