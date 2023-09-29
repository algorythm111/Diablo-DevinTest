(function () {
    'use strict';

    angular.module("settings.dashboardEditor").controller("settingsDashboardEditorHeaderController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "uiAlertsService", "$localStorage"];
    function headerControlFunction($scope, uiAlertsService, $localStorage) {
        var me = this;
        me.alerts = uiAlertsService.alerts;
    }

})();