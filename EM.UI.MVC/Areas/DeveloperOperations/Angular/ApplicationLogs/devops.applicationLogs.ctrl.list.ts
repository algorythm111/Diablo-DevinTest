(function () {
    'use strict';

    angular.module("devops.applicationLogs").controller("devopsApplicationLogsListController", headerControlFunction);

    headerControlFunction.$inject = ["devopsApplicationLogsService", "$scope"];
    function headerControlFunction(devopsApplicationLogsService, $scope) {
        var vm = this;
        vm.devopsApplicationLogsService = devopsApplicationLogsService;

        vm.columnDefs = [
            { field: "loglevel", displayName: "Level" },
            { field: "message", displayName: "Message" },
            { field: "exception", displayName: "Exception" },
            { field: "timestamp", displayName: "Date" },
        ];

        vm.dataPager = function (pageSize, pageNum, asOfDate, filters, sort) {
            var promise = vm.devopsApplicationLogsService.getApplicationLogRecords(pageSize, pageNum, asOfDate, filters, sort);
            return promise;
        }

        vm.pageName = "ApplicationLogs";
    }
})();