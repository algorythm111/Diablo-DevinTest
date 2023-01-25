module admin.espp {
    const routeConfig = ($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider): void => {
        // default route
        $urlRouterProvider.otherwise("ProviderList");
        //$urlRouterProvider.when('', 'ProviderList');

        $stateProvider.state("ProviderList", {
                url: "/ProviderList",
                templateUrl:
                    "/EM/Areas/Administration/Angular/ESPPProviders/admin.esppProviders.tmpl.providerList.html",
                controller: "providerListController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.ESPPPROVIDERS.PROVIDERLIST");
                }
            });

        $stateProvider.state("Configuration", {
                url: "/Configuration",
                templateUrl:
                    "/EM/Areas/Administration/Angular/ESPPProviders/admin.esppProviders.tmpl.configuration.html",
                controller: "configurationController as ctrl",
                params: {
                    providerInfo: null
                },
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.ESPPPROVIDERS.CONFIGURATION");
                }
            });

        $stateProvider.state("TransferList", {
                url: "/TransferList",
                templateUrl:
                    "/EM/Areas/Administration/Angular/ESPPProviders/admin.esppProviders.tmpl.transferList.html",
                controller: "transferListController as ctrl",
                onEnter: () => {
                    currentContext.set("ADMINISTRATION.ESPPPROVIDERS.TRANSFERLIST");
                }
            });
    };

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    esppProvidersModule.config(routeConfig);
}
