namespace admin.analytics {

  class AdminAnalyticsOutcomeScenariosController {
    isLoaded : boolean = true;
    pageName: string = 'Outcome Scenarios';
    spinnerStatus = { active: true };
    selectedItems = [];

    actionList = [
      {
        displayName: 'New Scenario',
        action: this.newScenario.bind(this),
        safeForReadOnly: false
      },
      {
        displayName: 'Fully Diluted Cap Table',
        action: this.modalFullyDiluted.bind(this),
        safeForReadOnly: false
      }
    ];

    columnDefs = [
      { field: 'scenarioName', displayName: 'SCENARIO NAME', visible: true },
      { field: 'enterpriseValue', displayName: 'ENTERPRISE VALUE', visible: true },
      { field: 'exitDate', displayName: 'EXIT DATE', visible: true },
      { field: 'ceratedBy', displayName: 'CREATED BY', visible: true },
      { field: 'ceratedDate', displayName: 'CREATED DATE', visible: true },
    ];

    datasourcepromise = this.analyticsSvc.getOutcomeScenarios();

    constructor(
      private analyticsSvc,
      private analyticsGatewaySvc,
      private $scope,
      private $location,
      private $uibModal,
      private $log,
      private $localStorage,
      private uiAlertsService,
      private $q
    ) {

      uiAlertsService.clearAlerts();
    }

    newScenario() {
      window.location.href = "/em/Administration/Analytics/OutcomeScenario#/NewScenario";
    };

    modalFullyDiluted() {
      // new custom notification pop up
      var uibModalInstance = this.$uibModal.open({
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


  (function () {
    angular.module("admin.analytics")
      .controller("adminAnalyticsOutcomeScenariosController", AdminAnalyticsOutcomeScenariosController);

    //Injection notation needed for proper minification
    AdminAnalyticsOutcomeScenariosController.$inject = [
      "analyticsSvc",
      "analyticsGatewaySvc",
      "$scope",
      "$location",
      "$uibModal",
      "$log",
      "$localStorage",
      "uiAlertsService",
      "$q"
    ];

  })();

}
