"use strict";
(function () {
    angular.module('developeroperations').service('developeroperationsGateway', svcFn);
    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];
    function svcFn($resource, gatewaySvc, $q) {
        var me = this;
        me.getCacheLoads = function (pageSize, start, end) {
            var getCacheLoadsResource = gatewaySvc.createResourceWithParams('/EM/api/PerformanceMonitor/cacheloads', {
                pageNum: pageSize,
                start: start,
                end: end
            });
            return getCacheLoadsResource.query().$promise;
        };
        me.getDailyDetail = function (pageNum, start, end) {
            var getDailyDetailResource = gatewaySvc.createResourceWithParams('/EM/api/PerformanceMonitor/dailydetail', {
                pageNum: pageNum,
                start: start,
                end: end
            });
            return getDailyDetailResource.query().$promise;
        };
        me.getBrokerNames = function () {
            var getBrokerNamesResource = gatewaySvc.createResourceWithParams('/EM/api/PerformanceMonitor/brokernames');
            return getBrokerNamesResource.query().$promise;
        };
        me.getBrokerActivityDailyDetail = function (pageNum, selectedBrokerNames, selectedDays) {
            var getBrokerActivityDailyDetailResource = gatewaySvc.createResourceWithParams('/EM/api/PerformanceMonitor/brokeractivitydailydetail', {
                pageNum: pageNum,
                selectedBrokerNames: { "brokerNames": selectedBrokerNames },
                selectedDays: { "dates": selectedDays }
            });
            return getBrokerActivityDailyDetailResource.query().$promise;
        };
        me.getHrpcActivity = function (pageNum, start, end) {
            var getHrpcActivityResource = gatewaySvc.createResourceWithParams('/EM/api/PerformanceMonitor/hrpcactivity', {
                pageNum: pageNum,
                start: start,
                end: end
            });
            return getHrpcActivityResource.query().$promise;
        };
        me.getDailySummary = function (pageSize) {
            var getDailySummaryResource = gatewaySvc.createResourceWithParams('/EM/api/PerformanceMonitor/dailysummary', {
                pageNum: pageSize
            });
            return getDailySummaryResource.query().$promise;
        };
        me.getFileTransfers = function (pageSize) {
            var getFileTransfersResource = gatewaySvc.createResourceWithParams('/EM/api/PerformanceMonitor/filetransfers', {
                pageNum: pageSize
            });
            return getFileTransfersResource.query().$promise;
        };
        //Get Company names
        me.getCompanyNames = function (connectorTypeId) {
            var getCompanyNamesResource = gatewaySvc.createResourceWithParams('/EM/api/PerformanceMonitor/companynames', {
                connectorTypeId: connectorTypeId
            });
            return getCompanyNamesResource.query().$promise;
        };
        //Get daily detail for companies
        me.getDailyDetailForCompaniesOnSelectedDays = function (pageNum, timeFrom, timeTo, selectedCompanyNames, selectedDays, endDay) {
            var getDailyDetailForCompaniesOnSelectedDaysResource = gatewaySvc.createResourceWithParams('/EM/api/PerformanceMonitor/dailydetailforcompaniesonselecteddays', {
                pageNum: pageNum,
                timeFrom: timeFrom,
                timeTo: timeTo,
                selectedCompanyNames: { "companyNames": selectedCompanyNames },
                selectedDays: { "dates": selectedDays },
                endDay: endDay
            });
            return getDailyDetailForCompaniesOnSelectedDaysResource.query().$promise;
        };
    }
})();
//# sourceMappingURL=developerOperation.svc.devopsgateway.js.map