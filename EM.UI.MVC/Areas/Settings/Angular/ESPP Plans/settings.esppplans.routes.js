(function() {
    "use strict";

    angular.module("settings.esppplans").config(routeConfig);


    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];

    function routeConfig($stateProvider, $urlRouterProvider) {
        //default route
        //$urlRouterProvider.when("", "plans");
        $urlRouterProvider.otherwise('plans');

        $stateProvider.state("plans",
            {
                url: "/plans",
                templateUrl: '/EM/Areas/Settings/Angular/ESPP Plans/settings.esppplans.tmpl.list.html',
                controller: "settingsEsppPlanController as ctrl",
                onEnter: function () {
                    currentContext.set('SETTINGS.ESPPPLANS');
                }
            });
      
      $stateProvider.state('Profile',
           {
            url: '/Profile',
            templateUrl: '/EM/Areas/Settings/Angular/ESPP Plans/settings.esppplans.tmpl.profile.html',
            controller: 'settingsESPPPlansProfileController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.ESPPPLANS.ESPPPLANDETAILS.PROFILE');
            }
        });

        $stateProvider.state('Accounting', {
            url: '/Accounting',
            templateUrl: '/EM/Areas/Settings/Angular/ESPP Plans/settings.esppplans.tmpl.accounting.html',
            controller: 'settingsESPPPlansAccountingController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.ESPPPLANS.ESPPPLANDETAILS.ACCOUNTING');
            }
        });

        $stateProvider.state('FMV', {
            url: '/FMV',
            templateUrl: '/EM/Areas/Settings/Angular/ESPP Plans/settings.esppplans.tmpl.fmv.html',
            controller: 'settingsESPPPlansFMVController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.ESPPPLANS.ESPPPLANDETAILS.FMV');
            }
        });

        $stateProvider.state('ElectionSettings', {
            url: '/ElectionSettings',
            templateUrl: '/EM/Areas/Settings/Angular/ESPP Plans/settings.esppplans.tmpl.electionsettings.html',
            controller: 'settingsESPPPlansElectionSettingsController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.ESPPPLANS.ESPPPLANDETAILS.ELECTIONSETTINGS');
            }
        });

        $stateProvider.state('ReserveShares', {
            url: '/ReserveShares',
            templateUrl: '/EM/Areas/Settings/Angular/ESPP Plans/settings.esppplans.tmpl.reserveshares.html',
            controller: 'settingsESPPPlansReserveSharesController as ctrl',
            onEnter: function () {
                currentContext.set('SETTINGS.ESPPPLANS.ESPPPLANDETAILS.RESERVESHARES');
            }
        });
    }
})();