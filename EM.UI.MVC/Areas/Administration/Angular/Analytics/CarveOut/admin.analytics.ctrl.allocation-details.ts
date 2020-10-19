namespace admin.analytics {

  class AdminAnalyticsAllocationDetailsController {
    
    get currentScope() {
      return this.$scope as any;
    }
    get carveOutAllocationDetailsForm(): IFormController {
      return this.currentScope.carveOutAllocationDetailsForm as IFormController;
    }
    
    private spinnerStatus = { active: false }
    get isLoading() {
      return this.spinnerStatus.active;
    }

    get analyticsService() {
      return this.analyticsSvc;
    }

    get percentAllocatedDisabled() {
      return this.onlyOneParticipantSelected;
    }

    private get onlyOneParticipantSelected() {
      return this.analyticsSvc.preselectedParticipants.rows.length === 1;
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
      analyticsSvc.isInitialized.initialized = true;
      uiAlertsService.clearAlerts();
      this.initOptions();
      this.setScopeWatchers();
      if (this.onlyOneParticipantSelected && angular.isUndefined(this.analyticsSvc.carveOutAllocation.percentAllocated)) {
        this.analyticsSvc.carveOutAllocation.percentAllocated = 100;
      }
    }

    formatPercentAllocated() {
      if (angular.isDefined(this.analyticsSvc.carveOutAllocation.percentAllocated)) {
        const tmp = this.analyticsSvc.carveOutAllocation.percentAllocated.toFixed(2);
        this.analyticsSvc.carveOutAllocation.percentAllocated = Number.parseFloat(tmp);
      }
    }

    private initOptions() {
      this.spinnerStatus.active = true;
      this.analyticsSvc.initCarveOutOptions()
        .then(() => this.spinnerStatus.active = false);
    }

    private setScopeWatchers() {
      this.$scope.$watch('carveOutAllocationDetailsForm.$valid', value => {

        if (angular.isDefined(value)) {
          this.analyticsValidationService.updateCarveOutAllocationDetailsFormValid(Boolean(value));

          // Force the field validation
          if (this.analyticsValidationService.validationContext.persistTabErrors) {
            this.validationService.setFormDirty(this.currentScope.carveOutAllocationDetailsForm);
          }
        }
      });

      this.$scope.$on('manualValidation', () => {
        this.validationService.setFormDirty(this.currentScope.carveOutAllocationDetailsForm);
      });
    }
  }

  (function () {
    angular.module('admin.analytics')
      .controller('AdminAnalyticsAllocationDetailsController', AdminAnalyticsAllocationDetailsController);
  })();
}
