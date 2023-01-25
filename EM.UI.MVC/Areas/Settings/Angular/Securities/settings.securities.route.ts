(function () {
    angular.module("settings.securities").config(routeConfig);
    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];

    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {

        // default route
        //ESPP role only has prices tab
        if (userProfile.roleId === 23 || userProfile.roleId === 550794) {
            //$urlRouterProvider.when("", "Prices");
            $urlRouterProvider.otherwise('Prices');
        } else {
            //$urlRouterProvider.when("", "General");
            $urlRouterProvider.otherwise('General');
        }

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
