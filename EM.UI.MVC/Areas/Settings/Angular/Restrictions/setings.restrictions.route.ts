(function () {
    'use strict';

    angular
        .module('settings.restrictions')
        .config(routeConfig);
        
    const clientBaseUrl = "/Settings/Restrictions/Index";
    
    const routeMapping = [
        { url: 'apply', route: 'SETTINGS.RESTRICTIONS.APPLY'},
        { url: 'masking', route: 'SETTINGS.RESTRICTIONS.MASKING'},
        { url: 'filtering', route: 'SETTINGS.RESTRICTIONS.FILTERING'},
        { url: 'reportRestriction', route: 'SETTINGS.RESTRICTIONS.REPORTRESTRICTION'}
    ];

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {
        
        // default route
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

            if(defaultRoute !== '') {        
                $urlRouterProvider.when("", defaultRoute);
            }
        }

        $stateProvider.state("masking",
            {
                url: "/masking",
                templateUrl: '/EM/Areas/Settings/Angular/Restrictions/Masking/settings.restrictions.tmpl.masking.html',
                controller: "maskingController as ctrl",
                onEnter: function () {
                    currentContext.set('SETTINGS.RESTRICTIONS.MASKING');
                }
            })
            .state("filtering",
                {
                    url: "/filtering",
                    templateUrl: '/EM/Areas/Settings/Angular/Restrictions/Filtering/settings.restrictions.tmpl.filtering.html',
                    controller: "filteringController as ctrl",
                    onEnter: function () {
                        currentContext.set('SETTINGS.RESTRICTIONS.FILTERING');
                    }
                })
            .state("apply",
                {
                    url: "/apply",
                    templateUrl: '/EM/Areas/Settings/Angular/Restrictions/ApplyRestrictions/settings.restrictions.tmpl.apply-restrictions.html',
                    controller: "applyRestrictionsController as ctrl",
                    onEnter: function () {
                        currentContext.set('SETTINGS.RESTRICTIONS.APPLY');
                    }
                });
        $stateProvider.state("reportRestriction",
            {
                url: "/reportRestriction",
                templateUrl: '/EM/Areas/Settings/Angular/Restrictions/ReportRestriction/settings.restrictions.tmpl.reportRestriction.html',
                controller: "reportRestrictionController as ctrl",
                onEnter: function () {
                    currentContext.set('SETTINGS.RESTRICTIONS.REPORTRESTRICTION');
                }
            });
    }
})();    