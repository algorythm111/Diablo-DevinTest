(function () {
    angular.module("settings.securities").config(routeConfig);
    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    
    const clientBaseUrl = "/Settings/Securities/Detail/";

    const routeMapping = [
        { url: 'General', route: 'SETTINGS.SECURITIES.SECURITYDETAIL.GENERAL'},
        { url: 'Prices', route: 'SETTINGS.SECURITIES.SECURITYDETAIL.PRICES'},
        { url: 'AuthorizedShares', route: 'SETTINGS.SECURITIES.SECURITYDETAIL.AUTHORIZEDSHARES'},
        { url: 'Splits', route: 'SETTINGS.SECURITIES.SECURITYDETAIL.SPLITS'},
        { url: 'BlackoutPeriods', route: 'SETTINGS.SECURITIES.SECURITYDETAIL.BLACKOUTPERIODS'},        
    ];

    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {

        if(window.location.href.indexOf(clientBaseUrl) > -1)
        {
            var localStorageProfile = JSON.parse(window.localStorage["ngStorage-userProfileLocal"]);        
            let defaultRoute: string = '';
            for (let x of routeMapping) {
                if (localStorageProfile && localStorageProfile.accessibleMenus.indexOf(x.route) > -1) {
                    defaultRoute = x.url;
                    break;  // This will exit the loop once defaultRoute is set
                }
            }

            if(defaultRoute !== '')
            {        
                $urlRouterProvider.when("", defaultRoute);
            }
        }
        
        // // default route
        // //ESPP role only has prices tab
        // if (userProfile.roleId === 23 || userProfile.roleId === 550794) {
        //     $urlRouterProvider.when("", "Prices");
        // } else {
        //     $urlRouterProvider.when("", "General");
        // }

        $stateProvider.state("SeedCapital", {
            controller: "settingsSecuritiesSeedCapitalController",
            controllerAs: "capital",
            onEnter: function () {
                currentContext.set("SETTINGS.SECURITIES.SEEDCAPITAL.GENERAL");
            },
            templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.seedcapital.html",
            url: "/SeedCapital?proposed"
        });

        $stateProvider.state("General", {
            url: "/General?proposed",
            templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.general.html",
            controller: "settingsSecuritiesGeneralController as ctrl",
            onEnter: function () {
                currentContext.set("SETTINGS.SECURITIES.SECURITYDETAIL.GENERAL");
            },
        });

        $stateProvider.state("Prices", {
            url: "/Prices",
            templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.prices.html",
            controller: "settingsSecuritiesPricesController as ctrl",
            onEnter: function () {
                currentContext.set("SETTINGS.SECURITIES.SECURITYDETAIL.PRICES");
            }
        });

        $stateProvider.state("AuthorizedShares", {
            url: "/AuthorizedShares?proposed",
            templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.authshares.html",
            controller: "settingsSecuritiesAuthorizedSharesController as ctrl",
            onEnter: function () {
                currentContext.set("SETTINGS.SECURITIES.SECURITYDETAIL.AUTHORIZEDSHARES");
            }
        });

        $stateProvider.state("Splits", {
            url: "/Splits",
            templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.splits.html",
            controller: "settingsSecuritiesSplitsController as ctrl",
            onEnter: function () {
                currentContext.set("SETTINGS.SECURITIES.SECURITYDETAIL.SPLITS");
            }
        });

        $stateProvider.state("BlackoutPeriods", {
            url: "/BlackoutPeriods",
            templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.blackoutperiods.html",
            controller: "settingsSecuritiesBlackoutPeriodsController as ctrl",
            onEnter: function () {
                currentContext.set("SETTINGS.SECURITIES.SECURITYDETAIL.BLACKOUTPERIODS");
            }
        });

        $stateProvider.state("DEU", {
            url: "/DEU",
            templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.deu.html",
            controller: "settingsSecuritiesDEUController as ctrl",
            onEnter: function () {
                currentContext.set("SETTINGS.SECURITIES.SECURITYDETAIL.DEU");
            }
        });

        $stateProvider.state("Rights", {
            url: "/Rights?proposed",
            templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.rights.html",
            controller: "SettingsSecuritiesRightsController as ctrl",
            onEnter: function () {
                currentContext.set("SETTINGS.SECURITIES.SECURITYDETAIL.RIGHTS");
            }
        });
    }
})();
