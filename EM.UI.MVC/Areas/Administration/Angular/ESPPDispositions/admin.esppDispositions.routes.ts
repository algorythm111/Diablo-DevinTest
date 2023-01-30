namespace admin.espp {
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider): void {};

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    esppDispositionsModule.config(routeConfig);
}
