(function () {
    'use strict';

    angular.module('settings.accounting').controller('periodEndCloseController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "accountingGatewaySvc", "uiAlertsService", "$q", "$scope", "validationService", "$confirm", "deleteService", "$localStorage"];

    function controllerFn(accountingSvc, accountingGatewaySvc, uiAlertsService, $q, $scope, validationService, $confirm, deleteService, $localStorage) {

        $scope.forms = {};
        var vm = this;
        vm.isInitialized = false;

        vm.newPeriodEndClose = {};
        vm.newPeriodEndClose.fiscalPeriod = null;
        vm.fiscalPeriodList = [];

        vm.newPeriodEndClose.prevSnapShot = null;
        vm.prevSnapShotList = [];

        vm.newPeriodEndClose.name = "";        
        vm.newPeriodEndClose.accountingStandard = "F";//F=FAS or I=IFRS
        vm.newPeriodEndClose.reported = "false";
        vm.newPeriodEndClose.futureProjection = "false";

        vm.gridSelectedItems = [];

        //Functions
        vm.loadDropDownFiscalPeriod =  function () {
            var promise = accountingGatewaySvc.getFiscalPeriodsListPromise();
            promise.then(function (data) {
                for (var i = 0; i < data.length; i++) {
                    var period = data[i];
                    vm.fiscalPeriodList.push({ id: period.id, value: period.fiscalPeriodCode + " - " + period.fiscalPeriodFrequency })
                }

                vm.newPeriodEndClose.fiscalPeriod = vm.fiscalPeriodList[0];
                vm.onFiscalPeriodDropDownChange();
            });
            promise.catch(function (err) {
                console.log(err);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
            });
        }

        vm.gridPeriodEndCloseOptions = {
            columnDefs: [
                {
                    field: 'id',
                    visible: false  
                },
                {
                    field: 'name',
                    displayName: 'Name',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: 'text'
                },
                {
                    field: 'predecessorName',
                    displayName: 'Prior Period End Close',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: 'text'
                },
                {
                    field: 'startDate',
                    displayName: 'Start Date',
                    enableColumnMenu: false,
                    cellFilter: 'date:"MM/dd/yyyy"',
                    filterCellFiltered: true,
                    type: 'date',
                    enableCellEdit: false,
                    cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"startDate\" input-name=\"startDate\" date-model=\"MODEL_COL_FIELD\" no-button=\"true\"></date-picker-inline-edit>" +
                        "</form></div>"
                },
                {
                    field: 'endDate',
                    displayName: 'End Date',
                    enableColumnMenu: false,
                    cellFilter: 'date:"MM/dd/yyyy"',
                    filterCellFiltered: true,
                    type: 'date',
                    enableCellEdit: false,
                    cellClass: 'grid-align-center',
                    editableCellTemplate:
                        "<div><form name=\"inputForm\">" +
                        "<date-picker-inline-edit input-id=\"endDate\" input-name=\"endDate\" date-model=\"MODEL_COL_FIELD\" no-button=\"true\"></date-picker-inline-edit>" +
                        "</form></div>"
                },
                {
                    field: 'accountingStandard',
                    displayName: 'Accounting Standard',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"MODEL_COL_FIELD\" " +
                        "ng-options=\"field.value as field.value CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    //editDropdownOptionsFunction: vm.getAccountingStandardGroupOptions,
                    filter: { type: 'select' }
                },
                {
                    field: 'reported',
                    displayName: 'Reported',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"MODEL_COL_FIELD\" " +
                        "ng-options=\"field.value as field.value CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    //editDropdownOptionsFunction: vm.getAccountingStandardGroupOptions,
                    filter: { type: 'select' }
                },
                {
                    field: 'futureProjection',
                    displayName: 'Future Projection',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"MODEL_COL_FIELD\" " +
                        "ng-options=\"field.value as field.value CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    //editDropdownOptionsFunction: vm.getAccountingStandardGroupOptions,
                    filter: { type: 'select' }
                }
            ]
        };

        vm.formatGridDataToShow = function (data) {
            data.forEach(function (item) {
                if (item.reported == true) {
                    item.reported = 'YES';
                }
                else {
                    item.reported = 'NO';
                }

                if (item.futureProjection == true) {
                    item.futureProjection = 'YES';
                }
                else {
                    item.futureProjection = 'NO';
                }               
            });
            return data;
        }

        vm.loadGrid = function () {
            var promise = accountingGatewaySvc.getPeriodEndCloseListPromise();
            promise.then(function (result) {
                vm.gridPeriodEndCloseOptions.data = vm.formatGridDataToShow(result.data);
                vm.isInitialized = true;
            });
            promise.catch(function (err) {
                console.log(err);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {               
            });
            
        };

        vm.init = function () {
            vm.loadDropDownFiscalPeriod();
            vm.loadGrid();
       };

        vm.init();//call inint

        //Create
        vm.createPeriodEndClose = function () {
            vm.isInitialized = false;
            var activeForm = $scope.forms.periodEndCloseForm;
            uiAlertsService.clearAlerts();

            if (activeForm.$invalid) {
                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                vm.isInitialized = true;
            }

            if (vm.newPeriodEndClose.name == "") {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("A value for Expected Term or Days After Vest Field must be selected");
                vm.isInitialized = true;
            }
            else {

                uiAlertsService.createSavingAlert();

                vm.newPeriodEndClose.fiscalPeriodId = vm.newPeriodEndClose.fiscalPeriod.id;

                if (vm.newPeriodEndClose.prevSnapShot) {
                    vm.newPeriodEndClose.predecessorId = vm.newPeriodEndClose.prevSnapShot.id;
                    vm.newPeriodEndClose.predecessorName = vm.newPeriodEndClose.prevSnapShot.name;
                }

                var promise = accountingGatewaySvc.createPeriodEndClosePromise(vm.newPeriodEndClose);
                promise.then(function (result) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    vm.loadGrid();
                });
                promise.catch(function (err) {
                    console.log(err);
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                promise.finally(function () {
                    vm.isInitialized = true;
                    activeForm.$setPristine();
                });
            }
        }

        // Set as Reported
        vm.reportSelected = function () {

            if (vm.gridSelectedItems.length != 1) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("Please select only one item to set as ‘Reported - Yes’");
            }
            else {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();  
                vm.isInitialized = false;

                var promise = accountingGatewaySvc.reportPeriodEndClosePromise(vm.gridSelectedItems[0].id);

                promise.then(function (result) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    vm.loadGrid();
                });
                promise.catch(function (err) {
                    console.log(err);
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                promise.finally(function () {
                    vm.isInitialized = true;
                });
            }
        }

        
        // Mark As Inactive
        vm.markAsInactive = function () {

            if (vm.gridSelectedItems.length != 1) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("Please select only one item to set as ‘Inactive’");
            }
            else {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                vm.isInitialized = false;

                var promise = accountingGatewaySvc.inactivatePeriodEndClosePromise(vm.gridSelectedItems[0].id);

                promise.then(function (result) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    vm.loadGrid();
                });
                promise.catch(function (err) {
                    console.log(err);
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                promise.finally(function () {
                    vm.isInitialized = true;
                });
            }
        }

        //On FiscalPeriod DropDown Change
        vm.onFiscalPeriodDropDownChange = function () {

            vm.isInitialized = false;
            vm.prevSnapShotList = [];

            var promise = accountingGatewaySvc.GetPrevPeriodEndCloseListPromise(vm.newPeriodEndClose.fiscalPeriod.id);
            
            promise.then(function (result) {
                result.data.forEach(function (item) {
                    vm.prevSnapShotList.push({ id: item.id, value: item.name });
                });
                vm.newPeriodEndClose.prevSnapShot = null;
            });
            promise.catch(function (err) {
                console.log(err);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
                vm.isInitialized = true;
            });
        }

    }
})();