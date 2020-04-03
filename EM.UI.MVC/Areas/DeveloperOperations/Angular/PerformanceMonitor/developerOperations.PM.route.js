"use strict";
(function () {
    angular.module('developeroperations').config(routeConfig);
    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {
        //set defualt state
        // window.currentContext.set('ADMINISTRATION.PARTICIPANTS.PARTICIPANTDETAIL.PROFILE');
        // default route
        $urlRouterProvider.when('', 'CacheLoads');
        $stateProvider.state('CacheLoads', {
            url: '/CacheLoads',
            templateUrl: '/EM/Areas/DeveloperOperations/Angular/PerformanceMonitor/developerOperations.PM.tmpl.cacheLoads.html',
            controller: 'developerOperationsCacheLoadsController as ctrl'
        });
        $stateProvider.state('DailyDetail', {
            url: '/DailyDetail',
            templateUrl: '/EM/Areas/DeveloperOperations/Angular/PerformanceMonitor/developerOperations.PM.tmpl.dailyDetail.html',
            controller: 'developerOperationsDailyDetailController as ctrl'
        });
        $stateProvider.state('DailySummary', {
            url: '/DailySummary',
            templateUrl: '/EM/Areas/DeveloperOperations/Angular/PerformanceMonitor/developerOperations.PM.tmpl.dailySummary.html',
            controller: 'developerOperationsDailySummaryController as ctrl'
        });
        $stateProvider.state('FileTransfers', {
            url: '/FileTransfer',
            templateUrl: '/EM/Areas/DeveloperOperations/Angular/PerformanceMonitor/developerOperations.PM.tmpl.fileTransfers.html',
            controller: 'developerOperationsFileTransfersController as ctrl'
        });
        $stateProvider.state('BrokerActivityDateRange', {
            url: '/BrokerActivityDateRange',
            templateUrl: '/EM/Areas/DeveloperOperations/Angular/PerformanceMonitor/developerOperations.PM.tmpl.brokerActivityDateRange.html',
            controller: 'developerOperationsBrokerActivityDateRangeController as ctrl'
        });
        $stateProvider.state('BrokerActivityDailyDetail', {
            url: '/BrokerActivityDailyDetail',
            templateUrl: '/EM/Areas/DeveloperOperations/Angular/PerformanceMonitor/BrokerActivityDailyDetail/developerOperations.PM.tmpl.brokerActivityDailyDetail.html',
            controller: 'developerOperationsBrokerActivityDailyDetailController as ctrl'
        });
        $stateProvider.state('HrpcActivity', {
            url: '/HrpcActivity',
            templateUrl: '/EM/Areas/DeveloperOperations/Angular/PerformanceMonitor/HrpcActivity/developerOperations.PM.tmpl.hrpcActivity.html',
            controller: 'developerOperationsHrpcActivityController as ctrl'
        });
        $stateProvider.state('DailyGraphs', {
            url: '/DailyGraphs',
            templateUrl: '/EM/Areas/DeveloperOperations/Angular/PerformanceMonitor/developerOperations.PM.tmpl.dailyGraphs.html',
            controller: 'developerOperationsDailyGraphsController as ctrl'
        });
    }
})();
//# sourceMappingURL=developerOperations.PM.route.js.map