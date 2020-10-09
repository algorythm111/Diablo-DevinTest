namespace admin.analytics {

  class AdminAnalyticsReportModalController {

    constructor(
      private reportService,
      private reportGateway,
      private $scope,
      private $state,
      private $uibModal,
      private $log,
      private $localStorage,
      private uiAlertsService,
      private $q,
      private $uibModalInstance,
      private downloadFileSvc,
      private profileState,
      private validationService,

      public readonly title,
      public readonly reportCode,
      public readonly filterCodes = [],
      public readonly isInteractive
    ) {
      this.init();
    }

    init() {
      this.uiAlertsService.clearAlerts();
      if (this.reportService.reportCode !== this.reportCode) {
        this.reportService.initializeData(this.reportCode);
      }
    }

    run () {
      var isValid = this.validateFields();
      if (!isValid) return;

      this.reportService.isInitialized.initialized = false;
      let self = this;
      this.setReportDefaults();
      this.reportService.runStandardReport(self.isInteractive).then(function(response) {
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
      this.reportService.reportFilterObj.isSummary = true;
    }

    showFilter(filter: any) {
      return filter && this.filterCodes && this.filterCodes.some(function(filterCode) { return filter.filterCode === filterCode});
    }

    cancel () {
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
      .controller('AdminAnalyticsReportModalController', AdminAnalyticsReportModalController);

    AdminAnalyticsReportModalController.$inject = [
      'reportSvc',
      'reportGatewaySvc',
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

      'title',
      'reportCode',
      'filterCodes',
      'isInteractive'
    ];

  })();

}
