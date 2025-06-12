(function () {
    'use strict';

    angular.module("devops.applicationLogs").service("devopsApplicationLogsService", headerControlFunction);

    headerControlFunction.$inject = ["devopsApplicationLogsGatewayService"];
    function headerControlFunction(devopsApplicationLogsGatewayService) {
        var me = this;

        me.getApplicationLogRecords = function (pageSize, pageNum, asOfDate, sort) {
            var getPromise = devopsApplicationLogsGatewayService.getApplicationLogRecords(pageSize, pageNum, asOfDate, sort);
            return getPromise;
        }
    }
})();