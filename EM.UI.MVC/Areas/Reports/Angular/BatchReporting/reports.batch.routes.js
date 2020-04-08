/// <reference path="reports.batch.tmpl.batchAdmin.html" />
/// <reference path="reports.batch.tmpl.batchAdmin.html" />
(function () {

    angular
   .module('reports.batch')
   .config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {

        $urlRouterProvider.when('', 'Admin');

        $stateProvider.state('Admin', {
            url: '/Admin',
            templateUrl: '/EM/Areas/Reports/Angular/BatchReporting/reports.batch.tmpl.batchAdmin.html',
            controller: 'batchAdminCtrl as ctrl',
            onEnter: function () {
                currentContext.set('REPORTS.BATCHREPORTING.BATCHADMINISTRATION');
            }
        });
        
        $stateProvider.state('Admin.Details', {

            url: '/Details/:id',
            //templateUrl: '/EM/Areas/Reports/Angular/BatchReporting/reports.batch.tmpl.batchDetail.html',
            //controller: 'batchReportDetailsCtrl as ctrl'
            views : {
                "main@Admin": {
                    templateUrl: '/EM/Areas/Reports/Angular/BatchReporting/reports.batch.tmpl.batchDetail.html',
                    controller: 'batchReportDetailsCtrl as ctrl',
                    resolve: {
                        batchReportId: ["$stateParams", function ($stateParams) {
                            return $stateParams.id;
                        }]
                    }
                }
            },
            onEnter: function() {
                currentContext.set('REPORTS.BATCHREPORTING.BATCHADMINISTRATION.DETAILS');
            }
        });       

        $stateProvider.state('Queue', {
            url: '/Queue',
            templateUrl: '/EM/Areas/Reports/Angular/BatchReporting/reports.batch.tmpl.batchQueue.html',
            controller: 'batchQueueCtrl as ctrl',
            onEnter: function () {
                currentContext.set('REPORTS.BATCHREPORTING.BATCHQUEUE');
            }
        });
    }
})();