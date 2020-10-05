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
          action: function () { vm.newScenario() },
          safeForReadOnly: false
        },
        {
          displayName: 'Fully Diluted Cap Table',
          action: function () { vm.modalFullyDiluted()},
          safeForReadOnly: false
        }
      ];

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
      };

      vm.modalFullyDiluted = function() {
        // new custom notification pop up
        var uibModalInstance = $uibModal.open({
          templateUrl: '/em/Areas/Administration/Angular/Analytics/Reports/admin.analytics.report.modal.tmpl.html',
          controller: 'AdminAnalyticsReportModalController',
          controllerAs: 'ctrl',
          backdrop: 'static',
          keyboard: false,
          size: 'small',
          resolve: {
            title: function () {
              return 'Fully Diluted Capitalization Table - Detail'
            },
            reportCode: function () {
              return 'CapTbl_Details'
            },
            filterCodes: function() {
              return ['ReportDateRange', 'ReportType'];
            }
          }
        });

        uibModalInstance.result.then(function (result) {
        });
      };
    }
  })();

}
