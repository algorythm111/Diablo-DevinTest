(function () {

    angular.module('admin.esppProviders').config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider, $urlRouterProvider) {
        
        // default route
        $urlRouterProvider.when('', 'ProviderList');

        $stateProvider.state('ProviderList', {
            url: '/ProviderList',
            templateUrl: '/EM/Areas/Administration/Angular/ESPPProviders/admin.esppProviders.tmpl.providerList.html',
            controller: 'providerListController as ctrl',
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPPROVIDERS.PROVIDERLIST');
            }
        });

        $stateProvider.state('Configuration', {
            url: '/Configuration',
            templateUrl: '/EM/Areas/Administration/Angular/ESPPProviders/admin.esppProviders.tmpl.configuration.html',
            controller: 'configurationController as ctrl',
            params: {
                providerInfo: null
            },
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPPROVIDERS.CONFIGURATION');
            }
        });

        $stateProvider.state('TransferList', {
            url: '/TransferList',
            templateUrl: '/EM/Areas/Administration/Angular/ESPPProviders/admin.esppProviders.tmpl.transferList.html',
            controller: 'transferListController as ctrl',
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ESPPPROVIDERS.TRANSFERLIST');
            }
        });
    }
})();