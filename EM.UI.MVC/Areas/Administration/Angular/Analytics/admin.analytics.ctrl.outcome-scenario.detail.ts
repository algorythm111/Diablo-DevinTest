namespace admin.analytics {
  (function () {
    angular.module("admin.analytics")
      .controller("adminAnalyticsOutcomeScenarioDetailController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["analyticsSvc", "analyticsGatewaySvc", "$scope", "$state", "$uibModal", "$log", "$localStorage", "uiAlertsService", "$q"];
    function ctrlFn(analyticsSvc, analyticsGatewaySvc, $scope, $state, $uibModal, $log, $localStorage, uiAlertsService, $q) {
      var vm = this;

      uiAlertsService.clearAlerts();

      vm.analyticsSvc = analyticsSvc;
      vm.scenarioId = Number($state.params.id);
      vm.outcomeScenario = null;

      vm.analyticsSvc.isInitialized.initialized = true;

      vm.actionList = [
        {
          displayName: "Save",
          action: vm.save,
          safeForReadOnly: false
        },
        {
          displayName: "Save and Exit",
          action: vm.saveAndExit,
          safeForReadOnly: false
        },
        {
          displayName: "Exit without Saving",
          action: vm.exit
        },
      ];

      if (vm.scenarioId) {
        loadData();
      }

      vm.save = function () {
        vm.persistOutcomeScenario(false);
      }
      vm.saveAndExit = function () {
        vm.persistOutcomeScenario(true);
      }

      vm.exit = function () {
        window.location.href = "/em/Administration/Analytics/Index#/OutcomeScenario";
      }
      vm.persistOutcomeScenario = function (shouldExit) {
        if (shouldExit) vm.exit();
      }

      function loadData() {
        vm.analyticsSvc.isInitialized.initialized = false;
        var dataPromise = vm.analyticsSvc.getOutcomeScenario(vm.scenarioId);
        dataPromise.then(function (result) {
          vm.outcomeScenario = result;
        });
        dataPromise.catch(function (response) {
          uiAlertsService.createErrorAlert(response);
        });
        dataPromise.finally(function () {
          vm.analyticsSvc.isInitialized.initialized = true;
        });
      }

    }
  })();

}
