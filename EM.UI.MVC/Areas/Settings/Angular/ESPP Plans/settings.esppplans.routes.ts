(function() {
    "use strict";

    angular.module("settings.esppplans").config(routeConfig);

    const clientListUrl = "/Settings/EsppPlans/Index";
    const clientDetailUrl = "/Settings/EsppPlans/Detail";

    const routeMapping = [
        { url: 'Profile', route: 'SETTINGS.ESPPPLANS.ESPPPLANDETAILS.PROFILE'},
        { url: 'Accounting', route: 'SETTINGS.ESPPPLANS.ESPPPLANDETAILS.ACCOUNTING'},
        { url: 'FMV', route: 'SETTINGS.ESPPPLANS.ESPPPLANDETAILS.FMV'},
        { url: 'ElectionSettings', route: 'SETTINGS.ESPPPLANS.ESPPPLANDETAILS.ELECTIONSETTINGS'},
        { url: 'ReserveShares', route: 'SETTINGS.ESPPPLANS.ESPPPLANDETAILS.RESERVESHARES'}     
    ];
        
    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];

    function routeConfig($stateProvider, $urlRouterProvider) {
        //default route
        if(window.location.href.indexOf(clientListUrl) > -1) {
            $urlRouterProvider.when("", "plans");
        }
        else if(window.location.href.indexOf(clientDetailUrl) > -1) {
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