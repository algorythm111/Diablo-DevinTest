"use strict";
(function () {
    angular.module("devops.tools").config(routeConfig);
    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {
        //set default state
        // default route
        $urlRouterProvider.when("", "SSOTesterTool");
        $stateProvider.state("SSOTesterTool", {
            url: "/SSOTesterTool",
            templateUrl: "/EM/Areas/DeveloperOperations/Angular/Tools/developerOperations.tools.tmpl.SSOTesterTool.html",
            controller: "devopsSSOTesterToolCtrl as ctrl"
        });
    }
})();
//# sourceMappingURL=developerOperations.tools.route.js.map