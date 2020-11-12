namespace admin.analytics {

    //#region Constants
    const DefaultAdjustmentToTotalConsideration: ScenarioAdjustment[] = [
        { adjustmentName: 'Cash on the Balance Sheet', adjustmentAmount: 0 },
        { adjustmentName: 'Debt Repayment (Unlisted)', adjustmentAmount: 0 },
        { adjustmentName: 'Broker Fees', adjustmentAmount: 0 },
        { adjustmentName: 'Legal Fees', adjustmentAmount: 0 },
        { adjustmentName: 'Accounting Fees', adjustmentAmount: 0 },
        { adjustmentName: 'Escrow Agent Fee\'s', adjustmentAmount: 0 },
        { adjustmentName: 'Payment Agent Fee\'s', adjustmentAmount: 0 },
        { adjustmentName: 'Net WC Adjustment', adjustmentAmount: 0 },
    ];

    //#endregion

    class AdminAnalyticsOutcomeScenarioDetailController implements ng.IController {

        //#region Fields: Public
        readonly MaxAllowedValue = 999999999999;
        scenarioId: number;
        outcomeScenario: OutcomeScenario;
        scenarioAdjustment: ScenarioAdjustment = {};
        selectedScenarioAdjustments: ScenarioAdjustment[] = [];
        spinnerStatus = { active: false };
        outcomeScenarioForm: IFormController;
        scenarioAdjustmentsForm: IFormController;

        public proposedSeries: ProposedSeries[];
        public selectedProposedSeries: ProposedSeries[];

        actionList: Readonly<uic.types.ICallbackAction[]> = [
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
                displayName: 'Execute Outcome Scenario',
                action: () => this.modalOutcomeScenarios(),
                safeForReadOnly: false,
                disabled: false
            },
            {
                displayName: "Exit without Saving",
                action: () => this.exit(),
                safeForReadOnly: false,
                disabled: false,
            },
        ];

        scenarioAdjustmentsGridOptions = {
            showColumnFooter: true,
            columnDefs: [
                {
                    field: 'adjustmentName',
                    displayName: 'Adjustment to Total Consideration',
                    enableColumnMenu: false,
                    cellTemplate: `
                        <div class="ui-grid-cell-contents" ng-mouseenter="hover = true" ng-mouseleave="hover = false" title="TOOLTIP">
                          <b ng-if="row.entity.adjustmentId !== -1" ng-class="{ 'capcontrols-red': row.entity.adjustmentAmount < 0 }">
                            {{row.entity.adjustmentName}}
                          </b>
                          <a class="btn btn-small capcontrols-btn-edit"  "ng-mouseenter="hover = true"  ng-style="hover ? { display: 'inline' } : {display: 'none'}">
                          Edit
                          </a>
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
                    cellFilter: 'customCurrency',
                    footerCellFilter: 'number : 2',
                    aggregationType: this.uiGridConstants.aggregationTypes.sum,
                    aggregationHideLabel: true,
                    type: 'number',
                    headerCellClass: 'grid-align-left',
                    editableCellTemplate: `
                        <input id="{{'grid-adjustment-amount-'+col.uid}}" ui-grid-editor
                                  type="text" ui-number-mask ui-negative-number
                                  ng-model="MODEL_COL_FIELD"
                                  class="form-control input-sm text-right"
                                  min="${-this.MaxAllowedValue}" ng-min="${-this.MaxAllowedValue}"
                                  max="${this.MaxAllowedValue}" ng-max="${this.MaxAllowedValue}" />
                      `,
                    cellTemplate: `
                        <div class="ui-grid-cell-contents ui-grid-cellNav" ng-mouseenter="hover = true" ng-mouseleave="hover = false" title="TOOLTIP">
                          <b ng-class="{ 'capcontrols-red': row.entity.adjustmentAmount < 0 }">
                            {{row.entity.adjustmentAmount | number:2}}
                          </b>
                          <a class="btn btn-small capcontrols-btn-edit"  "ng-mouseenter="hover = true"  ng-style="hover ? { display: 'inline' } : {display: 'none'}">
                          Edit
                          </a>
                        </div>
                      `,
                    footerCellTemplate: `
                        <div class="ui-grid-cell-contents" ng-class="{ 'capcontrols-red': col.getAggregationValue() < 0 }">
                          <span>{{ col.getAggregationValue() | number:2 }}</span>
                        </div>
                      `,
                    validators: {
                        maxAllowedValue: this.MaxAllowedValue,
                        minAllowedValue: -this.MaxAllowedValue,
                    }
                }
            ],
            data: [] as ScenarioAdjustment[],
        };
        isNew = false;
        scenarioType = OutcomeScenarioType.Standard;
        //#endregion

        //#region Fields: Private
        //#endregion

        //#region Properties: Public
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

        get isPIU() {
            return this.scenarioType === OutcomeScenarioType.PIU;
        }

        getValidationFailedHandler() {
            return (oldValue, newValue, rowEntity, colDef) => this.onValidationFailed(oldValue, newValue, rowEntity, colDef)
        }
        //#endregion 

        //#region Properties: Private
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
        //#endregion

        //#region Constructor
        public static $inject: string[] = [
            'analyticsSvc',
            '$scope',
            '$state',
            '$uibModal',
            '$localStorage',
            'uiAlertsService',
            'uiGridConstants',
            'uiGridValidateService',
            'validationService',
            '$q'
        ];

        constructor(
            public analyticsSvc: AdminAnalyticsService,
            private $scope: ng.IScope,
            private $state: ng.ui.IStateService,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private $localStorage: LocalStorageService,
            private uiAlertsService: IUiAlertsService,
            private uiGridConstants: uiGrid.IUiGridConstants,
            private uiGridValidateService,
            private validationService: ValidationService,
            private $q: IQService
        ) {
            this.scenarioId = Number($state.params.id);
            if (this.$state.current.resolve) {
                this.scenarioType = this.$state.current.resolve.type && this.$state.current.resolve.type();
            }

            uiAlertsService.clearAlerts();
            this.initOutcomeScenario();
            this.initOutcomeScenarioOptions();
            this.setUIGridValidators();
        }
        //#endregion

        // #region Actions
        save() {
            this.saveScenario()
                .then(res => {
                    if (res.successful && this.isNew && this.scenarioId) {
                        this.outcomeScenario.scenarioId = this.scenarioId;
                        this.analyticsSvc.navigateToOutcomeScenarioEditPage(this.outcomeScenario);
                    } else if (res.successful) {
                        this.loadData();
                    }
                });
        }

        saveAndExit() {
            this.saveScenario()
                .then(result => {
                    if (result.successful) {
                        this.exit();
                    }
                });
        }

        saveAndExecute() {
            this.saveScenario()
                .then(result => {
                    if (result.successful) {
                        this.modalOutcomeScenarios();
                    }
                });
        }

        exit() {
            this.analyticsSvc.navigateToOutcomeScenarioList();
        }
        //#endregion

        //#region Methods: Public

        setScenarioAdjustment() {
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

            if (val.adjustmentAmount > this.MaxAllowedValue) {
                errors.push('"Adjustment Amount" maximum value allowed is $999,999,999,999');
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

        modalOutcomeScenarios() {
            var uibModalInstance = this.openReportModal({
                data: () => ({
                    title: 'Execute Outcome Scenarios',
                    reportCode: 'Outcome_Scenarios',
                    filterCodes: ['ReportType'],
                    isInteractive: true
                } as IAnalyticsReportModal)
            });
        }

        //#endregion

        //#region Methods: Private

        private saveScenario(): IPromise<ISaveResult> {
            const valid = this.validateScenario();

            if (!valid) {
                return Promise.resolve({ successful: false } as ISaveResult);
            }

            this.uiAlertsService.createSavingAlert();

            const resultProm = this.scenarioId
                ? this.updateScenario()
                : this.createScenario();

            return resultProm
                .then(result => {
                    this.onSaved(result);
                    if (result.createdIds && result.createdIds[0] && !isNaN(+result.createdIds[0])) {
                        this.scenarioId = +result.createdIds[0];
                    }
                    return result;
                })
                .catch(e => {
                    console.error(e);
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(`Error while saving: ${e.message || e.statusText || ''}`);
                    return { successful: false } as ISaveResult;
                });
        }

        private initOutcomeScenario() {
            if (this.scenarioId) {
                this.loadData();
            } else {
                this.isNew = true;
                this.scenarioAdjustmentsGridOptions.data = DefaultAdjustmentToTotalConsideration;
                this.outcomeScenario = {
                    scenarioType: this.scenarioType,
                    name: undefined,
                    enterpriseValue: undefined,
                    exitDate: undefined,
                } as OutcomeScenario
            }
        }

        private loadData() {
            this.spinnerStatus.active = true;
            const dataPromise = this.analyticsSvc.getOutcomeScenario(this.scenarioId);

            dataPromise.then(result => {
                this.outcomeScenario = result.data;
                this.scenarioAdjustmentsGridOptions.data = result.data && result.data.scenarioAdjustmentList || [];
            });
            dataPromise.catch((e: Error) => {
                this.uiAlertsService.createErrorAlert(e.message);
            });
            dataPromise.finally(() => {
                this.spinnerStatus.active = false;
            });

        }

        private initOutcomeScenarioOptions() {
            //this.spinnerStatus.active = true;
            this.analyticsSvc.getOutcomeScenarioOptions().then(result => {
                this.proposedSeries = result.data.proposedSeries;
            }).catch((e: Error) => {
                this.uiAlertsService.createErrorAlert(e.message);
            }).finally(() => {
                //this.spinnerStatus.active = false;
            });
        }

        private onValidationFailed(oldValue, newValue, rowEntity, colDef) {
            console.log('Validation Failed', rowEntity, colDef);
        }

        private setUIGridValidators() {
            this.setMaxAllowedValueValidator();
            this.setMinAllowedValueValidator();
        }

        private setMaxAllowedValueValidator() {
            this.uiGridValidateService.setValidator(
                'maxAllowedValue',
                (argument: number) => (oldValue: number, newValue: number, rowEntity, colDef) => newValue <= argument,
                (argument: number) => `maximum value allowed is ${argument}`
            );
        }
        private setMinAllowedValueValidator() {
            this.uiGridValidateService.setValidator(
                'minAllowedValue',
                (argument: number) => (oldValue: number, newValue: number, rowEntity, colDef) => newValue >= argument,
                (argument: number) => `minimum value allowed is ${argument}`
            );
        }

        private validateScenario(): boolean {
            this.validationService.setFormDirty(this.outcomeScenarioForm);
            this.outcomeScenarioForm.$setDirty();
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
                errors.push('"Enterprise Value" must be positive');
            } else if (this.outcomeScenario.enterpriseValue > this.MaxAllowedValue) {
                errors.push('"Enterprise Value" maximum value allowed is $999,999,999,999');
            }

            if (this.outcomeScenario.enterpriseValue < (-1 * this.totalAdjustments)) {
                errors.push('The negative amount of the Total Adjustments should not be greater than the positive amount of the Enterprise Value');
            }

            if (this.outcomeScenario.scenarioType === OutcomeScenarioType.PIU) {
                if (!this.outcomeScenario.investorBuyInValue || this.outcomeScenario.investorBuyInValue < 0) {
                    errors.push('Investor Buy-In Value must be positive');
                }
            }

            const hasInvalidScenarioAdjustment = _.any(this.scenarioAdjustmentList, scenarioAdjustment => {
                return scenarioAdjustment.adjustmentAmount > this.MaxAllowedValue
                    || scenarioAdjustment.adjustmentAmount < -this.MaxAllowedValue;
            });

            if (hasInvalidScenarioAdjustment) {
                errors.push(`"Scenario Adjustments" has invalid "Adjustment Amount" (maximum value allowed is ${this.MaxAllowedValue} and minimum is ${-this.MaxAllowedValue})`);
            }

            if (errors.length > 0) {
                errors.forEach(e => this.uiAlertsService.createErrorAlert(e));
                valid = false;
            }

            return valid;
        }

        private createScenario() {
            return this.analyticsSvc.createOutcomeScenario(this.outcomeScenarioDto);
        }

        private updateScenario() {
            return this.analyticsSvc.updateOutcomeScenario(this.outcomeScenarioDto, this.scenarioId);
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

        private openReportModal(resolve: any) {
            return this.$uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Analytics/Reports/admin.analytics.report.modal.tmpl.html',
                controller: 'AdminAnalyticsReportModalController',
                controllerAs: 'ctrl',
                backdrop: 'static',
                keyboard: false,
                size: 'sm',
                resolve: { ...resolve }
            })
        }

        //#endregion

    }

    (function () {
        angular.module('admin.analytics')
            .controller('adminAnalyticsOutcomeScenarioDetailController', AdminAnalyticsOutcomeScenarioDetailController);
    })();

}
