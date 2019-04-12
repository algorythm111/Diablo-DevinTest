(function() {
    'use strict';

    angular.module("settings.accounting").controller("settingsAccountingHeaderController", headerControlFunction);

    headerControlFunction.$inject = ["accountingSvc", "$scope", "uiAlertsService", "$localStorage"];
    function headerControlFunction(accountingSvc, $scope, uiAlertsService, $localStorage) {
        var me = this;
        me.accountingService = accountingSvc;
        me.accountingService.isInitialized.initialized = true;
        me.alerts = uiAlertsService.alerts;

        if (!$localStorage["userProfileLocal"]) {
            $localStorage["userProfileLocal"] = {};
        }
        me.localStorage = $localStorage["userProfileLocal"];
        me.accessibleMenus = me.localStorage["accessibleMenus"];
        me.currentContext = window.currentContext;

        // everything in here relates to UTC Recharge Details at this time (11/6/2018)
        me.actionList = [
            {
                displayName: "Delete Selected Market Values",
                action: me.accountingService.delMktValAction
            },
            {
                displayName: "Add New Market Value",
                action: me.accountingService.newMktValAction
            },
            {
                displayName: "Delete Selected Country Rule",
                action: me.accountingService.delCountryRuleAction
            },
            {
                displayName: "Add new Country Rule",
                action: me.accountingService.newCountryRuleAction
            }
        ];
    }

})();