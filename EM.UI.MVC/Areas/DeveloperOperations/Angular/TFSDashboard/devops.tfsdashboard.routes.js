"use strict";
(function () {
    angular.module('tfsdashboard').config(routeConfig);
    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {
        $stateProvider.state("TeamDetails", {
            url: "Team/:id",
            templateUrl: "/EM/Areas/DeveloperOperations/Angular/TFSDashboard/devops.tfsdashboard.tmpl.overview.html",
            controller: "tfsDashboardOverviewController as ctrl"
        });
    }
})();
//# sourceMappingURL=devops.tfsdashboard.routes.js.map