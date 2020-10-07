namespace admin.analytics {

  const DefaultAdjustmentToTotalConsideration: ScenarioAdjustment[] = [
    { adjustmentName: 'Cash on the Balance Sheet', adjustmentAmount: 0 },
    { adjustmentName: 'Debt Repayment', adjustmentAmount: 0 },
    { adjustmentName: 'Broker Fees', adjustmentAmount: 0 },
    { adjustmentName: 'Legal Fees', adjustmentAmount: 0 },
    { adjustmentName: 'Accounting Fees', adjustmentAmount: 0 },
    { adjustmentName: 'Escrow Agent Fee\'s', adjustmentAmount: 0 },
    { adjustmentName: 'Payment Agent Fee\'s', adjustmentAmount: 0 },
    { adjustmentName: 'Net WC Adjustment', adjustmentAmount: 0 },
  ]

  const BAMLColors = {
    blue: '#012169',
    red: '#e31837'
  }
  const CertentColors = {
    primary: '#e34700'
  }
  class AdminAnalyticsOutcomeScenarioDetailController implements ng.IController {

    scenarioId: number;
    outcomeScenario: OutcomeScenario = {};
    scenarioAdjustment: ScenarioAdjustment = {};
    selectedScenarioAdjustments: ScenarioAdjustment[] = [];
    spinnerStatus = { active: false }
    outcomeScenarioForm: IFormController;
    scenarioAdjustmentsForm: IFormController;

    actionList: uic.types.ICallbackAction[] = [
      {
        displayName: "Save",
        action: () => this.save(),
        safeForReadOnly: false,
        disabled: false,
      },
      {
        displayName: "Save and Exit",
        action: () => this.saveAndExit(),
        safeForReadOnly: false,
        disabled: false,
      },
      {
        displayName: "Save and Execute",
        action: () => this.saveAndExecute(),
        safeForReadOnly: false,
        disabled: false,
      },
      {
        displayName: "Exit without Saving",
        action: () => this.exit(),
        safeForReadOnly: false,
        disabled: false,
      },
    ];

    scenarioAdjustmentsGridOptions: uiGrid.IGridOptions = {
      showColumnFooter: true,
      columnDefs: [
        {
          field: 'adjustmentName',
          displayName: 'Adjustment to Total Consideration',
          enableColumnMenu: false,
          cellTemplate: `
            <div class="ui-grid-cell-contents">
              <span ng-if="row.entity.adjustmentId !== -1" ng-style="{ color: row.entity.adjustmentAmount >= 0 ? '${BAMLColors.blue}' : '${BAMLColors.red}' }">
                {{row.entity.adjustmentName}}
              </span>
              <span ng-if="row.entity.adjustmentId === -1">
                {{row.entity.adjustmentName}}
              </span>
            </div>
          `,
          footerCellTemplate: `
            <div>Total Adjustments<div>
          `
        },
        {
          field: 'adjustmentAmount',
          displayName: 'Adjustment Amount (+/-)',
          enableColumnMenu: false,
          cellFilter: 'number : 2',
          footerCellFilter: 'number : 2',
          aggregationType: this.uiGridConstants.aggregationTypes.sum,
          aggregationHideLabel: true,
          type: 'number',
          headerCellClass: 'grid-align-left',
          cellTemplate: `
            <div class="ui-grid-cell-contents ui-grid-cellNav" ng-mouseenter="hover = true" ng-mouseleave="hover = false" title="TOOLTIP">
              <span ng-style="{ color: row.entity.adjustmentAmount >= 0 ? '${BAMLColors.blue}' : '${BAMLColors.red}' }">
                {{row.entity.adjustmentAmount}}
              </span>
              <a class="btn btn-small"  "ng-mouseenter="hover = true"  ng-style="hover ? { display: 'inline', color: '${CertentColors.primary}' } : {display: 'none'}">
              Edit
              </a>
            </div>
          `,
          footerCellTemplate: `
            <div class="ui-grid-cell-contents" ng-style="{ color: col.getAggregationValue() >= 0 ? '${BAMLColors.blue}' : '${BAMLColors.red}' }">
              <span>{{ col.getAggregationValue() }}</span>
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

    get saveChanges() {
      return (rowEntity, oldValue, colDef) => this.save();
    }

    get safeForReadOnly(): boolean {
      return this.$localStorage.userProfileLocal.securityLevel >= 2;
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

    private get scenarioAdjustmentList(): ScenarioAdjustment[] {
      return this.scenarioAdjustmentsGridOptions.data as any[];
    }

    private get outcomeScenarioDto(): OutcomeScenario {
      const dto = { ...this.outcomeScenario };
      dto.scenarioAdjustmentList = this.scenarioAdjustmentList;
      return dto;
    }

    constructor(
      public analyticsSvc: AdminAnalyticsService,
      private analyticsGatewaySvc: AnalyticsGatewayService,
      private $scope: ng.IScope,
      private $state: ng.ui.IState,
      private $uibModal: ng.ui.bootstrap.IModalService,
      private $localStorage: LocalStorageService,
      private uiAlertsService,
      private uiGridConstants,
      private $q: IQService
    ) {
      this.scenarioId = Number($state.params.id);

      this.scenarioAdjustmentsGridOptions.data = DefaultAdjustmentToTotalConsideration;
      uiAlertsService.clearAlerts();

      this.initOutcomeScenario();

      analyticsSvc.isInitialized.initialized = true;
    }

    // #region Actions
    async save() {
      const res = await this.saveScenario();
      if (res && this.scenarioId) {
        window.location.href = `/em/Administration/Analytics/OutcomeScenario#/Scenario/${this.scenarioId}`;
      }
    }

    async saveAndExit() {
      const result = await this.saveScenario();
      if (result) {
        this.exit();
      }
    }

    async saveAndExecute() {
      const result = await this.saveScenario();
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
        this.scenarioAdjustmentList.push(val);
        this.scenarioAdjustment = {};
      }

    }

    deleteScenarioAdjustment() {
      this.selectedScenarioAdjustments.forEach(i => {
        const idx = this.scenarioAdjustmentList.indexOf(i);
        if (idx > -1) {
          this.scenarioAdjustmentList.splice(idx, 1);
        }
      });
    }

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

    private saveScenario(): Promise<boolean> {
      let response = false;
      const valid = this.validateScenario();

      if (!valid) {
        return Promise.resolve(response);
      }

      this.uiAlertsService.createSavingAlert();

      const resultProm = this.scenarioId
        ? this.updateScenario()
        : this.createScenario()

      return resultProm
        .then(result => {
          this.onSaved(result);
          if (result.createdIds && result.createdIds[0] && !isNaN(+result.createdIds[0])) {
            this.scenarioId = +result.createdIds[0];
          }
          return result.successful;
        })
        .catch(e => {
          console.error(e);
          this.uiAlertsService.addErrorAlert('Error while saving');
          return false;
        });
    }

    private initOutcomeScenario() {
      if (this.scenarioId) {
        this.loadData();
      }
    }

    private loadData() {
      this.analyticsSvc.isInitialized.initialized = false;
      const dataPromise = this.analyticsSvc.getOutcomeScenario(this.scenarioId);
  
      dataPromise.then(result => {
        this.outcomeScenario = result;
      });
      dataPromise.catch(response => {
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

      if (!this.outcomeScenario.exitDate) {
        errors.push('Exit Date is required');
      }

      if (!this.outcomeScenario.enterpriseValue || this.outcomeScenario.enterpriseValue < 0) {
        errors.push('Enterprise Value must be positive');
      }

      if (this.outcomeScenario.enterpriseValue < (-1 * this.totalAdjustments)) {
        errors.push('The negative amount of the Total Adjustments should not be greater than the positive amount of the Enterprise Value');
      }

      if (errors.length > 0) {
        errors.forEach(e => this.uiAlertsService.createErrorAlert(e));
        valid = false;
      }

      return valid;
    }

    private async createScenario() {
      const result = await this.analyticsSvc.createOutcomeScenario(this.outcomeScenarioDto);
      return result;
    }

    private async updateScenario() {
      const result = await this.analyticsSvc.updateOutcomeScenario(this.outcomeScenarioDto, this.scenarioId);
      return result;
    }

    private onSaved(result: ISaveResult) {

      this.uiAlertsService.clearAlerts();
  
      if (result.successful) {
        const hasWarns = result.warnings && result.warnings.length;
        this.uiAlertsService.createSavedAlert(alert);
  
        if (hasWarns) {
          result.warnings.forEach(w => this.uiAlertsService.createWarningAlerts(w));
        }
        return;
      }

      if (result.errors && result.errors.length) {
        result.warnings.forEach(e => this.uiAlertsService.createErrorAlert(e));
      }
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
      "$localStorage",
      "uiAlertsService",
      "uiGridConstants",
      "$q"
    ];

    var controller: AdminAnalyticsOutcomeScenarioDetailController;

    function adminAnalyticsOutcomeScenarioDetailControllerFactory(
      analyticsSvc: AdminAnalyticsService,
      analyticsGatewaySvc: AnalyticsGatewayService,
      $scope: ng.IScope,
      $state: ng.ui.IState,
      $uibModal: ng.ui.bootstrap.IModalService,
      $localStorage: LocalStorageService,
      uiAlertsService,
      uiGridConstants,
      $q: IQService
    ) {
      return controller ? controller : controller = new AdminAnalyticsOutcomeScenarioDetailController(
          analyticsSvc,
          analyticsGatewaySvc,
          $scope,
          $state,
          $uibModal,
          $localStorage,
          uiAlertsService,
          uiGridConstants,
          $q
        );
    }

  })();

}
