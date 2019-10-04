(function () {
    'use strict';

    angular.module('admin.comms').controller('notificationStatusController', dirFn);

    dirFn.$inject = ["notificationService", "$uibModal", "uiAlertsService", "commsMainSvc", "$scope", "$q", "$confirm", "$state"];

    function dirFn(notificationService, $uibModal, uiAlertsService, commsMainSvc, $scope, $q, $confirm, $state) {

        var vm = this;

        vm.notificationService = notificationService;

        // list-page variables
        vm.notificationStatusLogs = [];

        vm.isDataLoaded = false;
        vm.preventRowClick = true;
        vm.pageName = "Notification Status";   

        vm.columnDefs = [
            { field: "equityholdercode", displayName: "EQUITYHOLDERCODE", visible: false },
            { field: "firstName", displayName: "FIRST NAME", visible: true },
            { field: "lastName", displayName: "LAST NAME", visible: true },
            { field: "emailaddress", displayName: "EMAIL ADDRESS", visible: true },
            { field: "isManualEmail", displayName: "IS MANUAL EMAIL", visible: false },
            { field: "templateName", displayName: "TEMPLATE NAME", visible: true, filter: { type: 'select' }  },
            { field: "status", displayName: "EMAIL STATUS", visible: true, filter: { type: 'select' } },
            { field: "sendAfter", displayName: "SEND AFTER", visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: "queueTimeStamp", displayName: "QUEUED AT", visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center'  },
            { field: "lastModifiedDate", displayName: "STATUS UPDATED AT", visible: true, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', type: 'date', filterCellFiltered: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
        ];

        vm.getNotificationLog = function () {
            vm.isDataLoaded = false;
            var dataPromise = vm.notificationService.getNotificationLog();
            vm.datasourcePromise = dataPromise;
            vm.datasourcePromise.then(function (response) {

                response.data.forEach(function (item) {
                    if (item.sendAfter) {
                        item.sendAfter = new Date(item.sendAfter);
                    }
                    if (item.queueTimeStamp) {
                        item.queueTimeStamp = new Date(item.queueTimeStamp);
                    }
                    if (item.lastModifiedDate) {
                        item.lastModifiedDate = new Date(item.lastModifiedDate);
                    }
                })
                vm.notificationStatusLogs = response.data;
            });
            vm.isDataLoaded = true;
        }
        vm.getNotificationLog();
    }
})();