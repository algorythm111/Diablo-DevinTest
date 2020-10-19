(function() {
    angular.module("settings.securities").config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];

    function routeConfig($stateProvider, $urlRouterProvider) {

        // default route
        //ESPP role only has prices tab
        if (userProfile.roleId === 23 || userProfile.roleId === 550794) {
            $urlRouterProvider.when("", "Prices");
        } else {
            $urlRouterProvider.when("", "General");
        }

        $stateProvider.state("SeedCapital", {
                controller: "settingsSecuritiesSeedCapitalController",
                controllerAs: "capital",
                onEnter: function() {
                    currentContext.set("SETTINGS.SECURITIES.SEEDCAPITAL.GENERAL");
                },
                templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.seedcapital.html",
                url: "/SeedCapital"
            });

        $stateProvider.state("General", {
            url: "/General",
            templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.general.html",
            controller: "settingsSecuritiesGeneralController as ctrl",
            onEnter: function () {
                currentContext.set("SETTINGS.SECURITIES.GENERAL");
            }
        });

        $stateProvider.state("Prices", {
            url: "/Prices",
            templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.prices.html",
            controller: "settingsSecuritiesPricesController as ctrl",
            onEnter: function () {
                currentContext.set("SETTINGS.SECURITIES.LIST");
            }
        });

        $stateProvider.state("AuthorizedShares", {
            url: "/AuthorizedShares",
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
            url: "/Rights",
            templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.rights.html",
            controller: "SettingsSecuritiesRightsController as ctrl",
            onEnter: function () {
                currentContext.set("SETTINGS.SECURITIES.SECURITYDETAIL.RIGHTS");
            }
        });
    }
})();