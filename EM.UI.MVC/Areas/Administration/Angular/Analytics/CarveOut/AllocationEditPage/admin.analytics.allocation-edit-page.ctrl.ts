namespace admin.analytics {

  class AdminAnalyticsAllocationEditPageController {

    //#region Fields: Public
    readonly MaxAllowedValue = 999999999999;
    carveOutAllocation: CarveOutAllocation;
    //#endregion
  
    //#region Fields: Private
    private allocationId: number;
    //#endregion
  
    //#region Accessors: Public
    public get safeForReadOnly(): boolean {
      return this.$localStorage.userProfileLocal.securityLevel >= 2;
    }
    public get carveOutOptions() {
      return this.analyticsSvc.carveOutOptions;
    }
    //#endregion
  
    //#region Accessors: Private
    //#endregion

    //#region Ctor
    public static $inject: string[] = [
      '$localStorage',
      '$scope',
      '$state',
      '$stateParams',
      '$uibModal',
      '$window',
      'analyticsSvc',
      'analyticsValidationService',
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
      private analyticsValidationService: AdminAnalyticsValidationService,
      private uiAlertsService: IUiAlertsService,
      private validationService: ValidationService,
      private $timeout: ng.ITimeoutService,
    ) {
      this.analyticsSvc.initCarveOutOptions();
      this.allocationId = Number($state.params.id);
      this.loadAllocation();
    }
    //#endregion

    //#region Methods: Public
    //#endregion

    //#region Methods: Private
    private loadAllocation() {
      if (this.allocationId) {
        this.analyticsSvc.isInitialized.initialized = false;
        this.analyticsSvc.getCarveOutAllocation(this.allocationId)
          .then(res => {
            this.carveOutAllocation = res.data;
          })
          .catch(e => {
            this.uiAlertsService.clearAndError(null, e.message);
            console.error(e);
          })
          .finally(() => this.analyticsSvc.isInitialized.initialized = true);
      }
    }
    //#endregion

  }

  (function () {
    angular.module('admin.analytics')
      .controller('AdminAnalyticsAllocationEditPageController', AdminAnalyticsAllocationEditPageController);
  })();
}