namespace admin.analytics {

    const DefaultAdjustmentToTotalConsideration: ScenarioAdjustment[] = [
        { adjustmentName: 'Cash on the Balance Sheet', adjustmentAmount: 0 },
        { adjustmentName: 'Debt Repayment (Unlisted)', adjustmentAmount: 0 },
        { adjustmentName: 'Broker Fees', adjustmentAmount: 0 },
        { adjustmentName: 'Legal Fees', adjustmentAmount: 0 },
        { adjustmentName: 'Accounting Fees', adjustmentAmount: 0 },
        { adjustmentName: 'Escrow Agent Fees', adjustmentAmount: 0 },
        { adjustmentName: 'Payment Agent Fees', adjustmentAmount: 0 },
        { adjustmentName: 'Net WC Adjustment', adjustmentAmount: 0 },
    ];

    class AdminAnalyticsOutcomeScenarioDetailController implements ng.IController {

        //#region Fields: Public
        public readonly MaxAllowedValue = 999999999999.99;
        public scenarioId: number;
        public outcomeScenario: OutcomeScenario;
        public scenarioAdjustment: ScenarioAdjustment = {};
        public selectedScenarioAdjustments: ScenarioAdjustment[] = [];
        public spinnerStatus = { active: false };
        public outcomeScenarioForm: IFormController;
        public scenarioAdjustmentsForm: IFormController;

        public proposedSeries: ProposedSeries[];
        public selectedProposedSeries: ProposedSeries[];

        public actionList: Readonly<uic.types.ICallbackAction[]> = [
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
                displayName: "Save and Execute",
                action: () => this.saveAndExecute(),
                safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin,
                disabled: false,
                hide: () => !this.scenarioId,
            },
            {
                displayName: 'Execute Outcome Scenario',
                action: () => this.openExecuteOutcomeScenarioModal(),
                safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin,
                disabled: false,
                hide: () => !this.scenarioId
            },
            {
                displayName: "Exit without Saving",
                action: () => this.exit(),
                safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin,
                disabled: false,
            },
        ];

