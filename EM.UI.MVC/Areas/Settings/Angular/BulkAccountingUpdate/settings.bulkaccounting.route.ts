namespace Settings.BulkAccountingUpdate {
    'use strict';
    
    const clientBaseUrl = "/Settings/BulkAccountingUpdate/BulkUpdate";

    const routeMapping = [
        { url: 'GrantInfo', route: 'SETTINGS.BULKACCOUNTINGUPDATE.GRANTINFO'},
        { url: 'CancellationExpenseTreatment', route: 'SETTINGS.BULKACCOUNTINGUPDATE.CANCELLATIONEXPENSETREATMENT'},
        { url: 'ExpenseOverrides', route: 'SETTINGS.BULKACCOUNTINGUPDATE.EXPENSEOVERRIDE'},
        { url: 'FairValueOverride', route: 'SETTINGS.BULKACCOUNTINGUPDATE.FAIRVALUEOVERRIDES'},
        { url: 'ForfeitureRateOverride', route: 'SETTINGS.BULKACCOUNTINGUPDATE.FORFEITURERATEOVERRIDE'},
        { url: 'ServicePeriodOverride', route: 'SETTINGS.BULKACCOUNTINGUPDATE.SERVICEPERIODOVERRIDES'}
    ];

    export class RouteConfig {
        static $inject = ["$stateProvider", "$urlRouterProvider"];

        constructor(
            private readonly $stateProvider: ng.ui.IStateProvider,
            private readonly $urlRouterProvider: ng.ui.IUrlRouterProvider
        ) {
            this.configureRoutes();
            
            if(window.location.href.indexOf(clientBaseUrl) > -1)
            {
                var localStorageProfile = JSON.parse(window.localStorage["ngStorage-userProfileLocal"]);        
                let defaultRoute: string = '';
                for (let x of routeMapping) {
                    if (localStorageProfile && localStorageProfile.accessibleMenus.indexOf(x.route) > -1) {
                        defaultRoute = x.url;
                        break;  // This will exit the loop once defaultRoute is set
                    }
                }
    
                if(defaultRoute !== '')
                {        
                    $urlRouterProvider.when("", defaultRoute);
                }
            }
        }

        private configureRoutes(): void {
            this.$stateProvider.state("ExpenseOverride", {
                url: "/ExpenseOverrides",
                templateUrl: '/EM/Areas/Settings/Angular/BulkAccountingUpdate/ExpenseOverrides/settings.bulkaccounting.tmpl.expenseOverride.html',
                controller: "expenseOverrideController as ctrl",
                onEnter: () => {
                    currentContext.set('SETTINGS.BULKACCOUNTINGUPDATE.EXPENSEOVERRIDE');
                }
            });

            this.$stateProvider.state("GrantInfo",
                {
                    url: "/GrantInfo",
                    templateUrl: '/EM/Areas/Settings/Angular/BulkAccountingUpdate/GrantInfos/settings.bulkaccounting.tmpl.grantInfo.html',
                    controller: "grantInfoController as ctrl",
                    onEnter: function () {
                        currentContext.set('SETTINGS.BULKACCOUNTINGUPDATE.GRANTINFO');
                    }
                });

            this.$stateProvider.state("ServicePeriodOverride",
                {
                    url: "/ServicePeriodOverride",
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
            this.$stateProvider.state("CancellationExpenseTreatment",
                {
                    url: "/CancellationExpenseTreatment",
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
