namespace admin.analytics {

  class AdminAnalyticsAllocationDetailsController {

    allocationDetailsForm: IFormController;

    private spinnerStatus = { active: false }

    get isLoading() {
      return this.spinnerStatus.active;
    }

    get analyticsService() {
      return this.analyticsSvc;
    }
  
    // Injection notation needed for proper minification
    public static $inject: string[] = [
      '$localStorage',
      '$scope',
      '$state',
      '$stateParams',
      '$uibModal',
      '$window',
      'analyticsSvc',
      'uiAlertsService',
      'validationService',
      '$timeout',
    ];

    constructor(
      private $localStorage: LocalStorageService,
      private $scope: ng.IScope,
      private $state: ng.ui.IState,
      private $stateParams: ng.ui.IStateService,
      private $uibModal: ng.ui.bootstrap.IModalService,
      private $window: ng.IWindowService,
      private analyticsSvc: AdminAnalyticsService,
      private uiAlertsService: IUiAlertsService,
      private validationService: ValidationService,
      private $timeout: ng.ITimeoutService,
    ) {
      analyticsSvc.isInitialized.initialized = true;
      uiAlertsService.clearAlerts();
      analyticsSvc.initNewCarveOutAllocation();
      this.initOptions();
    }

    private initOptions() {
      this.spinnerStatus.active = true;
      this.analyticsSvc.initCarveOutOptions()
        .then(() => this.spinnerStatus.active = false);
    }
  }

  (function () {
    angular.module('admin.analytics')
      .controller('AdminAnalyticsAllocationDetailsController', AdminAnalyticsAllocationDetailsController);
  })();
}
