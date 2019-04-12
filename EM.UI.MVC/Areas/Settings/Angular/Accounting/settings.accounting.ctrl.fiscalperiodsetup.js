(function() {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctFiscalPeriodSetupController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "uiAlertsService", "$q", "$scope", "validationService", "$confirm", "deleteService", "$localStorage"];

    function controllerFn(accountingSvc, uiAlertsService, $q, $scope, validationService, $confirm, deleteService, $localStorage) {
        var me = this;

        me.period = {};
        uiAlertsService.alerts = [];
        accountingSvc.isInitialized.initialized = false;

        // date picker options
        me.startDateOpened = false;
        me.endDateOpened = false;
        me.dateOptions = {
            showWeeks: false
        }
        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        
        me.selectedPeriods = [];
        me.gridOptions = {
            columnDefs: [
                { field: 'fiscalPeriodCode', displayName: 'FISCAL PERIOD CODE', enableColumnMenu: false, enableCellEdit: me.safeForReadOnly },
                {
                    field: 'startDate', displayName: 'FISCAL PERIOD START DATE', enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, type: 'date', enableCellEdit: me.safeForReadOnly, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                            "<date-picker-input input-id=\"startDate\" input-name=\"startDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-input>"
                },
                {
                    field: 'endDate', displayName: 'FISCAL PERIOD END DATE', enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy"', filterCellFiltered: true, type: 'date', enableCellEdit: me.safeForReadOnly, cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                            "<date-picker-input input-id=\"endDate\" input-name=\"endDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-input>"
                },
                {
                    field: 'fiscalPeriodFrequency', displayName: 'PERIOD', enableColumnMenu: false, enableCellEdit: me.safeForReadOnly, editableCellTemplate: 'ui-grid/dropdownEditor',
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
        me.saveChangesFn = function (rowEntity, oldValue) {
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
                me.reloadData();
            });
        }

        // Create new Fiscal Period
        me.createFiscalPeriod = function () {

            var activeForm = $scope.fiscalPeriodForm;

            if (activeForm.$invalid) {

                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
            }
            else if (me.period.startDate.getTime() > me.period.endDate.getTime()) {

                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("Invalid start date and end date.");
            }
            else {

                accountingSvc.isInitialized.initialized = false;
                var savePromise = accountingSvc.createFiscalPeriod(me.period);
                savePromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        me.period.id = result.createdIds[0]; // we can only create 1 id
                        me.reloadData();
                        me.period = {};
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
            me.gridOptions.data = data;
        });

        dataPromise.finally(function() {
            accountingSvc.isInitialized.initialized = true;
        });

        //Delete fiscal period
        me.deleteFiscalPeriod = function (rowsSelected) {
            var success = deleteService.confirmAndDelete(
                    'Delete the selected fiscal period cannot be reversed. Continue?', 
                    'sm',
                    rowsSelected,
                    'fiscal periods',
                    me,
                    accountingSvc.isInitialized.initialized,
                    uiAlertsService,
                    accountingSvc.deleteFiscalPeriod,
                    null,
                    function(res) {
                        me.selectedPeriods = [];
                    }

                );           
        }
        
        me.reloadData = function() {
            // Get Data
            var dataPromise = accountingSvc.getFiscalPeriods();
            dataPromise.then(function (data) {
                data.forEach(function (item) {
                    item.startDate = new Date(item.startDate);
                    item.endDate = new Date(item.endDate);
                });
                me.gridOptions.data = data;
            });

            dataPromise.finally(function () {
                accountingSvc.isInitialized.intialized = true;
            });
        }
    }

})();