        public scenarioAdjustmentsGridOptions = {
            showColumnFooter: true,
            columnDefs: [
                {
                    field: 'adjustmentName',
                    displayName: 'Adjustment to Total Consideration',
                    enableColumnMenu: false,
                    cellTemplate: `
                        <div class="ui-grid-cell-contents ui-grid-cell-editable" ng-if="row.entity.adjustmentId !== -1">
                          <b class="ui-grid-cell-contents ui-grid-cell-editable" title="TOOLTIP"
                            ng-class="{ 'capcontrols-red': row.entity.adjustmentAmount < 0 }">
                            {{row.entity.adjustmentName}}
                          </b>
                        </div>
                      `,
                    footerCellTemplate: `<div>Total Adjustments<div>`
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
                                  type="text"
                                  ng-model="MODEL_COL_FIELD"
                                  class="form-control input-sm text-right"
                                  min="${-this.MaxAllowedValue}" ng-min="${-this.MaxAllowedValue}"
                                  max="${this.MaxAllowedValue}" ng-max="${this.MaxAllowedValue}" />
                      `,
                    cellTemplate: `
                        <div class="ui-grid-cell-contents ui-grid-cellNav ui-grid-cell-editable">
                          <b class="ui-grid-cell-contents ui-grid-cellNav ui-grid-cell-editable" title="TOOLTIP"
                            ng-class="{ 'capcontrols-red': row.entity.adjustmentAmount < 0 }">
                              {{row.entity.adjustmentAmount | number:2}}
                          </b>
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

        public isNew = false;
        public scenarioType = OutcomeScenarioType.Standard;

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
            '$q',
            'reportSvc',
            'roleEnum'
        ];

        constructor(
            public analyticsSvc: AdminAnalyticsService,
            private $scope: ng.IScope,
            private $state: ng.ui.IStateService,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private $localStorage: LocalStorageService,
            private uiAlertsService: uic.UiAlertsService,
            private uiGridConstants: uiGrid.IUiGridConstants,
            private uiGridValidateService,
            private validationService: ValidationService,
            private $q: IQService,
            private reportService: ReportService,
            private roleEnum: RoleEnum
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

        public get userProfileLocal() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        public get addScenarioAdjustmentBtnDisabled() {
            return !this.scenarioAdjustment
                || !this.scenarioAdjustment.adjustmentName
        }

        public get saveChanges() {
            return (rowEntity, oldValue, colDef) => this.save();
        }

        public get safeForReadOnly(): boolean {
            return this.userProfileLocal.securityLevel >= 2 || this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin;
        }

        public get isPIU() {
            return this.scenarioType === OutcomeScenarioType.PIU;
        }

        public getValidationFailedHandler() {
            return (oldValue, newValue, rowEntity, colDef) =>
                this.onValidationFailed(oldValue, newValue, rowEntity, colDef)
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
            const scenarioAdjustmentList = this.scenarioAdjustmentList.map(scenarioAdjustment => ({
                ...scenarioAdjustment,
                adjustmentAmount: Number(parseFloat(scenarioAdjustment.adjustmentAmount as any).toFixed(2))
            }));
            const dto = {
                ...this.outcomeScenario,
                enterpriseValue: Number(parseFloat(this.outcomeScenario.enterpriseValue as any).toFixed(2)),
                investorBuyInValue: Number(parseFloat(this.outcomeScenario.investorBuyInValue as any).toFixed(6)),
                scenarioAdjustmentList
            } as OutcomeScenario;
            return dto;
        }

        private save() {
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

        private saveAndExit() {
            this.saveScenario()
                .then(result => {
                    if (result.successful) {
                        this.exit();
                    }
                });
        }

        private saveAndExecute() {
            this.saveScenario()
                .then(result => {
                    if (result.successful) {
                        this.openExecuteOutcomeScenarioModal();
                    }
                });
        }

        exit() {
            this.analyticsSvc.navigateToOutcomeScenarioList();
        }

        public setScenarioAdjustment() {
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

        public deleteScenarioAdjustment() {
            this.selectedScenarioAdjustments.forEach(i => {
                const idx = this.scenarioAdjustmentList.indexOf(i);
                if (idx > -1) {
                    this.scenarioAdjustmentList.splice(idx, 1);
                }
            });
        }

        public formatAdjustmentAmount() {
            if (angular.isNumber(this.scenarioAdjustment.adjustmentAmount)) {
                this.scenarioAdjustment.adjustmentAmount = this.formatDecimal(this.scenarioAdjustment.adjustmentAmount, 3);
            }
        }

        public formatEnterpriseValue() {
            if (angular.isNumber(this.outcomeScenario.enterpriseValue)) {
                this.outcomeScenario.enterpriseValue = this.formatDecimal(this.outcomeScenario.enterpriseValue, 2);
            }
        }

        public formatDecimal(number: number, fractionalDigits: number): number {
            const val = number.toFixed(fractionalDigits);
            return +val;
        }

        public openExecuteOutcomeScenarioModal() {
            var outcomeScenariosFilter = this.createOutcomeScenariosFilter(this.scenarioId);

            var uibModalInstance = this.openReportModal({
                data: () => ({
                    title: 'Execute Outcome Scenarios',
                    reportCode: 'Outcome_Scenarios',
                    filterCodes: ['ReportType', 'IncProfitInterest'],
                    isInteractive: false,
                    filters: [outcomeScenariosFilter]
                })
            });
        }

        private createOutcomeScenariosFilter(scenarioId: number): ReportFilterDTO {
            return {
                id: 0,
                filterType: FilterType.DropDown,
                filterCode: 'OutcomeScenarios',
                filterName: 'outcomeScenarios',
                isRange: true,
                reportFilterItems: [{
                    id: 'scenarioId',
                    isSelected: true,
                    value: scenarioId
                }],
            };
        }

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
                errors.push('"Enterprise Value" must be positive and less than $999,999,999,999.99');
            }

            if (this.outcomeScenario.enterpriseValue < (-1 * this.totalAdjustments)) {
                errors.push('The negative amount of the Total Adjustments should not be greater than the positive amount of the Enterprise Value');
            }

            if (this.outcomeScenario.scenarioType === OutcomeScenarioType.PIU) {
                if (!this.outcomeScenario.investorBuyInValue || this.outcomeScenario.investorBuyInValue < 0) {
                    errors.push('Investor Buy-In Value Per Share must be positive');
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
    }

    (function () {
        angular.module('admin.analytics')
            .controller('adminAnalyticsOutcomeScenarioDetailController', AdminAnalyticsOutcomeScenarioDetailController);
    })();

}
