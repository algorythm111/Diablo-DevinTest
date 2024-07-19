(function() {
    'use strict';

    angular
      .module('settings.plans')
      .config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {

        // default route
        $urlRouterProvider.when('', 'Profile');
        
        $stateProvider.state('Profile', {
            url: '/Profile',
            templateUrl: '/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.profile.html',
            controller: 'settingsPlansProfileController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.PLANS.PLANDETAILS.GENERAL');
            }
        });

        $stateProvider.state('Accounting', {
            url: '/Accounting',
            templateUrl: '/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.accounting.html',
            controller: 'settingsPlansAccountingController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.PLANS.PLANDETAILS.ACCOUNTING');
            }
        });

        $stateProvider.state('FMV', {
            url: '/FMV',
            templateUrl: '/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.fmv.html',
            controller: 'settingsPlansFMVController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.PLANS.PLANDETAILS.FMV');
            }
        });

        $stateProvider.state('RetirementEligibility', {
            url: '/RetirementEligibility',
            templateUrl: '/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.retirementEligibility.html',
            controller: 'settingsPlansReController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.PLANS.PLANDETAILS.RETIREMENTELIGIBILITY');
            }
        });

        $stateProvider.state('Rounding', {
            url: '/Rounding',
            templateUrl: '/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.rounding.html',
            controller: 'settingsPlansRoundingController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.PLANS.PLANDETAILS.ROUNDING');
            }
        });

        $stateProvider.state('DividendEquivalents', {
            url: '/DividendEquivalents',
            templateUrl: '/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.dividendEquivalents.html',
            controller: 'settingsPlansDEUController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.PLANS.PLANDETAILS.DIVIDENDEQUIVALENTS');
            }
        });

        $stateProvider.state('Transactions', {
            url: '/Transactions',
            templateUrl: '/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.transactions.html',
            controller: 'settingsPlansTransactionsController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.PLANS.PLANDETAILS.TRANSACTIONS');
            }
        });

        $stateProvider.state('Termination', {
            url: '/Termination',
            templateUrl: '/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.termination.html',
            controller: 'settingsPlansTerminationController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.PLANS.PLANDETAILS.TERMINATION');
            }
        });

        $stateProvider.state('ProfitInterest', {
            url: "/ProfitInterest",
            templateUrl: '/EM/Areas/Settings/Angular/Plans/settings.plans.tmpl.profitInterest.html',
            controller: 'settingsPlansProfitInterestController as ctrl',
            onEnter: function() {
                currentContext.set('SETTINGS.PLANS.PLANDETAILS.PROFITINTEREST');
            }
        });

        $stateProvider.state('Rights', {
            url: "/Rights",
            templateUrl: '/EM/Areas/Settings/Angular/Plans/rights/settings.plans.tmpl.rights.html',
            controller: 'settingsPlansRightsController as ctrl',
            onEnter: function() {
                currentContext.set('SETTINGS.PLANS.PLANDETAILS.RIGHTS');
            }
        });
    }
})();
