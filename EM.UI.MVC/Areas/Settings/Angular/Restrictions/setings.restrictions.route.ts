(function () {
    'use strict';

    angular
        .module('settings.restrictions')
        .config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {

        // default route
        $urlRouterProvider.when('', 'apply');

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