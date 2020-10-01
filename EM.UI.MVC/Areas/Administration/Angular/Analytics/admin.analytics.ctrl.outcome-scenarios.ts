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

      vm.actionList = [
        {
          displayName: 'New Scenario',
          action: function() { vm.newScenario() },
          safeForReadOnly: false,
          hide: vm.hideMenus
        }
      ]

      vm.columnDefs = [];

      vm.selectedOutcomeScenarios = [];

      // TODO: Implement
      vm.dataPager = () => Promise.resolve([]);
      // TODO: Implement
      vm.dataTransformer = function(d) { return d; }

      vm.newScenario = function() {
        window.location.href = "/em/Administration/Analytics/OutcomeScenario#/NewScenario";
      }
    }
  })();

}
