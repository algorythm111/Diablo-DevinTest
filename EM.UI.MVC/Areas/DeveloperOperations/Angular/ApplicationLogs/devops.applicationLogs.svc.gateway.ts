(function () {
    'use strict';

    angular.module("devops.applicationLogs").service("devopsApplicationLogsGatewayService", headerControlFunction);

    headerControlFunction.$inject = ["$resource", "gatewaySvc", "$q"];
    function headerControlFunction($resource, gatewaySvc, $q) {
        var me = this;
    
        me.getApplicationLogRecords = function (pageSize, page, asOfDate, sort) {
            asOfDate && asOfDate.setHours(0, 0, 0, 0);
            var resource = gatewaySvc.createResourceWithParams('/em/api/devops/applicationlogs', { page, pageSize, asOfDate, sort });
            var promise = resource.query().$promise;
            return promise;
        }
    }

})();