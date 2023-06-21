(function() {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctFiscalPeriodSetupController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "uiAlertsService", "$q", "$scope", "validationService", "$confirm", "deleteService", "$localStorage"];

    function controllerFn(accountingSvc, uiAlertsService, $q, $scope, validationService, $confirm, deleteService, $localStorage) {
        var vm = this;

        vm.period = {};
        uiAlertsService.alerts = [];
        accountingSvc.isInitialized.initialized = false;

        // date picker options
        vm.startDateOpened = false;
        vm.endDateOpened = false;
        vm.dateOptions = {
            showWeeks: false
        }
        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        
        vm.selectedPeriods = [];
        vm.gridOptions = {
            columnDefs: [
                { field: 'fiscalPeriodCode', displayName: 'FISCAL PERIOD CODE', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly },
                {
                    field: 'startDate', displayName: 'FISCAL PERIOD START DATE', enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, type: 'date', enableCellEdit: vm.safeForReadOnly, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"startDate\" input-name=\"startDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                        "</form></div>"
                },
                {
                    field: 'endDate', displayName: 'FISCAL PERIOD END DATE', enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, type: 'date', enableCellEdit: vm.safeForReadOnly, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"endDate\" input-name=\"endDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                        "</form></div>"
                },
                {
                    field: 'fiscalPeriodFrequency', displayName: 'PERIOD', enableColumnMenu: false, enableCellEdit: vm.safeForReadOnly, editableCellTemplate: 'ui-grid/dropdownEditor', cellFilter: 'emptySelectFilter',
                    editDropdownOptionsArray: [
                        { id: 'Monthly', value: 'Monthly' },
                        { id: 'Quarterly', value: 'Quarterly' },
                        { id: 'Yearly', value: 'Yearly' }
                    ],
                    filter: { type: 'select' }
                }
            ]
        }

        // Save changes to a fiscal period
        vm.saveChangesFn = function (rowEntity, oldValue) {
            uiAlertsService.createSavingAlert();
            var fiscalPeriod = {
                id: rowEntity.id,
                companyId: rowEntity.companyId,
                fiscalPeriodCode: rowEntity.fiscalPeriodCode,
                startDate: rowEntity.startDate,
                endDate: rowEntity.endDate,
                fiscalPeriodFrequency: rowEntity.fiscalPeriodFrequency
            }
            var savePromise = accountingSvc.updateFiscalPeriod(fiscalPeriod);
            savePromise.then(function(result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
            });
            savePromise.catch(function(err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            savePromise.finally(function() {
                vm.reloadData();
            });
        }

        // Create new Fiscal Period
        vm.createFiscalPeriod = function () {

            var activeForm = $scope.fiscalPeriodForm;

            if (activeForm.$invalid) {

                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
            }
            else if (vm.period.startDate.getTime() > vm.period.endDate.getTime()) {

                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("Invalid start date and end date.");
            }
            else {

                accountingSvc.isInitialized.initialized = false;
                var savePromise = accountingSvc.createFiscalPeriod(vm.period);
                savePromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        vm.period.id = result.createdIds[0]; // we can only create 1 id
                        vm.reloadData();
                        vm.period = {};
                    }
                });
                savePromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(function () {
                    activeForm.$setPristine();
                    accountingSvc.isInitialized.initialized = true;
                });
            }
        }

        // Get Data
        var dataPromise = accountingSvc.getFiscalPeriods();
        dataPromise.then(function (data) {
            data.forEach(function(item) {
                item.startDate = new Date(item.startDate);
                item.endDate = new Date(item.endDate);
            });
            vm.gridOptions.data = data;
        });

        dataPromise.finally(function() {
            accountingSvc.isInitialized.initialized = true;
        });

        //Delete fiscal period
        vm.deleteFiscalPeriod = function (rowsSelected) {
            var success = deleteService.confirmAndDelete(
                    'Delete the selected fiscal period cannot be reversed. Continue?', 
                    'sm',
                    rowsSelected,
                    'fiscal periods',
                    vm,
                    accountingSvc.isInitialized.initialized,
                    uiAlertsService,
                    accountingSvc.deleteFiscalPeriod,
                    null,
                    function(res) {
                        vm.selectedPeriods = [];
                    }

                );           
        }
        
        vm.reloadData = function() {
            // Get Data
            var dataPromise = accountingSvc.getFiscalPeriods();
            dataPromise.then(function (data) {
                data.forEach(function (item) {
                    item.startDate = new Date(item.startDate);
                    item.endDate = new Date(item.endDate);
                });
                vm.gridOptions.data = data;
            });

            dataPromise.finally(function () {
                accountingSvc.isInitialized.intialized = true;
            });
        }
    }

})();