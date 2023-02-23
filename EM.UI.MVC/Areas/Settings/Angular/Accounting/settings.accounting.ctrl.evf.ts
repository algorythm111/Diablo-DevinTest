(function() {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctExpectedVestFactorController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "accountingGatewaySvc", "uiAlertsService", "$q", "$scope", "validationService", "deleteService", "$localStorage", "uiGridEditConstants"];

    function controllerFn(accountingSvc, accountingGatewaySvc, uiAlertsService: uic.UiAlertsService, $q: ng.IQService, $scope, validationService, deleteService, $localStorage, uiGridEditConstants: any) {
        $scope.forms = {};

        var vm = this;
        vm.selectedExpectedVestFactors = [];
        vm.isInitialized = false;
        vm.evf = {};
        vm.accountingOptions = {};
        vm.planList = [];
        vm.getAwardTypeOptions = function() {
            return vm.awardTypes;
        }
        vm.getPlanListOptions = function() {
            return vm.planList;
        }
        vm.getGrantPackageCodeListOptions = function() {
            return vm.accountingOptions.grantPackageCodes;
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
            { id: 'CPSU', value: 'CPSU' }//,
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
                        '<div>' + 
                        '<form name="inputForm" id="grantDateInputForm">' +
                        '<date-picker-input date-model="MODEL_COL_FIELD" input-id="grantDate" input-name="grantDate" no-button="true">' +
                        '</date-picker-input>' +
                        '</form>' +
                        '</div>'
                    //editableCellTemplate:
                    //    '<div>' + 
                    //    '<form name="inputForm" id="grantDateInputForm">' +
                    //    '<date-picker-input date-model="MODEL_COL_FIELD" date-change="ctrl.onDateChange($event)" focus-out="ctrl.onFocusOut($event)" input-id="grantDate" input-name="grantDate" no-button="true">' +
                    //    '</date-picker-input>' +
                    //    '</form>' +
                    //    '</div>'
                },
                {
                    field: 'asOfDate', displayName: 'As Of Date', filterCellFiltered: true, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', type: 'date', enableCellEdit: true, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                            "<date-picker-input input-id=\"asOfDate\" input-name=\"asOfDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-input>"
                },
                { field: 'awardNumber', displayName: 'Award Number', enableColumnMenu: false, enableCellEdit: true},
                { field: 'expectedVestFactor', displayName: 'Expense Performance Factor', enableColumnMenu: false, enableCellEdit: true },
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
                },
                {
                    field: 'grantPackageCode', displayName: 'Grant Package Code', enableColumnMenu: false, enableCellEdit: true, cellFilter: 'emptySelectFilter',
                    editableCellTemplate: "<div>" +
                    "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.grantPackageCodeId\" ng-change=\"MODEL_COL_FIELD = row.entity.grantPackageCodeId\" " +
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

            var dataPromise = accountingSvc.getExpectedVestFactorsPromise();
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

        // create 
        vm.createExpectedVestFactor = function () {
            vm.isInitialized = false;

            var activeForm = $scope.forms.evfForm;

            if (activeForm.$invalid) {
                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                vm.isInitialized = true;
            }
            else {
                var createPromise = accountingSvc.createExpectedVestFactorPromise(vm.evf);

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
           
            var savePromise = accountingSvc.updateExpectedVestFactorPromise(rowEntity);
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

        vm.deleteSelected = function() {
            var success = deleteService.confirmAndDelete(
                    'Deleting the selected expected vest factors cannot be reversed. Continue?',
                    'sm',
                    vm.selectedExpectedVestFactors,
                    'expected vest factors',
                    vm,
                    vm.isInitialized,
                    uiAlertsService,
                    accountingSvc.deleteExpectedVestFactorPromise,
                    null,
                    function(res) {
                        vm.selectedExpectedVestFactors = [];
                    }
                );
        }

        vm.reloadData = function () {
            var dataPromise = accountingSvc.getExpectedVestFactorsPromise();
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