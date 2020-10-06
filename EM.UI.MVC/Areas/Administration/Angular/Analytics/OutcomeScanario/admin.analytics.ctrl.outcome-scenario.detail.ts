namespace admin.analytics {

  class AdminAnalyticsOutcomeScenarioDetailController {

    scenarioId: number;
    outcomeScenario = null;
    scenarioAdjustment: { adjustmentName: string, adjustmentAmount: any } = {} as any;
    selectedScenarioAdjustments = [];

    actionList = [
      {
        displayName: "Save",
        action: () => this.save(),
        safeForReadOnly: false
      },
      {
        displayName: "Save and Exit",
        action: () => this.saveAndExit(),
        safeForReadOnly: false
      },
      {
        displayName: "Exit without Saving",
        action: () => this.exit(),
        safeForReadOnly: false
      },
    ];
  
    scenarioAdjustmentsGridOptions = {
      columnDefs: [
        {
          field: 'adjustmentName',
          displayName: 'Adjustment to Total Consideration',
          enableColumnMenu: false
        },
        {
          field: 'adjustmentAmount',
          displayName: 'Adjustment Amount (+/-)',
          enableColumnMenu: false,
          cellFilter: 'customCurrency : 2',
          type: 'number',
          cellClass: 'part-grid-align-number-right',
          headerCellClass: 'grid-align-left'
        }
      ],
      data: []
    }

    get addScenarioAdjustmentBtnDisabled() {
      return !this.scenarioAdjustment
        || !this.scenarioAdjustment.adjustmentName
        || this.scenarioAdjustment.adjustmentAmount === undefined
    }

    constructor(
      private analyticsSvc,
      private analyticsGatewaySvc,
      private $scope,
      private $state,
      private $uibModal,
      private $log,
      private $localStorage,
      private uiAlertsService,
      private $q
    ) {
      this.scenarioId = Number($state.params.id);

      analyticsSvc.isInitialized.initialized = true;
      this.scenarioAdjustmentsGridOptions.data = [];
      uiAlertsService.clearAlerts();
    }

    // #region Actions
    public save  () {
      this.persistOutcomeScenario(false);
    }
    public saveAndExit = function () {
      this.persistOutcomeScenario(true);
    }

    public exit () {
      window.location.href = "/em/Administration/Analytics/Index#/OutcomeScenarios";
    }
    //#endregion

    public persistOutcomeScenario (shouldExit) {
      if (shouldExit) this.exit();
    }

    public loadData() {
      this.analyticsSvc.isInitialized.initialized = false;
      var dataPromise = this.analyticsSvc.getOutcomeScenario(this.scenarioId);
      dataPromise.then((result) => {
        this.outcomeScenario = result;
      });
      dataPromise.catch((response) => {
        this.uiAlertsService.createErrorAlert(response);
      });
      dataPromise.finally(() => {
        this.analyticsSvc.isInitialized.initialized = true;
      });
    }

    public setScenarioAdjustment () {
      const val = this.scenarioAdjustment;
      this.uiAlertsService.clearAlerts();

      if (!val) {
        this.uiAlertsService.createErrorAlert('Adjustment required');
      } else if (val.adjustmentName === null) {
        this.uiAlertsService.createErrorAlert('Adjustment Name required');
      } else if (val.adjustmentAmount < 0 || angular.isUndefined(val.adjustmentAmount)) {
        this.uiAlertsService.createErrorAlert('Adjustment Amount must be 0 or greater');
      } else {
        this.scenarioAdjustmentsGridOptions.data.push(val);
        this.scenarioAdjustment = {} as any;
      }

    }

    deleteScenarioAdjustment() { }

    formatDecimal() {
      if (angular.isNumber(this.scenarioAdjustment.adjustmentAmount)) {
        this.scenarioAdjustment.adjustmentAmount = this.scenarioAdjustment.adjustmentAmount.toFixed(2);
      }
    }

  }

  (function () {
    angular.module("admin.analytics")
      .controller("adminAnalyticsOutcomeScenarioDetailController", AdminAnalyticsOutcomeScenarioDetailController);

    //Injection notation needed for proper minification
    AdminAnalyticsOutcomeScenarioDetailController.$inject = [
      "analyticsSvc",
      "analyticsGatewaySvc",
      "$scope",
      "$state",
      "$uibModal",
      "$log",
      "$localStorage",
      "uiAlertsService",
      "$q"
    ];

  })();

}
