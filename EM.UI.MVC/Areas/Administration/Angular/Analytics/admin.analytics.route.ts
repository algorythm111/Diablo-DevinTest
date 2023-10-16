namespace admin.analytics {

    class AdminAnalyticsRouter {
        static readonly $inject = ["$stateProvider", "$urlRouterProvider"];

        constructor($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {
            this.setOutcomeScenarioRoutes($stateProvider);
            this.setManagementCarveOutRoutes($stateProvider);
            this.setCarveOutAllocationRoutes($stateProvider);
            this.setWaterfallAnalysisRoutes($stateProvider);

            $urlRouterProvider.when("", "OutcomeScenarios");
        }

        private setOutcomeScenarioRoutes($stateProvider: ng.ui.IStateProvider) {
            $stateProvider.state("OutcomeScenarios", {
                url: "/OutcomeScenarios",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/OutcomeScenario/OutcomeScenarioList/admin.analytics.outcome-scenario.list.tmpl.html",
                controller: "adminAnalyticsOutcomeScenariosController as ctrl",
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS");
                }
            });

            $stateProvider.state("NewOutcomeScenario", {
                url: "/NewScenario",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/OutcomeScenario/OutcomeScenarioDetail/admin.analytics.outcome-scenario.detail.tmpl.html",
                controller: "adminAnalyticsOutcomeScenarioDetailController as ctrl",
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS");
                }
            });

            $stateProvider.state("NewPIUOutcomeScenario", {
                url: "/NewPIUScenario",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/OutcomeScenario/OutcomeScenarioDetail/admin.analytics.outcome-scenario.detail.tmpl.html",
                controller: "adminAnalyticsOutcomeScenarioDetailController as ctrl",
                resolve: {
                    type: () => OutcomeScenarioType.PIU
                },
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS");
                }
            });

            $stateProvider.state("EditOutcomeScenario", {
                url: "/Scenario/:id",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/OutcomeScenario/OutcomeScenarioDetail/admin.analytics.outcome-scenario.detail.tmpl.html",
                controller: "adminAnalyticsOutcomeScenarioDetailController as ctrl",
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS");
                }
            });

            $stateProvider.state("EditPIUOutcomeScenario", {
                url: "/PIUScenario/:id",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/OutcomeScenario/OutcomeScenarioDetail/admin.analytics.outcome-scenario.detail.tmpl.html",
                controller: "adminAnalyticsOutcomeScenarioDetailController as ctrl",
                resolve: {
                    type: () => OutcomeScenarioType.PIU
                },
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS");
                }
            });

            $stateProvider.state("Reports", {
                url: "/Reports",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/OutcomeScenario/Reports/admin.analytics.outcome-scenario.reports.tmpl.html",
                controller: "adminAnalyticsOutcomeScenarioReportsController as ctrl",
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS");
                }
            });
        }

        private setManagementCarveOutRoutes($stateProvider: ng.ui.IStateProvider) {
            $stateProvider.state("ManagementCarveOut", {
                url: "/ManagementCarveOut",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/CarveOut/CarveOutList/admin.analytics.tmpl.carveout.list.html",
                controller: "AdminAnalyticsCarveOutListController as ctrl",
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.MANAGEMENTCARVEOUT");
                }
            });

            $stateProvider.state("NewCarveOut", {
                url: "/NewCarveOut",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/CarveOut/CarveOutDetail/admin.analytics.tmpl.carveout.detail.html",
                controller: "AdminAnalyticsCarveOutDetailController as ctrl",
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.MANAGEMENTCARVEOUT");
                }
            });

            $stateProvider.state("EditCarveOut", {
                url: "/CarveOut/:id",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/CarveOut/CarveOutDetail/admin.analytics.tmpl.carveout.detail.html",
                controller: "AdminAnalyticsCarveOutDetailController as ctrl",
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.MANAGEMENTCARVEOUT");
                }
            });
        }

        private setCarveOutAllocationRoutes($stateProvider: ng.ui.IStateProvider) {
            $stateProvider.state("CarveOutAllocation", {
                url: "/CarveOutAllocation",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/CarveOut/CarveOutAllocationList/admin.analytics.tmpl.carveout-allocation.list.html",
                controller: "AdminAnalyticsCarveOutAllocationListController as ctrl",
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.CARVEOUTALLOCATION");
                }
            });

            $stateProvider.state("ParticipantSelection", {
                url: "/ParticipantSelection",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/CarveOut/ParticipantSelection/admin.analytics.tmpl.participant-selection.html",
                controller: "AdminAnalyticsParticipantSelectionController as ctrl",
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.CARVEOUTALLOCATION");
                }
            });

            $stateProvider.state("AllocationDetails", {
                url: "/AllocationDetails",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/CarveOut/AllocationDetails/admin.analytics.tmpl.allocation-details.html",
                controller: "AdminAnalyticsAllocationDetailsController as ctrl",
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.CARVEOUTALLOCATION");
                }
            });

            $stateProvider.state("AllocationConfirmation", {
                url: "/AllocationConfirmation",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/CarveOut/AllocationConfirmation/admin.analytics.tmpl.allocation-confirmation.html",
                controller: "AdminAnalyticsAllocationConfirmationController as ctrl",
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.CARVEOUTALLOCATION");
                }
            });

            $stateProvider.state("CarveOutAllocationEdit", {
                url: "/Allocation/:id",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/CarveOut/AllocationEditPage/admin.analytics.allocation-edit-page.tmpl.html",
                controller: "AdminAnalyticsAllocationEditPageController as ctrl",
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.CARVEOUTALLOCATION");
                }
            });
        }

        private setWaterfallAnalysisRoutes($stateProvider: ng.ui.IStateProvider) {
            $stateProvider.state("WaterfallAnalysis", {
                url: "/WaterfallAnalysis",
                templateUrl: "/EM/Areas/Administration/Angular/Analytics/WaterfallAnalysis/RunWaterfallAnalysis/admin.analytics.tmpl.runwaterfallanalysis.html",
                controller: "adminAnalyticsWaterfallAnalysisController as ctrl",
                onEnter: function () {
                    currentContext.set("ADMINISTRATION.ANALYTICS.WATERFALLANALYSIS");
                }
            });
        }

    }

    analyticsModule.config(
        [
            '$stateProvider',
            '$urlRouterProvider',
            ($stateProvider, $urlRouterProvider) => new AdminAnalyticsRouter($stateProvider, $urlRouterProvider)
        ]
    );
}
