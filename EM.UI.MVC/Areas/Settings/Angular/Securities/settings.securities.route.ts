namespace settings.securities {

    class SettingsSecuritiesRouter {

        static readonly $inject = [
            '$stateProvider',
            '$urlRouterProvider'
        ];

        constructor(
            private $stateProvider: ng.ui.IStateProvider,
            private $urlRouterProvider: ng.ui.IUrlRouterProvider,
        ) {
            let userProfile = (window as any).userProfile;

            // default route
            //ESPP role only has prices tab
            if (userProfile.roleId === 23 || userProfile.roleId === 550794) {
                this.$urlRouterProvider.when("", "Prices");
            } else {
                this.$urlRouterProvider.when("", "General");
            }

            this.$stateProvider.state("SeedCapital", {
                controller: "settingsSecuritiesSeedCapitalController",
                controllerAs: "capital",
                onEnter: function () {
                    currentContext.set("SETTINGS.SECURITIES.SEEDCAPITAL.GENERAL");
                },
                templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.seedcapital.html",
                url: "/SeedCapital?proposed"
            });

            this.$stateProvider.state("General", {
                url: "/General?proposed",
                templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.general.html",
                controller: "settingsSecuritiesGeneralController as ctrl",
                onEnter: function () {
                    currentContext.set("SETTINGS.SECURITIES.GENERAL");
                },
            });

            this.$stateProvider.state("Prices", {
                url: "/Prices",
                templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.prices.html",
                controller: "settingsSecuritiesPricesController as ctrl",
                onEnter: function () {
                    currentContext.set("SETTINGS.SECURITIES.LIST");
                }
            });

            this.$stateProvider.state("AuthorizedShares", {
                url: "/AuthorizedShares?proposed",
                templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.authshares.html",
                controller: "settingsSecuritiesAuthorizedSharesController as ctrl",
                onEnter: function () {
                    currentContext.set("SETTINGS.SECURITIES.SECURITYDETAIL.AUTHORIZEDSHARES");
                }
            });

            this.$stateProvider.state("Splits", {
                url: "/Splits",
                templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.splits.html",
                controller: "settingsSecuritiesSplitsController as ctrl",
                onEnter: function () {
                    currentContext.set("SETTINGS.SECURITIES.SECURITYDETAIL.SPLITS");
                }
            });

            this.$stateProvider.state("BlackoutPeriods", {
                url: "/BlackoutPeriods",
                templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.blackoutperiods.html",
                controller: "settingsSecuritiesBlackoutPeriodsController as ctrl",
                onEnter: function () {
                    currentContext.set("SETTINGS.SECURITIES.SECURITYDETAIL.BLACKOUTPERIODS");
                }
            });

            this.$stateProvider.state("DEU", {
                url: "/DEU",
                templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.deu.html",
                controller: "settingsSecuritiesDEUController as ctrl",
                onEnter: function () {
                    currentContext.set("SETTINGS.SECURITIES.SECURITYDETAIL.DEU");
                }
            });

            this.$stateProvider.state("Rights", {
                url: "/Rights?proposed",
                templateUrl: "/EM/Areas/Settings/Angular/Securities/settings.securities.tmpl.rights.html",
                controller: "SettingsSecuritiesRightsController as ctrl",
                onEnter: function () {
                    currentContext.set("SETTINGS.SECURITIES.SECURITYDETAIL.RIGHTS");
                }
            });
        }
    }

    (function () {
        angular.module('settings.securities')
            .config(($stateProvider, $urlRouterProvider) =>
                new SettingsSecuritiesRouter($stateProvider, $urlRouterProvider));
    })();
}
