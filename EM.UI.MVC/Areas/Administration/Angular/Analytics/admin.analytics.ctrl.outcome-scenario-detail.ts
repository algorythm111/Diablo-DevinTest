namespace admin.analytics {
  (function () {
    angular.module("admin.analytics")
      .controller("adminAnalyticsOutcomeScenarioDetailController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["analyticsSvc", "analyticsGatewaySvc", "$scope", "$state", "$uibModal", "$log", "$localStorage", "uiAlertsService", "$q"];
    function ctrlFn(analyticsSvc, analyticsGatewaySvc, $scope, $state, $uibModal, $log, $localStorage, uiAlertsService, $q) {
      var vm = this;

      uiAlertsService.clearAlerts();

      vm.scenarioId = $state.params.id;

    }
  })();

}
