
(function() {
    angular.module('reports.audit').config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];

    function routeConfig($stateProvider, $urlRouteProvider) {

        $urlRouteProvider.when("", "Trees");

        $stateProvider.state('Trees', {
            url: '/Trees',
            templateUrl: '/EM/Areas/Reports/Angular/AuditLogs/reports.audit.tmpl.auditTrees.html',
            controller: 'auditTreesController as ctrl',
            onEnter: function() {
                currentContext.set('REPORTS.AUDITLOGS.TREE');
            }
        });

        $stateProvider.state('Filters', {
            url: '/Filters',
            templateUrl: '/EM/Areas/Reports/Angular/AuditLogs/reports.audit.tmpl.auditFilters.html', 
            controller: 'auditFiltersController as ctrl',
            onEnter: function() {
                currentContext.set('REPORTS.AUDITLOGS.FILTER');
            }
        });

        $stateProvider.state('Records', {
            url: '/Records',
            templateUrl: '/EM/Areas/Reports/Angular/AuditLogs/reports.audit.tmpl.auditRecords.html',
            controller: 'auditRecordsController as ctrl',
            onEnter: function() {
                currentContext.set('REPORTS.AUDITLOGS.RECORD');
            }
        });
    }

})();