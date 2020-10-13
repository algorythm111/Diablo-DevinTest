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
        displayName: 'Execute',
        action: () => this.modalOutcomeScenarios(),
        safeForReadOnly: false
      },
      {
        displayName: 'Fully Diluted Cap Table',
        action: () => this.modalFullyDiluted(),
        safeForReadOnly: false
      },
      {
        displayName: 'Terms & Conditions',
        action: () => this.modalTermsConditions(),
        safeForReadOnly: false
      }
    ];

    columnDefs = [
      { field: 'name', displayName: 'SCENARIO NAME', visible: true },
      { field: 'enterpriseValue', displayName: 'ENTERPRISE VALUE', visible: true },
      { field: 'exitDate', displayName: 'EXIT DATE', visible: true },
      { field: 'ceratedBy', displayName: 'CREATED BY', visible: true },
      { field: 'ceratedDate', displayName: 'CREATED DATE', visible: true },
      { field: 'modifyUser', displayName: 'LAST MOD USER', visible: false },
      { field: 'modifyDate', displayName: 'LAST MOD DATE', visible: false },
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
      private $uibModal: ng.ui.bootstrap.IModalService,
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
      var uibModalInstance = this.openReportModal({
        data: () => ({
          title: 'Fully Diluted Capitalization Table - Detail',
          reportCode: 'CapTbl_Details',
          filterCodes: ['ReportDateRange', 'ReportType'],
          isInteractive: false
        } as IAnalyticsReportModal)
      });
    };

    modalOutcomeScenarios() {
      var uibModalInstance = this.openReportModal({
        data: () => ({
          title: 'Execute Outcome Scenarios',
          reportCode: 'Outcome_Scenarios',
          filterCodes: ['ReportType'],
          isInteractive: true
        } as IAnalyticsReportModal)
      });
    }

    modalTermsConditions() {
      var uibModalInstance = this.openReportModal({
        data: () => ({
          title: 'Terms & Conditions',
          reportCode: 'OutcomeScen_Terms',
          filterCodes: ['ReportDateRange', 'ReportType'],
          isInteractive: true
        } as IAnalyticsReportModal)
      });
    };

    private openReportModal(resolve: any) {
      return this.$uibModal.open({
        templateUrl: '/em/Areas/Administration/Angular/Analytics/Reports/admin.analytics.report.modal.tmpl.html',
        controller: 'AdminAnalyticsReportModalController',
        controllerAs: 'ctrl',
        backdrop: 'static',
        keyboard: false,
        size: 'small',
        resolve: {...resolve}
      })
    }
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
