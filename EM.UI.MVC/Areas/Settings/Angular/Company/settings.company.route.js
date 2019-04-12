(function() {
    'use strict';

    angular
   .module('settings.company')
   .config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {

        // default route
        $urlRouterProvider.when('', 'General');

        $stateProvider
            .state('General',
            {
                url: '/General',
                templateUrl: '/EM/Areas/Settings/Angular/Company/settings.company.tmpl.general.html',
                controller: 'settingsCompanyGeneral as ctrl',
                onEnter: function () {
                    currentContext.set('SETTINGS.COMPANY.GENERAL');
                }
            })
            .state('BrokerList',
            {
                url: '/BrokerList',
                templateUrl: '/EM/Areas/Settings/Angular/Company/settings.company.tmpl.brokerlist.html',
                controller: 'settingsCompanyBrokerListController as ctrl',
                onEnter: function () {
                    currentContext.set('SETTINGS.COMPANY.BROKER');
                }
            })
            .state('ConfigureParticipantPortal',
            {
                url: '/ConfigureParticipantPortal',
                templateUrl: '/EM/Areas/Settings/Angular/Company/settings.company.tmpl.configpptportal.html',
                controller: 'settingsCompanyConfigPPTPortalController as ctrl',
                onEnter: function () {
                    currentContext.set('SETTINGS.COMPANY.CONFIGUREPARTICIPANTPORTAL');
                }
            });
    }

})();