(function () {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctExpectedPerformanceFactorController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "accountingGatewaySvc", "uiAlertsService", "$q", "$scope", "validationService", "deleteService", "$localStorage"];

    function controllerFn(accountingSvc, accountingGatewaySvc, uiAlertsService: uic.UiAlertsService, $q: ng.IQService, $scope, validationService, deleteService, $localStorage) {

        $scope.forms = {};

        var vm = this;
        vm.selectedExpectedPerformanceFactors = [];
        vm.isInitialized = false;
        vm.epf = {};
        vm.accountingOptions = {};
        vm.planList = [];
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;        

        vm.getAwardTypeOptions = function () {
            return vm.awardTypes;
        }
        vm.getPlanListOptions = function () {
            return vm.planList;
        }
        vm.getGrantPackageCodeListOptions = function () {
            return vm.accountingOptions.grantPackageCodes;
        }

        vm.awardTypes = [
            { id: 'PNQ', value: 'PNQ' },
            { id: 'PSS', value: 'PSS' },
            { id: 'PSU', value: 'PSU' },
            { id: 'CPSU', value: 'CPSU' }
        ];

        if (accountingSvc.showPIU) {
            vm.awardTypes.push({ id: 'PIU', value: 'PIU' });
        }

        vm.dirFunctionExporter = {};

        vm.exportSelected = function () {
            vm.dirFunctionExporter.exportSelected();
        }

        vm.gridOptions = {
            columnDefs: [
                {
                    field: 'awardType', displayName: 'Award Type', enableColumnMenu: false, enableCellEdit: true, editableCellTemplate: 'ui-grid/dropdownEditor',
                    editDropdownOptionsFunction: vm.getAwardTypeOptions, filter: { type: 'select' }
                },
                {
                    field: 'grantDate', displayName: 'Grant Date', enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, type: 'date', enableCellEdit: true, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                            "<date-picker-inline-edit input-id=\"grantDate\" input-name=\"grantDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>"+
                            "</form></div>"
                },
                {
                    field: 'asOfDate', displayName: 'As Of Date', enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, type: 'date', enableCellEdit: true, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                            "<date-picker-inline-edit input-id=\"asOfDate\" input-name=\"asOfDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>"+
                            "</form></div>"
                },
                { field: 'awardNumber', displayName: 'Award Number', enableColumnMenu: false, enableCellEdit: true },
                { field: 'performanceFactor', displayName: 'EPS Performance Factor', enableColumnMenu: false, enableCellEdit: true },
                {
                    field: 'planName', displayName: 'Plan', enableColumnMenu: false, enableCellEdit: true, cellFilter: 'emptySelectFilter',
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                            "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.plan\" ng-change=\"MODEL_COL_FIELD=row.entity.plan\"" +
                                "ng-options=\"field.id as field.value CUSTOM_FILTERS " +
                                "for field in editDropdownOptionsArray\">" +
                            "</select>" +
                        "</form>" +
                    "</div>",
                    editDropdownOptionsFunction: vm.getPlanListOptions, filter: { type: 'select' }
                },
                {
                    field: 'grantPackageCode', displayName: 'Grant Package Code', enableColumnMenu: false, enableCellEdit: true, cellFilter: 'emptySelectFilter',
                    editableCellTemplate: "<div>" +
                    "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.grantPackageCodeId\" ng-change=\"MODEL_COL_FIELD=row.entity.grantPackageCodeId\" " +
                            "ng-options=\"field.id as field.value CUSTOM_FILTERS " +
                            "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                    "</form>" +
                "</div>",
                    editDropdownOptionsFunction: vm.getGrantPackageCodeListOptions, filter: { type: 'select' }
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

            var dataPromise = accountingSvc.getExpectedPerformanceFactorsPromise();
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
                    item.asOfDate = new Date(item.asOfDate);
                    item.grantDate = new Date(item.grantDate);
                });
                vm.gridOptions.data = results[2];
                vm.isInitialized = true;
            });
        }();

        // create a new expected performance factor
        vm.createExpectedPerformanceFactor = function () {

            vm.isInitialized = false;
            var activeForm = $scope.forms.epfForm;

            // validation
            if (activeForm.$invalid) {

                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                vm.isInitialized = true;
            }
            else {

                var createPromise = accountingSvc.createExpectedPerformanceFactorPromise(vm.epf);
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
            //if (colDef.name == "planName") {
            //    rowEntity.plan = rowEntity.plan.id;
            //}
            //if (colDef.name == "grantPackageCode") {
            //    rowEntity.grantPackageCodeId = rowEntity.grantPackageCodeId.id;
            //}
            var savePromise = accountingSvc.updateExpectedPerformanceFactorPromise(rowEntity);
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
            savePromise.finally(function() {
                vm.reloadData();
            });
        }

        vm.deleteSelected = function () {
            var success = deleteService.confirmAndDelete(
                    'Deleting the selected expected performance factors cannot be reversed. Continue?',
                    'sm',
                    vm.selectedExpectedPerformanceFactors,
                    'expected performance factors',
                    vm,
                    vm.isInitialized,
                    uiAlertsService,
                    accountingSvc.deleteExpectedPerformanceFactorPromise,
                    null,
                    function(res) {
                        vm.selectedExpectedPerformanceFactors = [];
                    }
                );
        }

        vm.reloadData = function () {
            var dataPromise = accountingSvc.getExpectedPerformanceFactorsPromise();
            dataPromise.then(function (data) {
                data.forEach(function (item) {
                    item.asOfDate = new Date(item.asOfDate);
                    item.grantDate = new Date(item.grantDate);
                });
                vm.gridOptions.data = data;
                vm.isInitialized = true;
            });
        }

        vm.setDirtyByPlan = function () {

            $scope.forms.epfForm.grantDate.$setDirty();
            $scope.forms.epfForm.awardType.$setDirty();
        }
    }

})();