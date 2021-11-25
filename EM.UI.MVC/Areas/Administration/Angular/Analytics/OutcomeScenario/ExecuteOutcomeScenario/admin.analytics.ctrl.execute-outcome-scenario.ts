namespace admin.analytics {

  class AdminAnalyticsExecuteOutcomeScenarioModalController {

    executeType: 'OutcomeScenario' | 'ManualParameters' = 'OutcomeScenario';
    enterpriseValue: number;
    exitDate: Date;
    outcomeScenario: OutcomeScenario;
    includeProfitInterestUnits: ReportFilterItemDTO;
    reportType: ReportFilterItemDTO;
    options: {
        outcomeScenarios: OutcomeScenario[],
        includeProfitInterestUnits: ReportFilterItemDTO[],
        reportType: ReportFilterItemDTO[]
      }

    includeProfitInterestUnitsValues = [
      { id: "A", value: "All" },
      { id: "C", value: "Cash Distribution" },
      { id: "S", value: "Stock Distribution" },
      { id: "N", value: "None" }
    ];

    reportTypeValues = [
      { id: "html", value: "Web Report (HTML)" },
      { id: "xlsx", value: "Excel File (XLSX)" },
      { id: "pdf", value: "PDF File (PDF)" },
    ];

    showPIU = this.$localStorage["userProfileLocal"].showPIU;

    private readonly reportCode = 'Outcome_Scenarios';
    private readonly isInteractive = false;

    get outcomeScenarioBlockVisible() {
      return this.executeType === 'OutcomeScenario';
    }

    get manualParametersBlockVisible() {
      return this.executeType === 'ManualParameters';
    }

    private get outcomeScenariosFilter(): ReportFilterDTO {
      const outcomeScenario = this.outcomeScenario;
      const reportFilterItems = this.outcomeScenarioBlockVisible && outcomeScenario
        ? [{ id: 'scenarioId', value: outcomeScenario.scenarioId}] : [];
      return {
        filterCode: 'OutcomeScenarios',
        filterName: 'outcomeScenarios',
        filterType: FilterType.DropDown,
        id: 0,
        isRange: true,
        reportFilterItems
      }
    }

      private get reportTypeFilter(): ReportFilterDTO {
          const reportType = this.reportType;
          const reportFilterItems = reportType ? [reportType] : [];
          return {
              filterCode: 'ReportType',
              filterName: 'reportType',
              filterType: FilterType.Text,
              id: 0,
              isRange: true,
              reportFilterItems
          }
      }

      private get includeProfitInterestUnitsFilter(): ReportFilterDTO {
          const includeProfitInterestUnits = this.includeProfitInterestUnits;
          const reportFilterItems = includeProfitInterestUnits ? [includeProfitInterestUnits] : [];
          return {
              filterCode: 'IncProfitInterest',
              filterName: 'Include Profit Interest Units',
              filterType: FilterType.DropDown,
              id: 0,
              isRange: true,
              reportFilterItems
          }
      }

    private get exitDateFilter(): ReportFilterDTO {
      const reportFilterItems = this.manualParametersBlockVisible ? [
        { id: 'exitDate', value: this.exitDate }
      ] : [];
      return {
        filterCode: 'ExitDate',
        filterName: 'Exit Date',
        filterType: FilterType.Text,
        id: 0,
        isRange: false,
        reportFilterItems
      }
    }

    private get enterpriseValueFilter(): ReportFilterDTO {
      const reportFilterItems = this.manualParametersBlockVisible ? [
        { id: 'enterpriseValue', value: this.enterpriseValue }
      ] : [];
      return {
        filterCode: 'EnterpriseValue',
        filterName: 'Enterprise Value',
        filterType: FilterType.DropDown,
        id: 0,
        isRange: true,
        reportFilterItems
      }
    }

    public static readonly $inject = [
      'reportSvc',
      'reportGatewaySvc',
      'analyticsSvc',
      '$scope',
      '$state',
      '$uibModal',
      '$log',
      '$localStorage',
      'uiAlertsService',
      '$q',
      '$uibModalInstance',
      'downloadFileSvc',
      'profileState',
      'validationService',
    ];

    constructor(
      private reportService: ReportService,
      private reportGateway: ReportGatewayService,
      private analyticsSvc: AdminAnalyticsService,
      private $scope,
      private $state: ng.ui.IStateProvider,
      private $uibModal: ng.ui.bootstrap.IModalService,
      private $log: ng.ILogProvider,
      private $localStorage: LocalStorageService,
      private uiAlertsService: uic.UiAlertsService,
      private $q: ng.IQService,
      private $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
      private downloadFileSvc,
      private profileState,
      private validationService: ValidationService,
    ) {
      this.init();
    }

    init() {
      this.uiAlertsService.clearAlerts();
      this.reportService.initializeData(this.reportCode);
      this.loadOptions();
    }

    run() {
      const isValid = this.validateFields();
      if (!isValid) return;

      this.reportService.isInitialized.initialized = false;
      this.setReportDefaults();
      this.reportService.reportFilterObj.filters = this.getReportFilters();
        this.reportService.runStandardReport(this.isInteractive).then((response) => {
            if (response.errors.indexOf('Cap Control Configuration Error') !== -1) {
                this.uiAlertsService.clearAlerts();
                var alert = {} as any;
                alert.type = 'danger';
                alert.message = 'Missing Rights information at the security and/or plan level. Please review settings under Settings > Securities or Settings > Plans and run the report again.';
                this.uiAlertsService.addNewAlert(alert);
                return;
            }
        if (response.headers !== undefined &&
          response.headers['content-type'] === 'application/octet-stream') {
          const headers = response.headers;
          const fileName = headers['content-disposition'].split('=').splice(-1)[0];
          const contentType = headers['content-type'];
          this.downloadFileSvc.downloadFile(response.data, fileName, contentType);
          this.reportService.isInitialized.initialized = true;
          return;
        }
      });
      // this.$uibModalInstance.close();
    }

    setReportDefaults() {
      this.reportService.reportFilterObj.isSummary = false;
    }

    cancel() {
      this.$uibModalInstance.dismiss();
    }

    private validateFields() {
      this.uiAlertsService.clearAlerts();
      const activeForm = this.$scope.launchReportForm;
      if (activeForm.$invalid) {
        const alert = {} as any;
        alert.type = 'danger';
        alert.message = 'There are missing fields required to run this report. Refer to the highlighted fields below.';
        this.uiAlertsService.addNewAlert(alert);
        this.validationService.setFormDirty(this.$scope.launchReportForm);
        return false;
      }
      return true;
    }

      private loadOptions() {
      this,this.analyticsSvc.getOutcomeScenarios().then(r => {
          const outcomeScenarios = r.data;
          const includeProfitInterestUnits = this.includeProfitInterestUnitsValues;
          const reportType = this.reportTypeValues;
          this.options = { outcomeScenarios, includeProfitInterestUnits, reportType};
      });
          this.includeProfitInterestUnits = this.includeProfitInterestUnitsValues[0];
          this.reportType = this.reportTypeValues[0];
    }

    private getReportFilters(): ReportFilterDTO[] {

      const filters: ReportFilterDTO[] = [
        this.outcomeScenariosFilter,
        this.exitDateFilter,
        this.enterpriseValueFilter,
        this.reportTypeFilter,
        this.includeProfitInterestUnitsFilter
      ];
      return filters;
    }

    // region UI

    getIconClass(type) {
      switch (type) {
        case 'warning':
        case 'danger':
          return 'exclamation-triangle';
        case 'success':
          return 'check';
        case 'info':
          return 'spinner fa-spin';
      }
    }

    // endregion UI
  }

  (function () {
    angular.module('admin.analytics')
      .controller('AdminAnalyticsExecuteOutcomeScenarioModalController', AdminAnalyticsExecuteOutcomeScenarioModalController);

  })();

}
