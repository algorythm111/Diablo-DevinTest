"use strict";
(function () {
    'use strict';
    angular
        .module('sessionProfile')
        .config(routeConfig);
    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {
        // default route
        $urlRouterProvider.when('', 'startProfileSetup');
        $stateProvider.state('startProfileSetup', {
            url: '/startProfileSetup',
            templateUrl: '/EM/Areas/SessionProfile/Angular/sessionProfile.tmpl.startProfileSetup.html',
            controller: 'profileCtrl as ctrl'
        });
        $stateProvider.state('roleSelection', {
            url: '/roleSelection',
            templateUrl: '/EM/Areas/SessionProfile/Angular/sessionProfile.tmpl.roleSelection.html',
            controller: 'profileCtrl as ctrl'
        });
        $stateProvider.state('companySelection', {
            url: '/companySelection',
            templateUrl: '/EM/Areas/SessionProfile/Angular/sessionProfile.tmpl.companySelection.html',
            controller: 'profileCtrl as ctrl'
        });
        $stateProvider.state('proxyCompanySelection', {
            url: '/proxyCompanySelection',
            templateUrl: '/EM/Areas/SessionProfile/Angular/sessionProfile.tmpl.proxyCompanySelection.html',
            controller: 'profileCtrl as ctrl'
        });
        $stateProvider.state('proxyEquityholderSelection', {
            url: '/proxyEquityholderSelection',
            templateUrl: '/EM/Areas/SessionProfile/Angular/sessionProfile.tmpl.proxyEquityholderSelection.html',
            controller: 'profileCtrl as ctrl'
        });
    }
})();
//# sourceMappingURL=sessionProfile.route.js.map