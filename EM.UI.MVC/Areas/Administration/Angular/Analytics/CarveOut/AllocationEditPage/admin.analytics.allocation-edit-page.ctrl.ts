namespace admin.analytics {

  class AdminAnalyticsAllocationEditPageController {

    //#region Fields: Public
    carveOutAllocationForm: IFormController;
    carveOutAllocation: CarveOutAllocation;
    actionList: Readonly<uic.types.ICallbackAction[]> = [
      {
        displayName: "Save",
        action: () => this.save(),
        safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin,
        disabled: false,
      },
      {
        displayName: "Save and Exit",
        action: () => this.saveAndExit(),
        safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin,
        disabled: false,
      },
      {
        displayName: "Exit without Saving",
        action: () => this.exit(),
        safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin,
        disabled: false,
      },
    ];
    //#endregion
  
    //#region Fields: Private
    private allocationId: number;
    //#endregion
  
    //#region Accessors: Public
    public get safeForReadOnly(): boolean {
        return this.userProfileLocal.securityLevel >= 2 || this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin;
    }
    public get carveOutOptions() {
      return this.analyticsSvc.carveOutOptions;
    }
    //#endregion
  
    //#region Accessors: Private
    private get allocationDto() {
      const dto = {...this.carveOutAllocation};
      dto.carveOutName = this.carveOutOptions.carveOuts.filter(x => x.id === dto.carveOutId)[0].carveOutName;
      return dto;
    }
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
      'roleEnum'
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
      private uiAlertsService: uic.UiAlertsService,
      private validationService: ValidationService,
      private $timeout: ng.ITimeoutService,
      private roleEnum: RoleEnum
    ) {
      this.allocationId = Number($state.params.id);
      this.init();
    }
    //#endregion

    //#region Methods: Public

      public get userProfileLocal () {
          return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
      }

    //#endregion

    //#region Methods: Private
    private save() {
      this.saveAllocation()
        .then(res => {
          if (res.successful) {
            this.loadAllocation();
          }
        });
    }

    private saveAndExit() {
      this.saveAllocation()
        .then(result => {
          if (result.successful) {
            this.exit();
          }
        });
    }

    private exit() {
      this.analyticsSvc.goToCarveOutAllocationList();
    }

    private init() {
      Promise.all([
        this.analyticsSvc.initCarveOutOptions(),
        this.loadAllocation()
      ]);
    }
    
    private loadAllocation() {
      if (this.allocationId) {
        this.analyticsSvc.isInitialized.initialized = false;
        return this.analyticsSvc.getCarveOutAllocation(this.allocationId)
          .then(allocation => {
            this.carveOutAllocation = allocation;
          })
          .catch(e => {
            this.uiAlertsService.clearAndError(null, e.message);
            console.error(e);
          })
          .finally(() => {
            this.analyticsSvc.isInitialized.initialized = true;
          });
      }
      return Promise.resolve();
    }

    private saveAllocation()  {
      const valid = this.validateAllocation();
      if (!valid) {
        return Promise.resolve({ successful: false } as ISaveResult) as IPromise<ISaveResult>;
      }
      this.uiAlertsService.clearAndSaving();
      const prom = this.analyticsSvc.updateCarveOutAllocation(this.allocationId, this.allocationDto)
        .then(result => {
          this.onSaved(result);
          return result;
        })
        .catch(e => {
          console.error(e);
          this.uiAlertsService.clearAlerts();
          this.uiAlertsService.createErrorAlert(`Error while saving: ${e.message || e.statusText || ''}`);
          return { successful: false } as ISaveResult;
        });
      return prom;
    }

    private validateAllocation() {
      this.validationService.setFormDirty(this.carveOutAllocationForm);
      this.carveOutAllocationForm.$setDirty();
      let valid = true;
      const errors: string[] = [];
      this.uiAlertsService.clearAlerts();

      if (!this.carveOutAllocation) {
        errors.push('Data is required');
        return false;
      }

      if (!this.carveOutAllocation.carveOutId) {
        errors.push('Carve-Out Name is required');
      }

      if (!this.carveOutAllocation.percentAllocated) {
        errors.push('Percent Allocated is required');
      }
  
      if (this.carveOutAllocation.percentAllocated > 100) {
        errors.push('Percent Allocated cannot be greater then 100');
      }

      if (this.carveOutAllocation.percentAllocated < 0) {
        errors.push('Percent Allocated should be positive');
      }

      return valid;
    }

    private onSaved(result: ISaveResult) {

      this.uiAlertsService.clearAlerts();

      if (result.successful) {
        const hasWarns = result.warnings && result.warnings.length;
        this.uiAlertsService.createSavedAlert();

        if (hasWarns) {
          this.uiAlertsService.createWarningAlerts(result.warnings);
        }
        return;
      }

      if (result.errors && result.errors.length) {
        result.errors.forEach(e => this.uiAlertsService.createErrorAlert(e));
      }
    }
    //#endregion

  }

  (function () {
    angular.module('admin.analytics')
      .controller('AdminAnalyticsAllocationEditPageController', AdminAnalyticsAllocationEditPageController);
  })();
}