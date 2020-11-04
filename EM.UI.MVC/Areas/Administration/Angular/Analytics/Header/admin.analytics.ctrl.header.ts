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

    get currentScope() {
      return this.$scope as any;
    }

    get valService() {
      return this.analyticsValidationService;
    }

    get analyticsService() {
      return this.analyticsSvc;
    }

    get isValidParticipantSelectionTab() {
      return this.valService.validationContext.isValidPptsTab
        || !this.valService.validationContext.persistTabErrors
    }

    get isValidAllocationDetailsTab() {
      return this.valService.validationContext.carveOutAllocationDetailsFormValid
        || !this.valService.validationContext.persistTabErrors
    }

    get isValidAllocationConfirmTab() {
      return this.valService.validationContext.carveOutAllocationConfirmationFormValid
        || !this.valService.validationContext.persistTabErrors
    }

    private get participants() {
      return this.analyticsSvc.preselectedParticipants.rows || [];
    }

    get carveOutAllocationValidateButtonDisabled() {
      return this.analyticsService.isValidNewCarveOutAllocation
        || this.analyticsService.isLoading
        || this.analyticsService.submitted
        || !this.analyticsSvc.allocationsDto
        || !this.analyticsSvc.allocationsDto.length
        || !this.analyticsSvc.totalPercentAllocation;
    }

    get carveOutAllocationCreateButtonDisabled() {
      return !this.analyticsService.isValidNewCarveOutAllocation
        || this.analyticsService.isLoading
        || this.analyticsService.submitted
        || !this.analyticsSvc.allocationsDto
        || !this.analyticsSvc.allocationsDto.length
        || !this.analyticsSvc.totalPercentAllocation;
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
      analyticsSvc.initNewCarveOutAllocation();
    }

    //#region Methods: Public
    nextStep() {
      if (this.currentState.includes('ParticipantSelection')) {
        this.analyticsValidationService.updateIsValidPptsTab();
        this.$state.go('AllocationDetails');
      } else if (this.currentState.includes('AllocationDetails')) {
        const params = this.persistCarveOutAllocation(false);
        if (params.valid) {
          this.$state.go('AllocationConfirmation', params);
        }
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

      this.uiAlertsService.clearAlerts();

      this.analyticsValidationService.validationContext.persistTabErrors = true;
      const valid = this.analyticsValidationService.validationContext.isValidPptsTab
        && this.analyticsValidationService.validationContext.carveOutAllocationDetailsFormValid;

      const ppts = this.participants;

      if (valid) {
        const carveOutAllocation = this.analyticsSvc.carveOutAllocation;
        const carveOut = this.analyticsService.carveOutOptions.carveOuts.find(x => x.id == carveOutAllocation.carveOutId);
        this.analyticsSvc.newCarveOutAllocations = ppts.map((ppt: EquityHolder) => ({
          isSelectedToCreate: true,
          equityHolder: ppt,
          allocationDate: carveOutAllocation.allocationDate,
          carveOut,
          percentAllocated: carveOutAllocation.percentAllocated,
          comment: carveOutAllocation.comment
        }));
      } else {
        this.$scope.$broadcast('manualValidation', true);
        this.uiAlertsService.createErrorAlert('There are missing fields required for save. See the tabs and fields indicated below.');
      }
      return { valid };
    }
    //#endregion
  }

  (function () {
    angular.module('admin.analytics')
      .controller('adminAnalyticsHeaderController', AdminAnalyticsHeaderController);

  })();

}
