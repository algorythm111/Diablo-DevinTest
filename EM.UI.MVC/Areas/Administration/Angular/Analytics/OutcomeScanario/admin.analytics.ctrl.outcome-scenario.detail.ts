namespace admin.analytics {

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

  instanceId = Date.now();
  scenarioId: number;
  outcomeScenario: OutcomeScenario = {};
  scenarioAdjustment: ScenarioAdjustment = {};
  selectedScenarioAdjustments: ScenarioAdjustment[];

  actionList: any[] = [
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
      displayName: "Save and Execute",
      action: () => this.saveAndExecute(),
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
        enableColumnMenu: false,
        cellTemplate: `
          <div class="ui-grid-cell-contents">
            <span ng-if="row.entity.adjustmentId !== -1" ng-style="{ 'color': row.entity.adjustmentAmount >= 0 ? '#012169' : '#e31837' }">
              {{row.entity.adjustmentName}}
            </span>
            <span ng-if="row.entity.adjustmentId === -1">
              {{row.entity.adjustmentName}}
            </span>
          </div>
        `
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
            <span ng-style="{ 'color': row.entity.adjustmentAmount >= 0 ? '#012169' : '#e31837' }">
              {{row.entity.adjustmentAmount}}
            </span>
          </div>
        `
      }
    ],
    data: [] as ScenarioAdjustment[]
  }

  get addScenarioAdjustmentBtnDisabled() {
    return !this.scenarioAdjustment
      || !this.scenarioAdjustment.adjustmentName
  }

  private get totalAdjustments(): number {
    let total = 0;
    const data = this.scenarioAdjustmentsGridOptions.data;

    for (let i = 0; i < data.length; i++) {
      if (data[i].adjustmentId !== -1) {
        total += data[i].adjustmentAmount;
      }
    }
    return total;
  }

  private get totalAdjustmentItem(): ScenarioAdjustment {
    let totalItem: ScenarioAdjustment = null;
    const data = this.scenarioAdjustmentsGridOptions.data;

    for (let i = 0; i < data.length; i++) {
      if (data[i].adjustmentId === -1) {
        totalItem = data[i];
        break;
      }
    }
    return totalItem;
  }

  constructor(
    public analyticsSvc: AdminAnalyticsService,
    private analyticsGatewaySvc: AnalyticsGatewayService,
    private $scope,
    private $state,
    private $uibModal,
    private $log,
    private $localStorage,
    private uiAlertsService,
    private $q
  ) {
    this.scenarioId = Number($state.params.id);

    this.scenarioAdjustmentsGridOptions.data = DefaultAdjustmentToTotalConsideration;
    uiAlertsService.clearAlerts();

    this.initOutcomeScenario();
    this.setScenarioAdjustmentTotal();

    analyticsSvc.isInitialized.initialized = true;
  }

  private initOutcomeScenario() {
    if (this.scenarioId) {
      this.loadData();
    } else {
    }
  }

  // #region Actions
  save() {
    console.log(this.outcomeScenario);
    const valid = this.validateScenario();
    if (!valid) {
      return Promise.resolve(false);
    }
    return Promise.resolve(true);
  }

  async saveAndExit() {
    const result = await this.save();
    if (result) {
      this.exit();
    }
  }

  async saveAndExecute() {
    const result = await this.save();
    if (result) {
      this.exit();
    }
  }

  exit() {
    window.location.href = "/em/Administration/Analytics/Index#/OutcomeScenarios";
  }
  //#endregion

  //#region Methods: Public

  setScenarioAdjustment () {
    const val = this.scenarioAdjustment;
    this.uiAlertsService.clearAlerts();
    let valid = true;
    const errors: string[] = [];

    if (!val) {
      errors.push('Adjustment required');
    }
    if (!val.adjustmentName) {
      errors.push('Adjustment Name required');
    } else if (val.adjustmentName.length > 55) {
      errors.push('Adjustment Name length maximum is 55 chars');
    } 
    if (angular.isUndefined(val.adjustmentAmount)) {
      val.adjustmentAmount = 0;
    }

    if (errors.length > 0) {
      errors.forEach(e => this.uiAlertsService.createErrorAlert(e));
      valid = false;
    }

    if (valid) {
      this.scenarioAdjustmentsGridOptions.data.push(val);
      this.scenarioAdjustment = {};
      this.setScenarioAdjustmentTotal();
    }

  }

  deleteScenarioAdjustment() { }

  formatAdjustmentAmount() {
    if (angular.isNumber(this.scenarioAdjustment.adjustmentAmount)) {
      this.scenarioAdjustment.adjustmentAmount = this.formatDecimal(this.scenarioAdjustment.adjustmentAmount, 3);
    }
  }

  formatEnterpriseValue() {
    if (angular.isNumber(this.outcomeScenario.enterpriseValue)) {
      this.outcomeScenario.enterpriseValue = this.formatDecimal(this.outcomeScenario.enterpriseValue, 2);
    }
  }

  formatDecimal(number: number, fractionalDigits: number): number {
    const val = number.toFixed(fractionalDigits);
    return +val;
  }

  //#endregion

  //#region Methods: Private

  private loadData() {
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

  private validateScenario(): boolean {
    let valid = true;
    const errors: string[] = [];
    this.uiAlertsService.clearAlerts();

    if (!this.outcomeScenario) {
      errors.push('Outcome Scenario required');
      return false;
    }

    if (!this.outcomeScenario.name) {
      errors.push('Scenario Name is required');
    }

    if (!this.outcomeScenario.enterpriseValue || this.outcomeScenario.enterpriseValue < 0) {
      errors.push('Enterprise Value must be positive');
    }

    if (this.outcomeScenario.enterpriseValue > -1 *this.totalAdjustments) {
      errors.push('The negative amount of the Total Adjustments should not be greater than the positive amount of the Enterprise Value');
    }

    if (errors.length > 0) {
      errors.forEach(e => this.uiAlertsService.createErrorAlert(e));
      valid = false;
    }

    return valid;
  }

  private setScenarioAdjustmentTotal() {

    let totalItem = this.totalAdjustmentItem;
    const data = this.scenarioAdjustmentsGridOptions.data;

    if(totalItem === null) {
      totalItem = {
        adjustmentId: -1,
        adjustmentName: 'Total Adjustments'
      };
    } else {
      const idx = data.indexOf(totalItem);
      data.splice(idx, 1, )
    }

    totalItem.adjustmentAmount = this.totalAdjustments;
    data.push(totalItem);
  
  }

  //#endregion

}

(function () {
  angular.module("admin.analytics")
    .controller("adminAnalyticsOutcomeScenarioDetailController", adminAnalyticsOutcomeScenarioDetailControllerFactory);

  //Injection notation needed for proper minification
  adminAnalyticsOutcomeScenarioDetailControllerFactory.$inject = [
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

  var controller: AdminAnalyticsOutcomeScenarioDetailController;

  function adminAnalyticsOutcomeScenarioDetailControllerFactory(
    analyticsSvc: AdminAnalyticsService,
    analyticsGatewaySvc: AnalyticsGatewayService,
    $scope,
    $state,
    $uibModal,
    $log,
    $localStorage,
    uiAlertsService,
    $q
  ) {
    return controller
      ? controller
      : controller = new AdminAnalyticsOutcomeScenarioDetailController(
          analyticsSvc,
          analyticsGatewaySvc,
          $scope,
          $state,
          $uibModal,
          $log,
          $localStorage,
          uiAlertsService,
          $q
        );
  }

})();

}
