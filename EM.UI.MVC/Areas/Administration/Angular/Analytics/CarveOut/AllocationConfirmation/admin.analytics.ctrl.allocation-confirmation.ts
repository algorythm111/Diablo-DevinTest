namespace admin.analytics {

  class AdminAnalyticsAllocationConfirmationController {

    //#region Properties: Public
    get analyticsService() {
      return this.analyticsSvc;
    }
    //#endregion

    //#region Properties: Public
    //#endregion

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
      private uiAlertsService: uic.UiAlertsService,
      private validationService: ValidationService,
      private $timeout: ng.ITimeoutService,
    ) {
      this.init();
    }

    //#region Methods: Public
    //#endregion

    //#region Methods: Private
    private init() {
      this.analyticsSvc.isInitialized.initialized = true;
      this.analyticsSvc.submitted = false;
      this.uiAlertsService.clearAlerts();
      this.analyticsSvc.validateAndCreateCarveOutAllocation(true);
    }
    //#endregion
  }

  (function () {
    angular.module('admin.analytics')
      .controller('AdminAnalyticsAllocationConfirmationController', AdminAnalyticsAllocationConfirmationController);
  })();
}
