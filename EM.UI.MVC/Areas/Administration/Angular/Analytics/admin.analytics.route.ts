(function() {
    angular.module('admin.analytics').config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {

        //set default state

        // default route
        $urlRouterProvider.when("", "CarveOuts");

        $stateProvider.state('CarveOuts', {
            url: '/CarveOuts',
            templateUrl: '/EM/Areas/Administration/Angular/Analitics/CarveOuts/admin.analytics.tmpl.carveout.list.html',
            controller: 'adminAnalyticsCarveOutListController as ctrl',
            onEnter: function () {
                currentContext.set('ADMINISTRATION.ANALYTICS.CARVEOUTS.LIST');
            }
        });

        $stateProvider.state('CarveOuts.Details',
            {
                url: '/Details/:id',
                views: {
                    "main@CarveOuts": {
                        templateUrl: '/EM/Areas/Administration/Angular/Analytics/CarveOuts/admin.analytics.tmpl.carveout.detail.html',
                        controller: 'adminAnalyticsCarveOutDetailController as ctrl'
                    }
                },
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.CARVEOUTS.DETAILS');
                }
            });
    }
})();