namespace admin.analytics {
  (function () {
    angular.module("admin.analytics")
      .controller("adminAnalyticsOutcomeScenariosController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["analyticsSvc", "analyticsGatewaySvc", "$scope", "$location", "$uibModal", "$log", "$localStorage", "uiAlertsService", "$q"];
    function ctrlFn(analyticsSvc, analyticsGatewaySvc, $scope, $location, $uibModal, $log, $localStorage, uiAlertsService, $q) {
      var vm = this;

      uiAlertsService.clearAlerts();

      vm.isLoaded = true;
      vm.pageName = 'Outcome Scenarios';
      vm.spinnerStatus = { active: true };
      vm.selectedItems = [];

      vm.actionList = [
        {
          displayName: 'New Scenario',
          //TODO: Remove array function. (doesn't work now)
          action: () => vm.newScenario(),
          safeForReadOnly: false
        }
      ]

      vm.columnDefs = [
        { field: 'scenarioName', displayName: 'SCENARIO NAME', visible: true },
        { field: 'enterpriseValue', displayName: 'ENTERPRISE VALUE', visible: true },
        { field: 'exitDate', displayName: 'EXIT DATE', visible: true },
        { field: 'ceratedBy', displayName: 'CREATED BY', visible: true },
        { field: 'ceratedDate', displayName: 'CREATED DATE', visible: true },
      ];

      vm.datasourcepromise = analyticsSvc.getOutcomeScenarios();

      vm.newScenario = function() {
        window.location.href = "/em/Administration/Analytics/OutcomeScenario#/NewScenario";
      }
    }
  })();

}
