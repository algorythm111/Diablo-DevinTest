"use strict";
(function () {
    angular.module("admin.comms").controller("historyController", headerControlFunction);
    headerControlFunction.$inject = ["$scope", "notificationService", "$state"];
    function headerControlFunction($scope, notificationService, $state) {
        var vm = this;
        currentContext.set("ADMINISTRATION_COMMUNICATION_NOTIFICATIONCENTER_HISTORY");
        // list page directives
        vm.pageName = "History";
        vm.spinner = {
            active: false
        };
        vm.refresh = function () {
            $state.reload();
        };
        vm.actionList = [];
        vm.datasource = { data: [] };
        vm.columnDefs = [
            { field: 'emailID', displayName: 'EMAIL ID', filterCellFiltered: true, visible: true, width: 120 },
            { field: 'lastModDateTime', displayName: 'LAST MODIFIED', type: 'date', cellFilter: 'date:"MM/dd/yyyy hh:mm a"', filterCellFiltered: true, visible: false, width: 200 },
            { field: 'emailFrom', displayName: 'EMAIL FROM', filterCellFiltered: true, visible: true },
            { field: 'emailTo', displayName: 'EMAIL TO', filterCellFiltered: true, visible: true },
            { field: 'emailSubject', displayName: 'SUBJECT', filterCellFiltered: true, visible: true },
            { field: 'statusCode', displayName: 'STATUS CODE', filterCellFiltered: true, visible: true, width: 120 },
            { field: 'lastAttempt', displayName: 'SENT DATE/TIME', type: 'date', cellFilter: 'date:"MM/dd/yyyy hh:mm a"', filterCellFiltered: true, visible: true, width: 200 }
        ];
        // Data load
        vm.dataPager = function (pageSize, pageNum, theDate, filters, sort) {
            if (filters && filters.length === 0) {
                filters = null;
            }
            if (sort && !sort.sortColumn) {
                sort = null;
            }
            var getDataPromise = notificationService.getHistory(pageSize, pageNum, filters, sort);
            return getDataPromise;
        };
        // transforms the list page data after it has been received by the list page directive
        vm.dataTransformer = function (data) {
            data.forEach(function (item) {
                if (item.lastAttempt) {
                    item.lastAttempt = new Date(item.lastAttempt);
                }
                if (item.lastModDateTime) {
                    item.lastModDateTime = new Date(item.lastModDateTime);
                }
            });
            return data;
        };
    }
})();
//# sourceMappingURL=admin.comms.ctrl.history.js.map