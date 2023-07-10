(() => {

    function routeConfig($stateProvider, $urlRouterProvider) {

        // default route
        $urlRouterProvider.when("", "Messages");

        $stateProvider.state("Messages",
            {
                url: "/Messages",
                templateUrl: "/EM/Areas/Settings/Angular/DashboardEditor/settings.dashboardEditor.tmpl.Messages.html",
                controller: "settingsMessagesListController as ctrl",
            });

        $stateProvider.state("Images",
            {
                url: "/Images",
                templateUrl: "/EM/Areas/Settings/Angular/DashboardEditor/settings.dashboardEditor.tmpl.Images.html",
                controller: "settingsImagesListController as ctrl",
            });
    }

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    angular.module("settings.dashboardEditor").config(routeConfig);
})();
