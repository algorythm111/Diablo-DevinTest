namespace admin.analytics {
    (function () {

        angular.module('admin.analytics').config(routeConfig);

        routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
        function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {

            // default route
            $urlRouterProvider.when("", "Analytics");

            $stateProvider.state('Analytics', {
                url: '/Analytics',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/admin.analytics.tmpl.html',
                controller: 'adminAnalyticsController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS');
                }
            });

            $stateProvider.state('CarveOuts', {
                url: '/CarveOuts',
                templateUrl: '/EM/Areas/Administration/Angular/Analitics/CarveOut/admin.analytics.tmpl.carveout.list.html',
                controller: 'adminAnalyticsCarveOutListController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.CARVEOUT.LIST');
                }
            });

            $stateProvider.state('CarveOuts.Details', {
                url: '/Details/:id',
                views: {
                    "main@CarveOuts": {
                        templateUrl: '/EM/Areas/Administration/Angular/Analytics/CarveOut/admin.analytics.tmpl.carveout.detail.html',
                        controller: 'adminAnalyticsCarveOutDetailController as ctrl'
                    }
                },
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.CARVEOUT.DETAILS');
                }
            });
        }
    })();
}