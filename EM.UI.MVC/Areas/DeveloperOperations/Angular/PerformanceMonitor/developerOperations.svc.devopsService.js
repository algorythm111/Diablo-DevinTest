"use strict";
(function () {
    angular.module('developeroperations').service('developeroperationsService', svcFn);
    svcFn.$inject = ["developeroperationsGateway", "gatewaySvc", "$q", "downloadFileSvc"];
    function svcFn(developeroperationsGateway, gatewaySvc, $q, downloadFileSvc) {
        var me = this;
        // get cacheloads list 
        me.getCacheLoads = function (pageSize, start, end) {
            var getCachedLoads = developeroperationsGateway.getCacheLoads(pageSize, start, end);
            return getCachedLoads;
        };
        // get dailydetail list
        me.getDailyDetail = function (pageNum, start, end) {
            var getDailyDetail = developeroperationsGateway.getDailyDetail(pageNum, start, end);
            return getDailyDetail;
        };
        // get Broker names
        me.getBrokerNames = function () {
            var getBrokerNames = developeroperationsGateway.getBrokerNames();
            return getBrokerNames;
        };
        // get brokeractivitydailydetail list
        me.getBrokerActivityDailyDetail = function (pageNum, selectedbrokerNames, selectedDays) {
            var getBrokerActivityDailyDetail = developeroperationsGateway.getBrokerActivityDailyDetail(pageNum, selectedbrokerNames, selectedDays);
            return getBrokerActivityDailyDetail;
        };
        // get HRPC activity list 
        me.getHrpcActivity = function (pageNum, start, end) {
            var getHrpcActivity = developeroperationsGateway.getHrpcActivity(pageNum, start, end);
            return getHrpcActivity;
        };
        // get dailysummary list
        me.getDailySummary = function (pageSize) {
            var getDailySummary = developeroperationsGateway.getDailySummary(pageSize);
            return getDailySummary;
        };
        // get filetransfers list
        me.getFileTransfers = function (pageSize) {
            var getFileTransfers = developeroperationsGateway.getFileTransfers(pageSize);
            return getFileTransfers;
        };
        // Get Company names
        me.getCompanyNames = function (connectorTypeId) {
            var getCompanyNames = developeroperationsGateway.getCompanyNames(connectorTypeId);
            return getCompanyNames;
        };
        // Get dailydetail list for Company on selected days
        me.getDailyDetailForCompaniesOnSelectedDays = function (pageNum, timeFrom, timeTo, selectedCompanyNames, selectedDays, endDay) {
            var getDailyDetailForCompaniesOnSelectedDays = developeroperationsGateway.getDailyDetailForCompaniesOnSelectedDays(pageNum, timeFrom, timeTo, selectedCompanyNames, selectedDays, endDay);
            return getDailyDetailForCompaniesOnSelectedDays;
        };
    }
})();
//# sourceMappingURL=developerOperations.svc.devopsService.js.map