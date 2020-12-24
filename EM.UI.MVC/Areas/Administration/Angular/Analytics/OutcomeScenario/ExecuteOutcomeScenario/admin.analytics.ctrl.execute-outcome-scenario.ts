namespace admin.analytics {

  class AdminAnalyticsExecuteOutcomeScenarioModalController {

    executeType: 'OutcomeScenario' | 'ManualParameters';
    enterpriseValue: number;
    exitDate: Date;
    options: {
      outcomeScenarios: OutcomeScenario[]
    }

    get outcomeScenarioBlockVisible() {
      return this.executeType === 'OutcomeScenario';
    }

    get manualParametersBlockVisible() {
      return this.executeType === 'ManualParameters';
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

      'data'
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
      private uiAlertsService: IUiAlertsService,
      private $q: ng.IQService,
      private $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
      private downloadFileSvc,
      private profileState,
      private validationService: ValidationService,

      public readonly data: IAnalyticsReportModal,
    ) {
      this.init();
    }

    init() {
      this.uiAlertsService.clearAlerts();
      this.reportService.initializeData(this.data.reportCode);
      this.loadOptions();
    }

    run() {
      var isValid = this.validateFields();
      if (!isValid) return;

      this.reportService.isInitialized.initialized = false;
      let self = this;
      this.setReportDefaults();
      this.reportService.runStandardReport(self.data.isInteractive).then((response) => {
        if (response.headers !== undefined &&
          response.headers['content-type'] === 'application/octet-stream') {
          var headers = response.headers;
          var fileName = headers['content-disposition'].split('=').splice(-1)[0];
          var contentType = headers['content-type'];
          self.downloadFileSvc.downloadFile(response.data, fileName, contentType);
          self.reportService.isInitialized.initialized = true;
          return;
        }
      });
      // this.$uibModalInstance.close();
    }

    setReportDefaults() {
      this.reportService.reportFilterObj.isSummary = false;
    }

    showFilter(filter: any) {
      return filter && this.data.filterCodes && this.data.filterCodes.some((filterCode) => filter.filterCode === filterCode);
    }

    cancel() {
      this.$uibModalInstance.dismiss();
    }

    private validateFields() {
      this.uiAlertsService.clearAlerts();
      var activeForm = this.$scope.launchReportForm;
      if (activeForm.$invalid) {
        var alert = {} as any;
        alert.type = 'danger';
        alert.message = 'There are missing fields required for save. See the tabs and fields indicated below.';
        this.uiAlertsService.addNewAlert(alert);
        this.validationService.setFormDirty(this.$scope.launchReportForm);
        return false;
      }
      return true;
    }

    private loadOptions() {
      this,this.analyticsSvc.getOutcomeScenarios().then(r => {
        const outcomeScenarios = r.data;
        this.options = { outcomeScenarios };
      });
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
