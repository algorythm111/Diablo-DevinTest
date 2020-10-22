namespace admin.analytics {

  class AdminAnalyticsCarveOutAllocationListController {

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
        safeForReadOnly: false,
        disabled: false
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

    get onclickFunc() {
      return () => null;
    }

    private get deleteSelectedDisabled() {
      return !this.selectedItems || !this.selectedItems.length;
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
    }

    createCarveOutAllocation() {
      window.location.href = '/em/Administration/Analytics/CarveOutAllocation#/ParticipantSelection'
    }

    deleteAllocation() {
      const ids = this.selectedItems.map(x => x.allocationId);
      this.analyticsSvc.deleteCarveOutAllocations(ids)
    }
  }

  (function () {
    angular.module('admin.analytics')
      .controller('AdminAnalyticsCarveOutAllocationListController', AdminAnalyticsCarveOutAllocationListController);
  })();
}
