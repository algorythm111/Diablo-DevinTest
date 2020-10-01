namespace admin.analytics {
    (function () {
        angular.module("admin.analytics")
            .controller("adminAnalyticsDetailController", ctrlFn);

        //Injection notation needed for proper minification
        ctrlFn.$inject = ["analyticsSvc", "analyticsGatewaySvc", "$scope", "$location", "$uibModal", "$log", "$localStorage", "uiAlertsService", "$q"];
        function ctrlFn(analyticsSvc, analyticsGatewaySvc, $scope, $location, $uibModal, $log, $localStorage, uiAlertsService, $q) {
            var vm = this;

            uiAlertsService.clearAlerts();

            vm.actionList = [
            ];
        }
    })();

}
