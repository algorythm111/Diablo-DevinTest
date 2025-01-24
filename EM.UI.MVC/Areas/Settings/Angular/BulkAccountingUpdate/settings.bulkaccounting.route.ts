(function () {
    'use strict';

    angular
        .module('settings.bulkAccountingUpdate')
        .config(routeConfig);

    routeConfig.$inject = ["$stateProvider", "$urlRouterProvider"];
    function routeConfig($stateProvider: ng.ui.IStateProvider, $urlRouterProvider: ng.ui.IUrlRouterProvider) {

        $stateProvider.state("expenseOverride",
            {
                url: "/expenseOverrides",
                templateUrl: '/EM/Areas/Settings/Angular/BulkAccountingUpdate/ExpenseOverrides/settings.bulkaccounting.tmpl.expenseOverride.html',
                controller: "expenseOverrideController as ctrl",
                onEnter: function () {
                    currentContext.set('SETTINGS.BULKACCOUNTINGUPDATE.EXPENSEOVERRIDE');
                }
            });

        $stateProvider.state("grantInfo",
            {
                url: "/grantInfo",
                templateUrl: '/EM/Areas/Settings/Angular/BulkAccountingUpdate/GrantInfos/settings.bulkaccounting.tmpl.grantInfo.html',
                controller: "grantInfoController as ctrl",
                onEnter: function () {
                    currentContext.set('SETTINGS.BULKACCOUNTINGUPDATE.GRANTINFO');
                }
            });
    }
})();    