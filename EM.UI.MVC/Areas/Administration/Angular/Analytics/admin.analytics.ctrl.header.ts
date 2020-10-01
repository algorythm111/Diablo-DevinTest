namespace admin.analytics {
  (function () {
    angular.module("admin.analytics")
      .controller("adminAnalyticsHeaderController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["analyticsSvc", "analyticsGatewaySvc", "$scope", "$location", "$uibModal", "$log", "$localStorage", "uiAlertsService", "$q"];
    function ctrlFn(analyticsSvc, analyticsGatewaySvc, $scope, $location, $uibModal, $log, $localStorage, uiAlertsService, $q) {
      var vm = this;
      
      uiAlertsService.clearAlerts();

      // TODO: Read from DB
      vm.accessibleMenus = [
        'ADMINISTRATION.ANALYTICS.OUTCOMESCENARIOS',
        'ADMINISTRATION.ANALYTICS.WATERFALLANALYSIS',
        'ADMINISTRATION.ANALYTICS.MANAGEMENTCARVEOUT'
      ];
    }
  })();

}
