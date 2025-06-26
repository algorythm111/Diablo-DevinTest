(function () {
    'use strict';

    angular.module('settings.accounting').controller('periodEndCloseController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "accountingGatewaySvc", "uiAlertsService", "$q", "$scope", "validationService", "$confirm", "deleteService", "$localStorage", "equityHolderAttributeSvc"];

    function controllerFn(accountingSvc, accountingGatewaySvc, uiAlertsService, $q, $scope, validationService, $confirm, deleteService, $localStorage, equityHolderAttributeSvc) {

        $scope.forms = {};
        var vm = this;
        vm.isInitialized = false;

        vm.newPeriodEndClose = {};
        vm.newPeriodEndClose.fiscalPeriod = null;
        vm.fiscalPeriodList = [];

        vm.newPeriodEndClose.prevSnapShot = null;
        vm.prevSnapShotList = [];

        vm.newPeriodEndClose.lockDown = null;
        vm.lockDownList = [];

        vm.newPeriodEndClose.name = "-init-";        
        vm.newPeriodEndClose.accountingStandard = "F";//F=FAS or I=IFRS
        vm.newPeriodEndClose.reported = "false";
        vm.newPeriodEndClose.futureProjection = "false";
        vm.newPeriodEndClose.numberOfFutureProjections = '';
        vm.newPeriodEndClose.lifeToDate = "true";
        vm.isDropdownLifeToDateDisabled = true;

        vm.gridSelectedItems = [];
        vm.gridSelectedInactiveItems = [];

        vm.activeTab = 1;        
        vm.fasOrIrsfExpenseRewrite = $localStorage.userProfileLocal.fasOrIrsfExpenseRewrite;

        vm.safeForReadOnly = !accountingSvc.accessRestrictionConfigurations.readonlyGroups.includes(AccessRestrictionGroupComponents.AccountingPeriodEndAndCloseManagement);

        vm.participantAttributesFRCalculation = [];
        
        //Functions
        vm.updateTemplateName = function () {
            if (vm.newPeriodEndClose.name == "-init-" || hasTemplateFormat(vm.newPeriodEndClose.name)) {

                const fiscalPeriodCode = vm.newPeriodEndClose.fiscalPeriod.value.split(" - ")[0];
                var currentName = vm.newPeriodEndClose.name.split("_")[4];
                if (currentName == null) {
                    currentName = "";
                }
                vm.newPeriodEndClose.name = fiscalPeriodCode + '_' + charToAccountingStandard(vm.newPeriodEndClose.accountingStandard)
                                            + '_' + getFormattedDate() + '_' + currentName;
            }
        }

        function hasTemplateFormat(str) {
            const regex = /^[\w\s-]+_(FAS|IFRS)_(\d{2}(Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)\d{4})_(\d{2}:\d{2})_[\w-]*$/;// match: text_[FAS or IFRS]_date:time_someName Ex: 2023-01_IFRS_08Mar2024_11:15_SnapshotName
            return regex.test(str);
        }

        function getFormattedDate() {
            const date = new Date();

            // Get month, day, and year
            const month = date.toLocaleString('en-US', { month: 'short' });
            const day = String(date.getDate()).padStart(2, '0');
            const year = date.getFullYear();

            // Get hours and minutes
            const hours = String(date.getHours()).padStart(2, '0');
            const minutes = String(date.getMinutes()).padStart(2, '0');

            const formattedDate = `${day}${month}${year}_${hours}:${minutes}`;

            return formattedDate;
        }

        function charToAccountingStandard(accountingStandard) {
            if (accountingStandard == 'F') {
                return 'FAS';
            }
            else if (accountingStandard == 'I') {
                return 'IFRS';
            }
        }

        vm.loadDropDownFiscalPeriodWithAll =  function () {
            var promise = accountingGatewaySvc.getFiscalPeriodsListPromise();
            promise.then(function (data) {

                vm.fiscalPeriodList = [];
                for (var i = 0; i < data.length; i++) {
                    var period = data[i];
                    vm.fiscalPeriodList.push({ id: period.id, value: period.fiscalPeriodCode + " - " + period.fiscalPeriodFrequency, participantAttributeId: period.ParticipantAttributeId })
                }
                vm.fiscalPeriodList.sort((a, b) => a.value.localeCompare(b.value));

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

        //Update FiscalPeriod DropDown depending on PrevSnapShot
        vm.updateFiscalPeriodDropDown = function (periodEndCloseId) {
            vm.isInitialized = false;

            var promise = accountingGatewaySvc.GetNextFiscalPeriodPromise(periodEndCloseId);

            promise.then(function (result) {

                vm.fiscalPeriodList = [];

                result.data.forEach(function (item) {
                    vm.fiscalPeriodList.push({ id: item.id, value: item.fiscalPeriodCode + " - " + item.fiscalPeriodFrequency })
                });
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
            enableColumnResizing: true,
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
                    width: '300',
                },
                {
                    field: 'predecessorName',
                    displayName: 'Prior Period End Close',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    width: '300',
                },
                {
                    field: 'startDate',
                    displayName: 'Start Date',
                    type: 'date', 
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    filterCellFiltered: false,
                    width: '*',
                },
                {
                    field: 'endDate',
                    displayName: 'End Date',
                    type: 'date', 
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    filterCellFiltered: false,
                    width: '*',
                },
                {
                    field: 'runTimeStart',
                    displayName: 'Run Time Start',
                    type: 'date', 
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    filterCellFiltered: false,
                    width: '*',
                },
                {
                    field: 'runTimeEnd',
                    displayName: 'Run Time End',
                    type: 'date', 
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    filterCellFiltered: false,
                    width: '*',
                },
                {
                    field: 'status',
                    displayName: 'Status',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    width: '*',
                },
                {
                    field: 'createdBy',
                    displayName: 'Created By',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    width: '*',
                },
                {
                    field: 'lockDownName',
                    displayName: 'LockDown Used',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    width: '*',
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
                    filter: { type: 'select' },
                    width: '*',
                },
                {
                    field: 'reported',
                    displayName: 'Reported',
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
                    editDropdownOptionsArray: [
                        { id: 'YES', value: 'YES' },
                        { id: 'NO', value: 'NO' }
                    ],
                    filter: { type: 'select' },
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
                    filter: { type: 'select' },
                    width: '*',
                },
                {
                    field: 'numberOfFutureProjections',
                    displayName: 'Number of Projections',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    width: '*',
                }
            ]
        };

        vm.saveChangesFn = function (rowEntity, oldValue, colDef) {

            if (colDef.field === 'reported') {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                vm.isInitialized = false;

                const duplicateRow = Object.assign({}, rowEntity);
                if (duplicateRow.reported === 'YES') {
                    duplicateRow.reported = true;
                }
                else {
                    duplicateRow.reported = false;
                }

                var promise = accountingGatewaySvc.reportPeriodEndClosePromise(rowEntity.id, duplicateRow);

                promise.then(function (result) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    vm.loadGrid();
                });
                promise.catch(function (err) {
                    console.log(err);
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                    vm.loadGrid();
                });
                promise.finally(function () {
                    vm.isInitialized = true;
                });
            }
        }

        vm.gridPeriodEndCloseInactiveOptions = {
            enableColumnResizing: true,
            columnDefs: vm.gridPeriodEndCloseOptions.columnDefs
        }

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

                item.accountingStandard = charToAccountingStandard(item.accountingStandard);
            });

            // Sort by startDate descending
            data.sort(function (a, b) {
                return new Date(b.runTimeStart).getTime() - new Date(a.runTimeStart).getTime();
            });

            return data;
        }

        vm.onTabSelect = function (tabIndex) {
            vm.activeTab = tabIndex;
        };

        vm.loadGrid = function () {
            var promise = accountingGatewaySvc.getPeriodEndCloseListPromise();
            promise.then(function (result) {

                var activeItems = [];
                var inActiveItems = [];
                result.data.forEach(function (item) {
                    
                    if (item.active == true) {
                        activeItems.push(item);
                    }
                    else {
                        inActiveItems.push(item);
                    }
                });

                vm.gridPeriodEndCloseOptions.data = vm.formatGridDataToShow(activeItems);
                vm.gridPeriodEndCloseInactiveOptions.data = vm.formatGridDataToShow(inActiveItems);
                vm.gridSelectedItems = [];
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

        vm.LoadDropDownPrevSnapShot = function () {
            vm.isInitialized = false;
            vm.prevSnapShotList = [];

            var promise = accountingGatewaySvc.getPeriodEndCloseListPromise();

            promise.then(function (result) {

                // Sort the array by RunTimeStart
                result.data.sort(function (a, b) {
                    //return new Date(a.runTimeStart).getTime() - new Date(b.runTimeStart).getTime(); //ascending order
                    return new Date(b.runTimeStart).getTime() - new Date(a.runTimeStart).getTime(); //Descending order
                });

                vm.prevSnapShotList = [];
                vm.prevSnapShotList.push({ id: 0, value: "" });
                result.data.forEach(function (item) {
                    if (item.active == true && item.status == "COMPLETED") {
                        vm.prevSnapShotList.push({ id: item.id, value: item.name });
                    }
                });
                vm.newPeriodEndClose.prevSnapShot = vm.prevSnapShotList[0];
            });
            promise.catch(function (err) {
                console.log(err);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });
            promise.finally(function () {
                vm.isInitialized = true;
            });

        };

        vm.updateDropDownLockDown = function (periodEndCloseId) {
            vm.isInitialized = false;
            vm.lockDownList = [];

            var promise = accountingGatewaySvc.GetLockDownListPromise(periodEndCloseId);

            promise.then(function (result) {
                vm.lockDownList = [];
                vm.lockDownList.push({ id: 0, value: "New Lockdown" });
                result.data.forEach(function (item) {
                    vm.lockDownList.push({ id: item.id, value: item.name });
                });
                vm.newPeriodEndClose.lockDown = vm.lockDownList[0];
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

        vm.init = function () {
            vm.loadDropDownFiscalPeriodWithAll();
            vm.LoadDropDownPrevSnapShot();
            vm.updateDropDownLockDown(0);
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
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                vm.isInitialized = true;
                return; // Stop further execution if the form is invalid
            }

            if (vm.newPeriodEndClose.name == null || vm.newPeriodEndClose.name.trim() == "") {
                uiAlertsService.createErrorAlert("A value for NAME Field must be selected");
                vm.isInitialized = true;
                return; // Stop further execution if 'name' is invalid
            }
            else {

                uiAlertsService.createSavingAlert();

                vm.newPeriodEndClose.fiscalPeriodId = vm.newPeriodEndClose.fiscalPeriod.id;

                if (vm.newPeriodEndClose.prevSnapShot && vm.newPeriodEndClose.prevSnapShot.id > 0) {
                    vm.newPeriodEndClose.predecessorId = vm.newPeriodEndClose.prevSnapShot.id;
                    vm.newPeriodEndClose.predecessorName = vm.newPeriodEndClose.prevSnapShot.value;
                }
                else {
                    vm.newPeriodEndClose.predecessorId = null;
                    vm.newPeriodEndClose.predecessorName = null;
                }

                if (vm.newPeriodEndClose.lockDown && vm.newPeriodEndClose.lockDown.id > 0) {
                    vm.newPeriodEndClose.lockDownId = vm.newPeriodEndClose.lockDown.id;
                    vm.newPeriodEndClose.lockDownName = vm.newPeriodEndClose.lockDown.value;
                }

                var promise = accountingGatewaySvc.createPeriodEndClosePromise(vm.newPeriodEndClose);
                promise.then(function (result) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    vm.loadGrid();
                    vm.LoadDropDownPrevSnapShot();
                    vm.newPeriodEndClose.reported = "false";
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

        //Confirm Inactive
        vm.confirmInactivate = function () {
            $confirm({
                text: 'This action will set as INACTIVE this item.\nAre you sure you want to perform this action?',
                title: 'Confirm Inactivation',
                size: "sm",
                ok: 'Yes',
                cancel: 'No'
            }, { size: "sm" })
                .then(function () { // The user clicked "Yes" (OK)
                    vm.ToggleActive(true);
                })
                .catch(function () {// The user clicked "No" (Cancel) or dismissed the modal
                    //console.log('canceled.');
                });
        };

        //Confirm Active
        vm.confirmActivate = function () {
            $confirm({
                text: 'This action will set as ACTIVE this item.\nAre you sure you want to perform this action?',
                title: 'Confirm Activation',
                size: "sm",
                ok: 'Yes',
                cancel: 'No'
            }, { size: "sm" })
                .then(function () { // The user clicked "Yes" (OK)
                    vm.ToggleActive(false);
                })
                .catch(function () {// The user clicked "No" (Cancel) or dismissed the modal
                    //console.log('canceled.');
                });
        };

        // Toggle Active
        vm.ToggleActive = function (setAsInActive) {

            var selectedRows = setAsInActive == true ? vm.gridSelectedItems : vm.gridSelectedInactiveItems;

            if (selectedRows.length != 1) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("Please select only one item.");
            }
            else {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                vm.isInitialized = false;

                var promise = accountingGatewaySvc.ToggleActivePeriodEndClosePromise(selectedRows[0].id);

                promise.then(function (result) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                    vm.loadGrid();
                    vm.LoadDropDownPrevSnapShot();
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

        vm.confirmDeletePeriodEndClose = function () {
            $confirm({
                text: 'You are about to permanently delete this entry. This action is irreversible, and all data associated with this entry will be lost.',
                title: 'Confirm Deletion',
                size: "sm",
                ok: 'Yes',
                cancel: 'No'
            }, {size:"sm"})
                .then(function () { // The user clicked "Yes" (OK)
                    vm.RemovePeriodEndClose();
                })
                .catch(function () { // The user clicked "No" (Cancel) or dismissed the modal
                    //console.log(' canceled.');
                });
        };

        /* Call API Remove PEC */
        vm.RemovePeriodEndClose = function () {

            var selectedRows = vm.gridSelectedInactiveItems;

            if (selectedRows.length != 1) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("Please select only one item.");
            }
            else {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();
                vm.isInitialized = false;

                var promise = accountingGatewaySvc.RemovePeriodEndClosePromise(selectedRows[0].id);

                promise.then(function (result) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addSuccess("Success Operation.");
                    vm.gridSelectedInactiveItems = [];
                    vm.loadGrid();
                    vm.LoadDropDownPrevSnapShot();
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
            vm.updateTemplateName();
            vm.newPeriodEndClose.futureProjection && (vm.newPeriodEndClose.numberOfFutureProjections = '');
        }

        //on Prev-SnapShot DropDown Change
        vm.onPrevSnapShotDropDownChange = function () {

            vm.isInitialized = false;            

            if (vm.newPeriodEndClose.prevSnapShot != null && vm.newPeriodEndClose.prevSnapShot.id > 0) {
                vm.updateFiscalPeriodDropDown(vm.newPeriodEndClose.prevSnapShot.id);
                vm.isDropdownLifeToDateDisabled = true;
                vm.newPeriodEndClose.lifeToDate = "false";
            }
            else {
                vm.loadDropDownFiscalPeriodWithAll();
                vm.isDropdownLifeToDateDisabled = true;
                vm.newPeriodEndClose.lifeToDate = "true";
                vm.newPeriodEndClose.futureProjection = "false";
            }

            vm.loadDropDownParticipanAttribute(vm.newPeriodEndClose.prevSnapShot.id);
            vm.updateDropDownLockDown(vm.newPeriodEndClose.prevSnapShot.id);  
        }        

        //on AccontingStandard DropDown Change
        vm.onAccontingStandardDropDownChange = function () {
            vm.updateTemplateName();
            if (!vm.fasOrIrsfExpenseRewrite) {
                vm.newPeriodEndClose.accountingStandard = "F";
            }
        }

        //Get Max Future Projection Value
        vm.getMaxNumberOfFutureProjections = function () {
            const fiscalPeriodValue = vm.newPeriodEndClose?.fiscalPeriod?.value?.toLowerCase();
            if (!fiscalPeriodValue) return 60; // Default value

            if (fiscalPeriodValue.includes('monthly')) return 60;
            if (fiscalPeriodValue.includes('quarterly')) return 20;
            if (fiscalPeriodValue.includes('yearly')) return 5;

            return 60; // Default value if no match found
        };

        vm.loadDropDownParticipanAttribute = function (periodEndCloseId) {

            var promise = accountingGatewaySvc.getPeriodEndCloseListPromise();

            promise.then(function (result) {

                var filteredItems = result.data.filter(function (item) {
                    return item.id === periodEndCloseId;
                });

                vm.newPeriodEndClose.participanAttribute = filteredItems.length > 0 ? filteredItems[0].participantAttribute : null;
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