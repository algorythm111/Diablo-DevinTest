namespace Settings.InvestorFirms {
    export const routeNames = {
        linksList: "Links"
    };

    const linksListState: ng.ui.IState = {
        controller: "investorFirmsLinksListController",
        controllerAs: "ctrl",
        onEnter: (): void => currentContext.set("SETTINGS.INVESTORFIRMS.LINKS"),
        templateUrl: "/EM/Areas/Settings/Angular/InvestorFirms/settings.investorfirms.tmpl.linkslist.html",
        url: "/Links"
    };

    const routeConfig = ($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider): void => {
        $urlRouterProvider.when("", routeNames.linksList);
        //$urlRouterProvider.otherwise(routeNames.linksList);
        $stateProvider.state(routeNames.linksList, linksListState);
    };

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];

    investorFirmsModule.config(routeConfig);
}
