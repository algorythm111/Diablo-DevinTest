(function() {
    'use strict';

    angular.module("settings.util").controller("utilHeaderController", headerControlFunction);

    headerControlFunction.$inject = ["utilitiesMainSvc", "$scope", "$localStorage"];
    function headerControlFunction(utilitiesMainSvc, $scope, $localStorage) {
        var me = this;
        me.utilitiesMainSvc = utilitiesMainSvc;

        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        me.localStorage = $localStorage["userProfileLocal"];
        me.accessibleMenus = me.localStorage["accessibleMenus"];

        me.showExchageRateTab = userProfile?.foreignExchangeRateEnabled && userProfile?.companyCurrencySettings?.allowMultiCurrency;
    }

})();