namespace Settings.BulkAccountingUpdate {
    'use strict';

    export class RouteConfig {
        static $inject = ["$stateProvider", "$urlRouterProvider"];

        constructor(
            private readonly $stateProvider: ng.ui.IStateProvider,
            private readonly $urlRouterProvider: ng.ui.IUrlRouterProvider
        ) {
            this.configureRoutes();
        }

        private configureRoutes(): void {
            this.$stateProvider.state("expenseOverride", {
                url: "/expenseOverrides",
                templateUrl: '/EM/Areas/Settings/Angular/BulkAccountingUpdate/ExpenseOverrides/settings.bulkaccounting.tmpl.expenseOverride.html',
                controller: "expenseOverrideController as ctrl",
                onEnter: () => {
                    currentContext.set('SETTINGS.BULKACCOUNTINGUPDATE.EXPENSEOVERRIDE');
                }
            });

            this.$stateProvider.state("grantInfo",
                {
                    url: "/grantInfo",
                    templateUrl: '/EM/Areas/Settings/Angular/BulkAccountingUpdate/GrantInfos/settings.bulkaccounting.tmpl.grantInfo.html',
                    controller: "grantInfoController as ctrl",
                    onEnter: function () {
                        currentContext.set('SETTINGS.BULKACCOUNTINGUPDATE.GRANTINFO');
                    }
                });

            this.$stateProvider.state("servicePeriodOverride",
                {
                    url: "/servicePeriodOverride",
                    templateUrl: '/EM/Areas/Settings/Angular/BulkAccountingUpdate/ServicePeriodOverrides/settings.bulkaccounting.serviceperiodoverride.tmpl.list.html',
                    controller: "servicePeriodOverrideController as ctrl",
                    onEnter: function () {
                        currentContext.set('SETTINGS.BULKACCOUNTINGUPDATE.SERVICEPERIODOVERRIDES');
                    }
                });

            this.$stateProvider.state("FairValueOverride",
                {
                    url: "/FairValueOverride",
                    templateUrl: '/EM/Areas/Settings/Angular/BulkAccountingUpdate/FairValueOverrides/settings.bulkaccounting.fairvalueoverride.tmpl.list.html',
                    controller: "fairValueOverrideController as ctrl",
                    onEnter: function () {
                        currentContext.set('SETTINGS.BULKACCOUNTINGUPDATE.FAIRVALUEOVERRIDES');
                    }
                });
            this.$stateProvider.state("cancellationExpenseTreatment",
                {
                    url: "/cancellationExpenseTreatment",
                    templateUrl: '/EM/Areas/Settings/Angular/BulkAccountingUpdate/CancellationExpenseTreatment/settings.bulkaccounting.cancellationexpensetreatment.tmpl.list.html',
                    controller: "cancellationExpenseTreatmentController as ctrl",
                    onEnter: function () {
                        currentContext.set('SETTINGS.BULKACCOUNTINGUPDATE.CANCELLATIONEXPENSETREATMENT');
                    }
                });
            this.$stateProvider.state("ForfeitureRateOverride",
                {
                    url: "/ForfeitureRateOverride",
                    templateUrl: '/EM/Areas/Settings/Angular/BulkAccountingUpdate/ForfeitureRateOverrides/settings.bulkaccounting.forfeitureRateOverride.tmpl.list.html',
                    controller: "forfeitureRateOverrideController as ctrl",
                    onEnter: function () {
                        currentContext.set('SETTINGS.BULKACCOUNTINGUPDATE.FORFEITURERATEOVERRIDE');
                    }
                });
        }

    }

    angular
        .module('settings.bulkAccountingUpdate')
        .config([
            "$stateProvider",
            "$urlRouterProvider",
            ($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) =>
                new RouteConfig($stateProvider, $urlRouterProvider)
        ]);
}
