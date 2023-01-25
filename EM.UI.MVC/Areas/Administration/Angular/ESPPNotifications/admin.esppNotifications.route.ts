module admin.espp {
    const routeConfig = ($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider): void => {
        // default route
        $urlRouterProvider.otherwise("Profile");
        //$urlRouterProvider.when('', 'Profile');

        $stateProvider.state("Profile",
            {
                url: "/Profile",
                templateUrl:
                    "/EM/Areas/Administration/Angular/ESPPNotifications/admin.esppNotifications.tmpl.profile.html",
                controller: "profileController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.ESPPNOTIFICATIONS.PROFILE");
                }
            });

        $stateProvider.state("Administration",
            {
                url: "/Administration",
                templateUrl:
                    "/EM/Areas/Administration/Angular/ESPPNotifications/admin.esppNotifications.tmpl.administration.html",
                controller: "administrationController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.ESPPNOTIFICATIONS.ADMINISTRATION");
                }
            });

        $stateProvider.state("History",
            {
                url: "/History",
                templateUrl:
                    "/EM/Areas/Administration/Angular/ESPPNotifications/admin.esppNotifications.tmpl.history.html",
                controller: "historyController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.ESPPNOTIFICATIONS.HISTORY");
                }
            });
    };

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];

    esppNotificationsModule.config(routeConfig);
}
