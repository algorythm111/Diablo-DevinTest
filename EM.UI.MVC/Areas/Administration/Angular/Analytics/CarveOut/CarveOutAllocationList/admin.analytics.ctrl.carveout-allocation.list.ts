namespace admin.analytics {

  class AdminAnalyticsCarveOutAllocationListController {

    //#region Fields: Public
    public pageName: string = 'Carve-Out Allocation';
    public columnDefs: uiGrid.IColumnDef[] = [
      { field: 'equityHolderName', displayName: 'NAME', visible: true },
      { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true },
      { field: 'relationShip', displayName: 'RELATIONSHIP', visible: true },
      { field: 'carveOutName', displayName: 'CARVE-OUT NAME', visible: true },
      { field: 'percentAllocated', displayName: 'PERCENT ALLOCATED', visible: true },
    ];
    public actionList: uic.types.ICallbackAction[] = [
      {
        displayName: 'NEW CARVE-OUT ALLOCATION',
        action: () => this.createCarveOutAllocation(),
        safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin,
        disabled: false
      },
      {
        displayName: 'MODIFY CARVE-OUT ALLOCATION',
        disabled: () => !this.selectedItems || this.selectedItems.length !== 1,
        action: () => this.onModify(),
        safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin,
      },
      {
        displayName: 'DELETE SELECTED',
        action: () => this.deleteAllocation(),
        disabled: () => this.deleteSelectedDisabled,
        safeForReadOnly: false
      },
    ];
    public spinnerStatus = { active: true };
    public selectedItems = <CarveOutAllocation[]>[];
    public dataSourcePromise = this.analyticsSvc.getCarveOutAllocations();
    //#endregion

    //#region Accessors: Public
    get onclickFunc() {
      return (allocation: CarveOutAllocation) => this.modify(allocation);
    }
    //#endregion

    //#region  Accessors: Private
    private get deleteSelectedDisabled() {
      return !this.selectedItems || !this.selectedItems.length;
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
      'uiAlertsService',
      'validationService',
      '$timeout',
      '$confirm',
       'roleEnum'
    ];

    constructor(
      private $localStorage: LocalStorageService,
      private $scope: ng.IScope,
      private $state: ng.ui.IStateService,
      private $stateParams: ng.ui.IStateParamsService,
      private $uibModal: ng.ui.bootstrap.IModalService,
      private $window: ng.IWindowService,
      private analyticsSvc: AdminAnalyticsService,
      private uiAlertsService: uic.UiAlertsService,
      private validationService: ValidationService,
      private $timeout: ng.ITimeoutService,
      private $confirm,
      private roleEnum: RoleEnum
    ) {
      analyticsSvc.isInitialized.initialized = true;
      uiAlertsService.clearAlerts();
    }
    //#endregion

    //#region Methods: Public

      public get userProfileLocal() {
          return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
      }

    createCarveOutAllocation() {
      this.analyticsSvc.navigateToCarveOutAllocationCreatePage();
    }

    deleteAllocation() {
      this.$confirm({ text: "Selected Carve-Out Allocation(s) will be deleted. This cannot be reversed." }, { size: "sm" })
        .then(() => {
          const ids = this.selectedItems.map(x => x.allocationId);
          const deletePromise = this.analyticsSvc.deleteCarveOutAllocations(ids);
          this.uiAlertsService.clearAlerts();
          this.spinnerStatus.active = true;
          const alert = {
            type: 'info',
            message: `Deleting ${this.selectedItems.length} Carve-Out Allocations...`
          } as IAlert;
          this.uiAlertsService.addNewAlert(alert);
          deletePromise.then((result) => {
            this.uiAlertsService.clearAlerts();
            var alert = {
              type: 'success',
              message: 'Carve-Out Allocations Deleted Successfully'
            } as IAlert;
            this.uiAlertsService.addNewAlert(alert);
            this.$state.reload();
          });
          deletePromise.catch((response) => {
            this.uiAlertsService.clearAlerts();
            this.uiAlertsService.createErrorAlert(response);
          });
          deletePromise.finally(() => {
            this.spinnerStatus.active = false;
          });
        });
    }

    onModify() {
      const allocation = this.selectedItems[0];
      if (allocation) {
        this.modify(allocation);
      }
    }
    //#endregion

    //#region Methods: Private
    private modify(allocation: CarveOutAllocation) {
      if (allocation) {
        this.analyticsSvc.navigateToCarveOutAllocationEditPage(allocation);
      }
    }
    //#endregion
  
  }

  (function () {
    angular.module('admin.analytics')
      .controller('AdminAnalyticsCarveOutAllocationListController', AdminAnalyticsCarveOutAllocationListController);
  })();

}
