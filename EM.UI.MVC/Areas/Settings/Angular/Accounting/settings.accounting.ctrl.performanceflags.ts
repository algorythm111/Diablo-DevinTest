(function() {
    'use strict';

    angular.module('settings.accounting').controller('settingsAcctPerformanceFlagsController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "uiAlertsService", "accountingGatewaySvc", "$q", "$scope", "validationService", "deleteService", "$localStorage"];

    function controllerFn(accountingSvc, uiAlertsService: uic.UiAlertsService, accountingGatewaySvc, $q: ng.IQService, $scope, validationService, deleteService, $localStorage) {

        $scope.forms = {};

        var me = this;

        me.isInitialized = false;
        uiAlertsService.alerts = [];

        me.selectedPerformanceFlags = [];
        me.performanceFlag = {};
        me.plans = [];
        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        me.perfFlags = [

            { id: 'Probable', value: 'Probable' },
            { id: 'Reasonably Probable', value: 'Reasonably Probable' },
            { id: 'Improbable', value: 'Improbable' }
        ];

        me.awardTypes = [
            { id: 'PNQ', value: 'PNQ' },
            { id: 'PSS', value: 'PSS' },
            { id: 'PSU', value: 'PSU' },
            { id: 'CPSU', value: 'CPSU' }
        ];

        if (accountingSvc.showPIU) {
            me.awardTypes.push({ id: 'PIU', value: 'PIU' });
        }

        me.dirFunctionExporter = {};

        me.exportSelected = function () {
            me.dirFunctionExporter.exportSelected();
        }

        me.gridOptions = {
            columnDefs: [
                {
                    field: 'awardType', displayName: 'Award Type', enableColumnMenu: false, enableCellEdit: true, editableCellTemplate: 'ui-grid/dropdownEditor', cellFilter: 'emptySelectFilter',
                    editDropdownOptionsFunction: function () { return me.awardTypes; }, filter: { type: 'select' }
                },
                { field: 'awardNumber', displayName: 'Award Number', enableColumnMenu: false, enableCellEdit: true, type: 'text' },
                {
                    field: 'planName', displayName: 'Plan', enableColumnMenu: false, enableCellEdit: true, cellFilter: 'emptySelectFilter',
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                            "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.planId\" ng-change=\"MODEL_COL_FIELD=row.entity.planId.value\"" +
                                "ng-options=\"field as field.value CUSTOM_FILTERS " +
                                "for field in editDropdownOptionsArray\">" +
                            "</select>" +
                        "</form>" +
                    "</div>",
                    editDropdownOptionsFunction: function () { return me.plans; }, filter: { type: 'select' }
                },
                {
                    field: 'flag', displayName: 'Perf. Flag', enableColumnMenu: false, enableCellEdit: true,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                            "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"row.entity.flag\" ng-change=\"MODEL_COL_FIELD=row.entity.flag.value\"" +
                                "ng-options=\"field as field.value CUSTOM_FILTERS " +
                                "for field in editDropdownOptionsArray\">" +
                            "</select>" +
                        "</form>" +
                    "</div>",
                    editDropdownOptionsArray: me.perfFlags, filter: { type: 'select' }
                },
                {
                    field: 'grantDate', displayName: 'Grant Date', filterCellFiltered: true, enableColumnMenu: false, enableCellEdit: true, type: 'date', cellFilter: 'date:"MM/dd/yyyy"', cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"grantDate\" input-name=\"grantDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                        "</form>" +
                        "</div>"
                },
                {
                    field: 'asOfDate', displayName: 'As Of Date', filterCellFiltered: true, enableColumnMenu: false, enableCellEdit: true, type: 'date', cellFilter: 'date:"MM/dd/yyyy"', cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"asOfDate\" input-name=\"asOfDate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                        "</form>" +
                        "</div>"
                },
                { field: 'metric', displayName: 'Metric Number', enableColumnMenu: false, enableCellEdit: true, type: 'text' },
                {
                    field: 'cycledate', displayName: 'Cycle Date', filterCellFiltered: true, enableColumnMenu: false, enableCellEdit: true, type: 'date', cellFilter: 'date:"MM/dd/yyyy"', cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"cycledate\" input-name=\"cycledate\" date-model=\"MODEL_COL_FIELD\"></date-picker-inline-edit>" +
                        "</form>" +
                        "</div>"
                }
            ]
        }

        // get award types, plans, and grid data
        me.getData = function () {
            me.isInitialized = false;
            var promises = [];
            var accountingOptionsPromise = accountingGatewaySvc.getAccountingOptions();
            promises.push(accountingOptionsPromise);

            var planListPromise = accountingGatewaySvc.getPlanListPromise();
            promises.push(planListPromise);

            var dataPromise = accountingSvc.getPerformanceFlagsPromise();
            promises.push(dataPromise);
            $q.all(promises).then(function (results) {
                

                // plans dropdown list
                var planOptionsList = [];
                results[1].forEach(function (plan) {
                    planOptionsList.push({
                        id: plan.id,
                        value: plan.planName
                    });
                });
                me.plans = planOptionsList;
                debugger;
                // grid data
                results[2].forEach(function (item) {
                    item.asOfDate = new Date(item.asOfDate);
                    if (item.grantDate) {
                        item.grantDate = new Date(item.grantDate);
                    }
                    if (item.cycledate) {
                        item.cycledate = new Date(item.cycledate);
                    }
                });
                me.gridOptions.data = results[2];
                me.isInitialized = true;

            }, function (err) {
                me.isInitialized = true;

                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
               
            });
        }();

        // Save changes to a performance flag
        me.saveChangesFn = function (rowEntity, oldValue, colDef) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            // Only when we're changing the column will we have an object as the value. Otherwise, we shall have the Id
            if (colDef.name == "planName") {
                rowEntity.planId = rowEntity.planId.id;
            }
            var performanceFlag = {
                id: rowEntity.id,
                companyId: rowEntity.companyId,
                awardType: rowEntity.awardType,
                planId: rowEntity.planId,
                flag: rowEntity.flag,
                awardNumber: rowEntity.awardNumber,
                grantDate: rowEntity.grantDate,
                asOfDate: rowEntity.asOfDate,
                metric: rowEntity.metric,
                cycledate: rowEntity.cycledate
            }
            var savePromise = accountingSvc.updatePerformanceFlagsPromise(performanceFlag);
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
                me.reloadData();
            });
        }

        // Create a new performance flag
        me.createPerformanceFlag = function () {
            me.isInitialized = false;
            var activeForm = $scope.forms.performanceFlagsForm;

            if (activeForm.$invalid) {

                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                me.isInitialized = true;
            }

            else if (!(me.performanceFlag.grandDate || me.performanceFlag.planId || (me.performanceFlag.awardNumber && me.performanceFlag.awardType))) {

                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("A valid award type/number, a plan, or a grant date should be selected to set the performance flag");
                me.isInitialized = true;
            }
            else {

                var savePromise = accountingSvc.createPerformanceFlagsPromise(me.performanceFlag);
                savePromise.then(function (result) {
                    if(result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                        me.reloadData();
                        me.performanceFlag = {};
                    }
                });
                savePromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(function () {
                    activeForm.$setPristine();
                    me.isInitialized = true;
                });

            }
        }

        //Delete performance flags
        me.deletePerformanceFlag = function () {
            var success = deleteService.confirmAndDelete(
                    'Deleting the selected performance flags cannot be reversed. Continue?',
                    'sm',
                    me.selectedPerformanceFlags,
                    'performance flag(s)',
                    me,
                    me.isInitialized,
                    uiAlertsService,
                    accountingSvc.deletePerformanceFlagsPromise,
                    null,
                    function(res) {
                        me.selectedPerformanceFlags = [];
                    }
                );
        }

        me.reloadData = function () {
            // Get Data
            var dataPromise = accountingSvc.getPerformanceFlagsPromise();
            dataPromise.then(function (data) {
                data.forEach(function (item) {
                    item.asOfDate = new Date(item.asOfDate);
                    item.grantDate = new Date(item.grantDate);
                    item.cycledate = new Date(item.cycledate);
                });
                me.gridOptions.data = data;
            });

            dataPromise.finally(function () {
                me.isInitialized = true;
            });
        }

    }

})();