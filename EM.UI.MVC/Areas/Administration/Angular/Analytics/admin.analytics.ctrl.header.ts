namespace admin.analytics {

  class AdminAnalyticsHeaderController implements ng.IController {

    localStorage: UserProfileLocalStorage;
    accessibleMenus: string[];
    
    private _hasCarveOutManagement: boolean;
    get hasCarveOutManagement() {
      return this._hasCarveOutManagement;
    }

    get currentState() {
      return this.$state;
    }

    get valService() {
      return this.analyticsValidationService;
    }

    get analyticsService() {
      return this.analyticsSvc;
    }

    //Injection notation needed for proper minification
    static readonly $inject = [
      'analyticsSvc',
      'analyticsGatewaySvc',
      '$scope',
      '$state',
      '$localStorage',
      'uiAlertsService',
      '$q',
      'validationService',
      'analyticsValidationService'
    ];

    constructor(
      private analyticsSvc: AdminAnalyticsService,
      private analyticsGatewaySvc: AnalyticsGatewayService,
      private $scope: ng.IScope,
      private $state: ng.ui.IStateService,
      private $localStorage: LocalStorageService,
      private uiAlertsService,
      private $q: ng.IQService,
      public validationService: ValidationService,
      public analyticsValidationService: AdminAnalyticsValidationService
    ) {
      uiAlertsService.clearAlerts();

      this.localStorage = $localStorage['userProfileLocal'];
      this.accessibleMenus = this.localStorage['accessibleMenus'];
      this.loadHasCarveOut();
    }

    //#region Methods: Public
    nextStep() {
      if (this.currentState.includes('ParticipantSelection')) {
        this.$state.go('AllocationDetails');
      } else if (this.currentState.includes('AllocationDetails')) {
        const params: any = this.persistCarveOutAllocation(false);
        this.$state.go('AllocationConfirmation', params);
      }
    }

    previousStep() {
      if (this.currentState.includes('AllocationConfirmation')) {
        this.$state.go('AllocationDetails');
      } else if (this.currentState.includes('AllocationDetails')) {
        this.$state.go('ParticipantSelection');
      }
    }
    //#endregion

    //#region Methods: Private
    private loadHasCarveOut() {
      this.analyticsGatewaySvc.hasCarveOutManagement()
        .then(res => {
          this._hasCarveOutManagement = res.data.hasCarveOutManagement
        });
    }

    private persistCarveOutAllocation(shouldExitAfterwards: boolean) {
      const ppts = this.analyticsSvc.preselectedParticipants.rows || [];
      const carveOutAllocation = this.analyticsSvc.carveOutAllocation;
      const carveOut = this.analyticsService.carveOutOptions.carveOuts.find(x => x.id == carveOutAllocation.carveOutId);
      this.analyticsSvc.newCarveOutAllocations = ppts.map((ppt: EquityHolder) => ({
        isSelectedToCreate: true,
        equityHolder: ppt,
        allocationDate: carveOutAllocation.allocationDate,
        carveOut,
        percentAllocated: carveOutAllocation.percentAllocated
      }))
    }
    //#endregion
  }

  (function () {
    angular.module('admin.analytics')
      .controller('adminAnalyticsHeaderController', AdminAnalyticsHeaderController);

  })();

}
