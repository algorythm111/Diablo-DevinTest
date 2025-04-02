(function () {
    'use strict';

    angular.module('settings.accounting').controller('lockdownController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "accountingGatewaySvc", "uiAlertsService", "$q", "$scope", "validationService", "$confirm", "deleteService", "$localStorage"];

    function controllerFn(accountingSvc, accountingGatewaySvc, uiAlertsService, $q, $scope, validationService, $confirm, deleteService, $localStorage) {

        $scope.forms = {};
        var vm = this;
        vm.isInitialized = false;

        vm.newLockdown = {};   
        vm.newLockdown.name = "";
        vm.newLockdown.asOfDate = null;
        vm.newLockdown.time = null;
        vm.gridSelectedItems = [];

        vm.safeForReadOnly = !accountingSvc.accessRestrictionConfigurations.readonlyGroups.includes(AccessRestrictionGroupComponents.AccountingDataLockdown);;
       
        //Functions
        vm.gridLockdownOptions = {
            enableColumnResizing: true,
            columnDefs: [
                {
                    field: 'id',
                    visible: false,                    
                },
                {
                    field: 'name',
                    displayName: 'Name',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    width: '300',
                    cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD}}</div>', 
                    
                },
                {
                    field: 'asOfDate',
                    displayName: 'As Of Date - (UTC Time)',
                    enableColumnMenu: false,
                    filterCellFiltered: false,
                    enableCellEdit: false,
                    width: '*',
                    cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD}}</div>', 
                },
                {
                    field: 'createdBy',
                    displayName: 'Created By',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    width: '*',
                    cellTemplate: '<div class="ui-grid-cell-contents" title="{{COL_FIELD}}">{{COL_FIELD}}</div>', 
                }
            ],
            enableSorting: true, 
        };

        
        vm.formatGridDataToShow = function (data) {
            data.forEach(function (item) {
                item.asOfDate = setTimeIfDateOnly(item.asOfDate)
            });
            return data;
        }

        function setTimeIfDateOnly(dateString) {
            // Regular expression to check if the format is MM/DD/YYYY
            const datePattern = /^(0[1-9]|1[0-2]|[1-9])\/(0[1-9]|[12][0-9]|3[01]|[1-9])\/\d{4}$/;

            if (datePattern.test(dateString)) {
                return `${dateString} 00:00:00`;
            } else {
                return dateString; // Return the original string if it doesn't match the format
            }
        }

        

        vm.loadGrid = function () {
            vm.isInitialized = false;
            var promise = accountingGatewaySvc.GetAllLockDownListPromise();
            promise.then(function (result) {

                var activeItems = [];
                result.data.forEach(function (item) {                    
                    activeItems.push(item);
                });

                vm.gridLockdownOptions.data = vm.formatGridDataToShow(activeItems);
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

        function getDefaultNameAndTime(date) {
            // Get month, day, and year
            const month = String(date.getMonth() + 1).padStart(2, '0');
            const day = String(date.getDate()).padStart(2, '0');
            const year = date.getFullYear();

            // Get hours and minutes
            const hours = String(date.getHours()).padStart(2, '0');
            const minutes = String(date.getMinutes()).padStart(2, '0');

            let monthAbbreviation = date.toLocaleString('en-US', { month: 'short' });
            monthAbbreviation = monthAbbreviation.toUpperCase();

            // Format as MM/DD/YYYY HH:mm
            const formattedDate = `${year}M${month}_${day}${monthAbbreviation}${year}_${hours}:${minutes}`;

            return { defaultName: formattedDate , time: `${hours}:${minutes}` };
        }

        vm.init = function () {
            vm.newLockdown.name = getDefaultNameAndTime(new Date()).defaultName;
            vm.loadGrid();
       };

        vm.init();//call inint

        //Create
        vm.createLockdown = function () {
            vm.isInitialized = false;
            var activeForm = $scope.forms.lockdownForm;
            uiAlertsService.clearAlerts();

            if (activeForm.$invalid) {
                validationService.setFormDirty(activeForm);
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.");
                vm.isInitialized = true;
            }

            if (vm.newLockdown.asOfDate != null && isValidTime(vm.newLockdown.time) == false) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("Invalid Time. Please use format HH:mm (e.g. 23:59).");
                vm.isInitialized = true;
                return;
            }

            if (vm.newLockdown.name == null || vm.newLockdown.name.trim() == "") {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("A value for NAME Field must not be empty.");
                vm.isInitialized = true;
            }
            else {

                uiAlertsService.createSavingAlert();   

                if (vm.newLockdown.asOfDate != null) {
                    vm.newLockdown.asOfDate = new Date(vm.newLockdown.asOfDate);
                    vm.newLockdown.asOfDate = setTimeFromString(vm.newLockdown.asOfDate, vm.newLockdown.time);
                    //vm.newLockdown.asOfDate.setHours(5, 25);
                    //vm.newLockdown.asOfDate = new Date('1995-12-17T03:24:00').toISOString();
                }                

                var promise = accountingGatewaySvc.CreateLockDownPromise(vm.newLockdown);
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

        // Delete
        vm.deleteSelected = function () {

            if (vm.gridSelectedItems.length != 1) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("Please select only one item to remove from the list.");
            }
            else {
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();  
                vm.isInitialized = false;

                var promise = accountingGatewaySvc.DeleteLockDownPromise(vm.gridSelectedItems[0].id);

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


        vm.onChangeAsOfDate = function () {

            if (vm.newLockdown.asOfDate != null) {
                let newDate = new Date(vm.newLockdown.asOfDate);
                newDate = setTimeFromString(newDate, vm.newLockdown.time);

                let obj = getDefaultNameAndTime(newDate);
                vm.newLockdown.name = obj.defaultName;
                vm.newLockdown.time = obj.time;                
            }
            else {
                vm.newLockdown.time = null;
            }
        }

        vm.onChangeTime = function () {

            if (vm.newLockdown.asOfDate != null) {
                let newDate = new Date(vm.newLockdown.asOfDate);
                newDate = setTimeFromString(newDate, vm.newLockdown.time);

                let obj = getDefaultNameAndTime(newDate);
                vm.newLockdown.name = obj.defaultName;
            }
            else {
                vm.newLockdown.time = null;
            }
        }

        function isValidTime(timeString) {
            const timePattern = /^([01]\d|2[0-3]):([0-5]\d)$/;// Regular expression to match the HH:mm format (24-hour format)
            return timePattern.test(timeString);
        }

        function setTimeFromString(dateObj, timeString) {

            if (timeString == null) {
                return dateObj;
            }
            let timeParts = timeString.split(":");

            // Check if the time string has exactly two parts
            if (timeParts.length !== 2) {
                return dateObj;
            }

            // Parse hours and minutes
            let hours = parseInt(timeParts[0], 10);
            let minutes = parseInt(timeParts[1], 10);

            // Validate hours and minutes
            if (isNaN(hours) || isNaN(minutes)) {
                return dateObj;
            }

            if (hours < 0 || hours > 23 || minutes < 0 || minutes > 59) {
                throw new Error("Invalid time: Hours must be between 0-23 and minutes between 0-59.");
            }

            // Set the hours and minutes on the date object
            dateObj.setHours(hours, minutes, 0, 0);

            return dateObj;
        }

    }
})();