namespace admin.analytics {

    class AdminAnalyticsRouter {

        static readonly $inject = ['$stateProvider', '$urlRouterProvider'];

        constructor(
            private $stateProvider,
            private $urlRouterProvider
        ) {
            //set default state

            $urlRouterProvider.when('', 'OutcomeScenarios');

            // default route
            this.setOutcomeScenarioRoutes();
            this.setManagementCarveOutRoutes();
            this.setCarveOutAllocationRoutes()
        }

        private setOutcomeScenarioRoutes() {
            this.$stateProvider.state('OutcomeScenarios', {
                url: '/OutcomeScenarios',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/OutcomeScanario/admin.analytics.outcome-scenario.list.tmpl.html',
                controller: 'adminAnalyticsOutcomeScenariosController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS');
                }
            });

            this.$stateProvider.state('NewOutcomeScenario', {
                url: '/NewScenario',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/OutcomeScanario/admin.analytics.outcome-scenario.detail.tmpl.html',
                controller: 'adminAnalyticsOutcomeScenarioDetailController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS');
                }
            });

            this.$stateProvider.state('EditOutcomeScenario', {
                url: '/Scenario/:id',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/OutcomeScanario/admin.analytics.outcome-scenario.detail.tmpl.html',
                controller: 'adminAnalyticsOutcomeScenarioDetailController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS');
                }
            });
        }

        private setManagementCarveOutRoutes() {
            this.$stateProvider.state('ManagementCarveOut', {
                url: '/ManagementCarveOut',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/CarveOut/admin.analytics.tmpl.carveout.list.html',
                controller: 'AdminAnalyticsCarveOutListController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.MANAGEMENTCARVEOUT');
                }
            });

            this.$stateProvider.state('NewCarveOut', {
                url: '/NewCarveOut',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/CarveOut/admin.analytics.tmpl.carveout.detail.html',
                controller: 'AdminAnalyticsCarveOutDetailController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.MANAGEMENTCARVEOUT');
                }
            });
        }

        private setCarveOutAllocationRoutes() {
            this.$stateProvider.state('CarveOutAllocation', {
                url: '/CarveOutAllocation',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/CarveOut/admin.analytics.tmpl.carveout-allocation.list.html',
                controller: 'AdminAnalyticsCarveOutAllocationListController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.CARVEOUTALLOCATION');
                }
            });

            this.$stateProvider.state('ParticipantSelection', {
                url: '/ParticipantSelection',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/CarveOut/admin.analytics.tmpl.participant-selection.html',
                controller: 'AdminAnalyticsParticipantSelectionController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.CARVEOUTALLOCATION');
                }
            });

            this.$stateProvider.state('AllocationDetails', {
                url: '/AllocationDetails',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/CarveOut/admin.analytics.tmpl.allocation-details.html',
                controller: 'AdminAnalyticsAllocationDetailsController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.CARVEOUTALLOCATION');
                }
            });

            this.$stateProvider.state('AllocationConfirmation', {
                url: '/AllocationConfirmation',
                templateUrl: '/EM/Areas/Administration/Angular/Analytics/CarveOut/admin.analytics.tmpl.allocation-confirmation.html',
                controller: 'AdminAnalyticsAllocationConfirmationController as ctrl',
                onEnter: function () {
                    currentContext.set('ADMINISTRATION.ANALYTICS.CARVEOUTALLOCATION');
                }
            });
        }

    }
    (function () {

        angular.module('admin.analytics').config(($stateProvider, $urlRouterProvider) => new AdminAnalyticsRouter($stateProvider, $urlRouterProvider));

    })();
}
