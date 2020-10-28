namespace admin.analytics {

  class AdminAnalyticsOutcomeScenariosController implements ng.IController {

    //#region Fields: Public
    isLoaded: boolean = true;
    pageName: string = 'Outcome Scenarios';
    spinnerStatus = { active: true };
    selectedItems: OutcomeScenario[] = [];

    actionList: uicomponents.IActionDropdownItem[] = [
      {
        displayName: 'New Scenario',
        action: () => this.newScenario(),
        safeForReadOnly: false
      },
      {
        displayName: 'New PIU Scenario',
        action: () => this.newPIUScenario(),
        hide: () => !this.piuScenarioAvailable,
        disabled: () => !this.piuScenarioAvailable,
        safeForReadOnly: false
      },
      {
        displayName: 'Modify Scenario',
        disabled: () => !this.selectedItems || this.selectedItems.length !== 1,
        action: () => this.onModifyScenario(),
        safeForReadOnly: false
      },
      {
        displayName: 'Execute',
        action: () => this.modalOutcomeScenarios(),
        safeForReadOnly: false
        },
        {
            displayName: 'Break Point Analyzer',
            action: () => this.breakPointAnalyzer(),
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
      },
      {
        displayName: 'Delete Selected',
        action: () => this.deleteSelected(),
        disabled: () => !this.selectedItems || this.selectedItems.length <= 0,
        safeForReadOnly: false
      }
    ];

    columnDefs = [
      { field: 'name', displayName: 'SCENARIO NAME', visible: true },
      { field: 'enterpriseValue', displayName: 'ENTERPRISE VALUE', visible: true },
      { field: 'exitDate', displayName: 'EXIT DATE', visible: true },
      { field: 'createUser', displayName: 'CREATED BY', visible: true },
      { field: 'createDate', displayName: 'CREATED DATE', enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", enableCellEdit: false, visible: true },
      { field: 'investorBuyInValue', displayName: 'INVESTOR BUY-IN VALUE', visible: this.piuScenarioAvailable },
      { field: 'scenarioTypeName', displayName: 'SCENARIO TYPE', filter: { type: 'select' }, visible: this.piuScenarioAvailable },
    ];

    dataSourcePromise = this.analyticsSvc.getOutcomeScenarios();

    //#endregion

    //#region Properties: Public
    get onclickFunc() {
      return (scenario: OutcomeScenario) => {
        this.modifyScenario(scenario);
      }
    }
    //#endregion

    //#region Properties: Private

    get piuScenarioAvailable() {
      return this.$localStorage['userProfileLocal'].showPIU;
    }
    //#endregion

    public static readonly $inject = [
      'analyticsSvc',
      'analyticsGatewaySvc',
      '$scope',
      '$location',
      '$uibModal',
      '$log',
      '$localStorage',
      'uiAlertsService',
      '$q',
      '$confirm',
      '$state'
    ];

    constructor(
      private analyticsSvc: AdminAnalyticsService,
      private analyticsGatewaySvc: AnalyticsGatewayService,
      private $scope: ng.IScope,
      private $location: ng.ILocationService,
      private $uibModal: ng.ui.bootstrap.IModalService,
      private $log,
      private $localStorage: LocalStorageService,
      private uiAlertsService,
      private $q: ng.IQService,
      private $confirm,
      private $state
    ) {

      uiAlertsService.clearAlerts();
    }

    //#region Methods: Prublic
    newScenario() {
      window.location.href = '/em/Administration/Analytics/OutcomeScenario#/NewScenario';
    }

    newPIUScenario() {
      window.location.href = '/em/Administration/Analytics/OutcomeScenario#/NewPIUScenario';
    }

    onModifyScenario() {
      const scenario = this.selectedItems[0];
      if (scenario) {
        this.modifyScenario(scenario);
      }
    }

      breakPointAnalyzer() {
          var uibModalInstance = this.openReportModal({
              data: () => ({
                  title: 'Break Point Analyzer',
                  reportCode: 'CAP_TAB_FUL_DTL', //Report code needs to be changed in the future
                  filterCodes: ['ReportDateRange', 'ReportType'],
                  isInteractive: false
              } as IAnalyticsReportModal)
          });
      };

    modalFullyDiluted() {
      var uibModalInstance = this.openReportModal({
        data: () => ({
          title: 'Fully Diluted Capitalization Table - Detail',
          reportCode: 'CAP_TAB_FUL_DTL',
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

    deleteSelected() {
      this.$confirm({ text: "Selected Outcome Scenario(s) will be deleted. This cannot be reversed." }, { size: "sm" })
        .then(() => {
          var outcomeScenarioIds = this.selectedItems.map(o => o.scenarioId);
          var deletePromise = this.analyticsSvc.deleteOutcomeScenario(outcomeScenarioIds);
          this.uiAlertsService.clearAlerts();
          this.spinnerStatus.active = true;
          var alert = {
            type: "info",
            message: "Deleting " + this.selectedItems.length + " Outcome Scenarios."
          };
          this.uiAlertsService.addNewAlert(alert);
          deletePromise.then((result) => {
            this.uiAlertsService.clearAlerts();
            var alert = {
              type: "success",
              message: "Outcome Scenarios Deleted Successfully"
            };
            this.uiAlertsService.addNewAlert(alert);
            this.$state.reload();
          });
          deletePromise.catch((response) => {
            this.uiAlertsService.clearAlerts();
            this.uiAlertsService.createErrorAlert(response);
          });
          deletePromise.finally(() => {
            this.spinnerStatus.active = false;
          });
        });
    }
    //#endregion

    //#region Methods: Private
    private openReportModal(resolve: any) {
      return this.$uibModal.open({
        templateUrl: '/em/Areas/Administration/Angular/Analytics/Reports/admin.analytics.report.modal.tmpl.html',
        controller: 'AdminAnalyticsReportModalController',
        controllerAs: 'ctrl',
        backdrop: 'static',
        keyboard: false,
        size: 'sm',
        resolve: { ...resolve }
      })
    }

    private modifyScenario(scenario: OutcomeScenario) {
      if (scenario) {
        switch (scenario.scenarioType) {
          case OutcomeScenarioType.PIU:
            this.editPIUScenario(scenario.scenarioId);
            break;
          case OutcomeScenarioType.Standard:
          default:
            this.editScenario(scenario.scenarioId);
        }
      }
    }

    private editScenario(scenarioId) {
      window.location.href = `/em/Administration/Analytics/OutcomeScenario#/Scenario/${scenarioId}`;
    }

    private editPIUScenario(scenarioId) {
      window.location.href = `/em/Administration/Analytics/OutcomeScenario#/PIUScenario/${scenarioId}`;
    }
    //#endregion
  }


  (function () {
    angular.module('admin.analytics')
      .controller('adminAnalyticsOutcomeScenariosController', AdminAnalyticsOutcomeScenariosController);
  })();

}
