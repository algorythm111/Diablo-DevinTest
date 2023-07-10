(function() {
    angular.module("devops.tools").config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {

        //set default state

        // default route
        //$urlRouterProvider.when("", "SSOTesterTool");
        $urlRouterProvider.otherwise('SSOTesterTool');

        $stateProvider.state("SSOTesterTool", {
            url: "/SSOTesterTool",
            templateUrl: "/EM/Areas/DeveloperOperations/Angular/Tools/developerOperations.tools.tmpl.SSOTesterTool.html",
            controller: "devopsSSOTesterToolCtrl as ctrl"

        });

        $stateProvider.state("notificationSandbox", {
            url: "/notificationSandbox",
            templateUrl: "/EM/Areas/DeveloperOperations/Angular/Tools/devops.tools.email.list.html",
            controller: "NotificationSandboxController as ctrl"
        });

        $stateProvider.state("envelopeReleases", {
            url: "/releases",
            templateUrl: "/EM/Areas/DeveloperOperations/Angular/Tools/devops.tools.release.list.html",
            controller: "envelopeReleasesController as ctrl"
        });
    }
})();