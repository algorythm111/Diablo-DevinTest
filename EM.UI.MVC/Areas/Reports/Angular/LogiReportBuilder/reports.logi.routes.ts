(function () {
    'use strict';

    angular
        .module('reports')
        .config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {
        $stateProvider.state("CreateSource",
            {
                url: "/CreateSource",
                templateUrl: "/EM/Areas/Reports/Angular/LogiReportBuilder/reports.logi.CreateSource.html",
                controller: "logiCreateSourceController as ctrl1"
            })
            .state("CreateReport",
                {
                    url: "/CreateReport",
                    templateUrl: "/EM/Areas/Reports/Angular/LogiReportBuilder/reports.logi.CreateReport.html",
                    controller: "logiCreateReportController as ctrl2"
                });
    }
})();
