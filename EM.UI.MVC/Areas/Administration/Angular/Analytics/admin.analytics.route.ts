namespace admin.analytics {

    class AdminAnalyticsRouter {
        constructor(
            $stateProvider,
            $urlRouterProvider
        ) {
            //set default state

            $urlRouterProvider.when('', 'OutcomeScenarios');

            // default route
            this.setOutcomeScenarioRoutes($stateProvider);
            this.setManagementCarveOutRoutes($stateProvider);
            this.setWaterfallAnalysisRoutes($stateProvider);
        }

        private setOutcomeScenarioRoutes($stateProvider) {
            $stateProvider.state('OutcomeScenarios', {
                url: '/OutcomeScenarios',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/OutcomeScanario/admin.analytics.outcome-scenario.list.tmpl.html',
                controller: 'adminAnalyticsOutcomeScenariosController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS');
                }
            });

            $stateProvider.state('NewOutcomeScenario', {
                url: '/NewScenario',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/OutcomeScanario/admin.analytics.outcome-scenario.detail.tmpl.html',
                controller: 'adminAnalyticsOutcomeScenarioDetailController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS');
                }
            });

            $stateProvider.state('EditOutcomeScenario', {
                url: '/Scenario/:id',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/OutcomeScanario/admin.analytics.outcome-scenario.detail.tmpl.html',
                controller: 'adminAnalyticsOutcomeScenarioDetailController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS');
                }
            });
        }

        private setManagementCarveOutRoutes($stateProvider) {
            $stateProvider.state('ManagementCarveOut', {
                url: '/ManagementCarveOut',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/CarveOut/admin.analytics.tmpl.carveout.list.html',
                controller: 'AdminAnalyticsCarveOutListController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.MANAGEMENTCARVEOUT');
                }
            });

            $stateProvider.state('NewCarveOut', {
                url: '/NewCarveOut',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/CarveOut/admin.analytics.tmpl.carveout.detail.html',
                controller: 'AdminAnalyticsCarveOutDetailController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.MANAGEMENTCARVEOUT');
                }
            });
        }

        private setWaterfallAnalysisRoutes($stateProvider) {
            $stateProvider.state('WaterfallAnalysis', {
                url: '/WaterfallAnalysis',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/RunWaterfallAnalysis/admin.analytics.tmpl.runwaterfallanalysis.html',
                controller: 'adminAnalyticsWaterfallAnalysisController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.WATERFALLANALYSIS');
                }
            });
        }

    }
    (function () {

        angular.module('admin.analytics').config(($stateProvider, $urlRouterProvider) => new AdminAnalyticsRouter($stateProvider, $urlRouterProvider));

        AdminAnalyticsRouter.$inject = ['$stateProvider', '$urlRouterProvider'];
    })();
}
