namespace admin.analytics {

  interface ScenarioAdjustment {
    adjustmentName?: string;
    adjustmentAmount?: any;
  }

  const DefaultAdjustmentToTotalConsideration: ScenarioAdjustment[] = [
    { adjustmentName: 'Cash on the Balance Sheet', adjustmentAmount: 0 },
    { adjustmentName: 'Debt Repayment', adjustmentAmount: 0 },
    { adjustmentName: 'Broker Fees', adjustmentAmount: 0 },
    { adjustmentName: 'Legal Fees', adjustmentAmount: 0 },
    { adjustmentName: 'Legal Fees', adjustmentAmount: 0 },
    { adjustmentName: 'Accounting Fees', adjustmentAmount: 0 },
    { adjustmentName: 'Escrow Agent Fee\'s', adjustmentAmount: 0 },
    { adjustmentName: 'Payment Agent Fee\'s', adjustmentAmount: 0 },
    { adjustmentName: 'Net WC Adjustment', adjustmentAmount: 0 },
  ]
  class AdminAnalyticsOutcomeScenarioDetailController {

    scenarioId: number;
    outcomeScenario = null;
    scenarioAdjustment: ScenarioAdjustment = {} as any;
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
          headerCellClass: 'grid-align-left',
          cellTemplate: `
            <div class="ui-grid-cell-contents">
              <span ng-style="{ 'color': row.entity.adjustmentAmount >= 0 ? 'blue' : 'red' }">{{row.entity.adjustmentAmount}}</span>
            </div>`
        }
      ],
      data: []
    }

    get addScenarioAdjustmentBtnDisabled() {
      return !this.scenarioAdjustment
        || !this.scenarioAdjustment.adjustmentName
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
      this.scenarioAdjustmentsGridOptions.data = DefaultAdjustmentToTotalConsideration;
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
      let valid = true;

      if (!val) {
        this.uiAlertsService.createErrorAlert('Adjustment required');
        valid = false;
      }
      if (!val.adjustmentName) {
        this.uiAlertsService.createErrorAlert('Adjustment Name required');
        valid = false;
      } else if (val.adjustmentName.length > 55) {
        this.uiAlertsService.createErrorAlert('Adjustment Name length maximum is 55 chars');
        valid = false;
      } 
      if (angular.isUndefined(val.adjustmentAmount)) {
        val.adjustmentAmount = 0;
      }

      if (valid) {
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
