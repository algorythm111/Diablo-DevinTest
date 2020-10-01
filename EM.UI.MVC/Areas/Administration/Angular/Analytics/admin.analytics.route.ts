namespace admin.analytics {
    (function () {

        angular.module('admin.analytics').config(routeConfig);

        routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
        function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {

            //set default state

            // default route
            $urlRouterProvider.when("", "OutcomeScenarios");

            $stateProvider.state('OutcomeScenarios', {
                url: '/OutcomeScenarios',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/admin.analytics.outcome-scenarios.tmpl.html',
                controller: 'adminAnalyticsOutcomeScenariosController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS');
                }
            });

            $stateProvider.state('NewOutcomeScenario', {
                url: '/NewScenario',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/admin.analytics.outcome-scenario-detail.tmpl.html',
                controller: 'adminAnalyticsOutcomeScenarioDetailController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS');
                }
            });

            $stateProvider.state('EditOutcomeScenario', {
                url: '/Scenario/:id',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/admin.analytics.outcome-scenario-detail.tmpl.html',
                controller: 'adminAnalyticsOutcomeScenarioDetailController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS');
                }
            });

            $stateProvider.state('ManagementCarveOut', {
                url: '/ManagementCarveOut',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/CarveOut/admin.analytics.tmpl.carveout.list.html',
                controller: 'adminAnalyticsCarveOutListController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.MANAGEMENTCARVEOUT');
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
                    currentContext.set('ADMINISTRATION.ANALYTICS.MANAGEMENTCARVEOUT.DETAILS');
                }
            });
        }
    })();
}
