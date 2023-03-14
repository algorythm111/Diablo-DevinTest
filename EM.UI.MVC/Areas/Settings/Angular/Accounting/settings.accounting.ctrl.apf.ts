(function () {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctAnalyticsPerformanceFactorController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "accountingGatewaySvc", "uiAlertsService", "$q", "$scope", "validationService", "deleteService", "$localStorage"];

    function controllerFn(accountingSvc, accountingGatewaySvc, uiAlertsService: uic.UiAlertsService, $q: ng.IQService, $scope, validationService, deleteService, $localStorage) {
        $scope.forms = {};

        var vm = this;
        vm.selectedAnalyticsPerformanceFactor = [];
        vm.isInitialized = false;
        vm.apf = {};
        vm.accountingOptions = {};
        vm.planList = [];
        vm.getAwardTypeOptions = function () {
            return vm.awardTypes;
        }
        vm.getPlanListOptions = function () {
            return vm.planList;
        }
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        vm.dirFunctionExporter = {};

        vm.exportSelected = function () {
            vm.dirFunctionExporter.exportSelected();
        }

        vm.awardTypes = [
            { id: 'PNQ', value: 'PNQ' },
            { id: 'PSS', value: 'PSS' },
            { id: 'PSU', value: 'PSU' },
            { id: 'CPSU', value: 'CPSU' }
            //{ id: 'N', value: 'NQSO'}
        ];

        if (accountingSvc.showPIU) {
            vm.awardTypes.push({ id: 'PIU', value: 'PIU' });
        }

        vm.gridOptions = {
            columnDefs: [
                {
                    field: 'awardType', displayName: 'Award Type', enableColumnMenu: false, enableCellEdit: true, editableCellTemplate: 'ui-grid/dropdownEditor',
                    editDropdownOptionsFunction: vm.getAwardTypeOptions, filter: { type: 'select' }
                },
                {
                    field: 'grantDate', displayName: 'Grant Date', filterCellFiltered: true, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', enableCellEdit: true, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"grantDate\" input-name=\"grantDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                        "</form>" +
                        "</div>"
                },
                { field: 'awardNumber', displayName: 'Award Number', enableColumnMenu: false, enableCellEdit: true },
                { field: 'analyticsPerfFactor', displayName: 'Analytics Performance Factor', enableColumnMenu: false, enableCellEdit: true },
                {
                    field: 'planName', displayName: 'Plan', enableColumnMenu: false, enableCellEdit: true,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.plan\" ng-change=\"MODEL_COL_FIELD=row.entity.plan\"" +
                        "ng-options=\"field.id as field.value CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    editDropdownOptionsFunction: vm.getPlanListOptions, filter: { type: 'select' }
                }
            ]
        };

        vm.getData = function () {
            vm.isInitialized = false;
            var promises = [];
            var accountingOptionsPromise = accountingGatewaySvc.getAccountingOptions();
            promises.push(accountingOptionsPromise);

            var planListPromise = accountingGatewaySvc.getPlanListPromise();
            promises.push(planListPromise);

            var dataPromise = accountingSvc.getAnalyticsPerformanceFactorsPromise();
            promises.push(dataPromise);
            $q.all(promises).then(function (results) {
                // accountig options dropdown list
                vm.accountingOptions = accountingSvc.massageOptionsData(results[0]);

                // plans dropdown list
                var planOptionsList = [];
                results[1].forEach(function (plan) {
                    planOptionsList.push({
                        id: plan.id,
                        value: plan.planName
                    });
                });
                vm.planList = planOptionsList;

                // grid data
                results[2].forEach(function (item) {
                    item.grantDate = new Date(item.grantDate);
                });
                vm.gridOptions.data = results[2];
                vm.isInitialized = true;
            });
        }();

        // create 
        vm.createAnalyticsPerformanceFactor = function () {
            vm.isInitialized = false;

            var activeForm = $scope.forms.apfForm;

            if (activeForm.$invalid) {
                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                vm.isInitialized = true;
            }
            else {
                var createPromise = accountingSvc.createAnalyticsPerformanceFactorPromise(vm.apf);

                createPromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        vm.reloadData();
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

        vm.saveChangesFn = function (rowEntity, oldValue, colDef) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();

            var savePromise = accountingSvc.updateAnalyticsPerformanceFactorPromise(rowEntity);
            savePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    vm.reloadData();
                }
            });
            savePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
        }

        vm.deleteSelected = function () {
            var success = deleteService.confirmAndDelete(
                'Deleting the selected Analytics Performance Factor cannot be reversed. Continue?',
                'sm',
                vm.selectedAnalyticsPerformanceFactor,
                'analytics performance factor',
                vm,
                vm.isInitialized,
                uiAlertsService,
                accountingSvc.deleteAnalyticsPerformanceFactorPromise,
                null,
                function (res) {
                    vm.selectedAnalyticsPerformanceFactor = [];
                }
            );
        }

        vm.reloadData = function () {
            var dataPromise = accountingSvc.getAnalyticsPerformanceFactorsPromise();
            dataPromise.then(function (data) {
                data.forEach(function (item) {
                    item.grantDate = new Date(item.grantDate);
                });
                vm.gridOptions.data = data;
                vm.isInitialized = true;
            });
        }

        vm.setDirtyByPlan = function () {

            $scope.forms.apfForm.grantDate.$setDirty();
            $scope.forms.apfForm.awardType.$setDirty();
        }

    }

})();