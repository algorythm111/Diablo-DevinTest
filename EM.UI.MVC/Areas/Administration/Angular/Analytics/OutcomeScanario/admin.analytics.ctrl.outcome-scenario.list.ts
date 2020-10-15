namespace admin.analytics {

  class AdminAnalyticsOutcomeScenariosController implements ng.IController {
    isLoaded: boolean = true;
    pageName: string = 'Outcome Scenarios';
    spinnerStatus = {active: true};
    selectedItems = [];

    actionList = [
      {
        displayName: 'New Scenario',
        action: () => this.newScenario(),
        safeForReadOnly: false
      },
      {
        displayName: 'Fully Diluted Cap Table',
        action: () => this.modalFullyDiluted(),
        safeForReadOnly: false
      }
    ];

    columnDefs = [
      { field: 'name', displayName: 'SCENARIO NAME', visible: true },
      { field: 'enterpriseValue', displayName: 'ENTERPRISE VALUE', visible: true },
      { field: 'exitDate', displayName: 'EXIT DATE', visible: true },
      { field: 'createUser', displayName: 'CREATED BY', visible: true },
      { field: 'createDate', displayName: 'CREATED DATE', enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", enableCellEdit: false, visible: true },
    ];

    dataSourcePromise = this.analyticsSvc.getOutcomeScenarios();

    get onclickFunc(){
      return (scenario: OutcomeScenario) => {
        this.editScenario(scenario.scenarioId);
      }
    }

    constructor(
      private analyticsSvc: AdminAnalyticsService,
      private analyticsGatewaySvc: AnalyticsGatewayService,
      private $scope: ng.IScope,
      private $location: ng.ILocationService,
      private $uibModal,
      private $log,
      private $localStorage: LocalStorageService,
      private uiAlertsService,
      private $q: ng.IQService
    ) {

      uiAlertsService.clearAlerts();
    }


    newScenario() {
      window.location.href = '/em/Administration/Analytics/OutcomeScenario#/NewScenario';
    };
  
    editScenario(scenarioId) {
      window.location.href = `/em/Administration/Analytics/OutcomeScenario#/Scenario/${scenarioId}`;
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
          title: () => {
            return 'Fully Diluted Capitalization Table - Detail'
          },
          reportCode: () => {
            return 'CapTbl_Details'
          },
          filterCodes: () => {
            return ['ReportDateRange', 'ReportType'];
          }
        }
      });

      uibModalInstance.result.then(function (result) {
      });
    };
  }


  (function () {
    angular.module('admin.analytics')
      .controller('adminAnalyticsOutcomeScenariosController', AdminAnalyticsOutcomeScenariosController);

    //Injection notation needed for proper minification
    AdminAnalyticsOutcomeScenariosController.$inject = [
      'analyticsSvc',
      'analyticsGatewaySvc',
      '$scope',
      '$location',
      '$uibModal',
      '$log',
      '$localStorage',
      'uiAlertsService',
      '$q'
    ];

  })();

}
