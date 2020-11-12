namespace admin.analytics {

    const saveErrorMessage = 'There are missing fields or wrong values required for save. See the fields indicated below.';
    const carveOutSegmentsMustNotOverlapMessage = 'Carve-Out detail segments must increase monotonically.';

    class AdminAnalyticsCarveOutDetailController implements ng.IController {

        //#region  Fields: Private
        private carveOutId: number;
        private carveOutJson: string;
        //#endregion

        //#region Fields: Public
        public detailsTitle: string;
        public detailsStartValueLabel: string;
        public detailsEndValueLabel: string;
        public detailsRangeLabel: string;
        public rateOrAmountLabel: string;

        public carveOut: IManagementCarveOut = {} as any;
        public detail: ICarveOutValueDetail;
        public selectedItems: ICarveOutValueDetail[] = [];
        public columnDefs: uiGrid.IColumnDef[] = [];
        public dataSourcePromise: Promise<ICarveOutValueDetail[]>;

        public carveOutForm: IFormController;
        public detailsForm: IFormController;

        public actions: uic.types.ICallbackAction[] = [
            { displayName: 'Save', action: () => this.save(), safeForReadOnly: false, disabled: false },
            { displayName: 'Save and Exit', action: () => this.saveAndExit(), safeForReadOnly: false, disabled: false },
            { displayName: 'Exit without Saving', action: () => this.exit(), safeForReadOnly: true, disabled: false },
        ];

        public YNValues = [
            { value: false, label: 'No' },
            { value: true, label: 'Yes' },
        ];
        //#endregion

        //#region Accessors: Public
        public get isNew(): boolean {
            return !this.carveOutId;
        }

        public get isVariable(): boolean {
            return this.carveOut.carveOutBasis === CarveOutBasis.VariableAmount ||
                this.carveOut.carveOutBasis === CarveOutBasis.VariableRates;
        }

        public get isRate(): boolean {
            return this.carveOut.carveOutBasis === CarveOutBasis.VariableRates ||
                this.carveOut.carveOutBasis === CarveOutBasis.FixedRate;
        }

        public get safeForReadOnly(): boolean {
            return this.$localStorage.userProfileLocal.securityLevel >= 2;
        }

        public get minRateOrAmount(): number {
            return this.isRate ? 0 : 0.01;
        }

        public get maxRateOrAmount(): number {
            return this.isRate ? 100 : Number.MAX_SAFE_INTEGER;
        }

        public get minDetailEndValue(): number {
            return Number((this.detail.startValue + 0.01).toFixed(2));
        }

        public get maxDetailRange(): number {
            return this.isRate ? 100 : 999999999;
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
            this.carveOutId = Number($state.params.id);
            analyticsSvc.isInitialized.initialized = true;
            uiAlertsService.clearAlerts();

            if (this.isNew) {
                this.initNewCarveOut();
                this.clearDetail();
                this.dataSourcePromise = Promise.resolve(this.carveOut.details);
            } else {
                this.loadData().then(() => this.dataSourcePromise = Promise.resolve(this.carveOut.details));
            }

            this.updateLabelsBasedOnSelection();

            this.saveState();
            this.$window.onbeforeunload = (event: BeforeUnloadEvent) => {
                if (JSON.stringify(this.carveOut) !== this.carveOutJson) {
                    return false; // there are unsaved changes
                }
            };
        }
        //#endregion

        //#region Methods: Public
        public save() {
            return this.persistCarveOut(false);
        }

        public saveAndExit() {
            return this.persistCarveOut(true);
        }

        public exit(): void {
            this.analyticsSvc.navigateToCarveOutListPage();
        }

        public addNew(): void {
            if (this.detailsForm.$invalid) {
                this.validationService.setFormDirty(this.detailsForm);
            }
            else if (this.isInvalidDetail()) {
                this.uiAlertsService.clearAndError(null, carveOutSegmentsMustNotOverlapMessage);
            }
            else {
                this.uiAlertsService.clearAlerts();
                this.carveOut.details.push({ ...this.detail });
                this.carveOut.details.sort((a, b) => a.startValue - b.startValue);
                this.clearDetail();
                this.initNextDetail();
                this.detailsForm.$setPristine();
            }
        }

        public deleteSelected(): void {
            this.selectedItems.forEach(x => {
                const index = this.carveOut.details.findIndex(y =>
                    y.startValue === x.startValue &&
                    y.endValue === x.endValue &&
                    y.range === x.range
                );
                if (index > -1) {
                    this.carveOut.details.splice(index, 1);
                }
            });
            this.selectedItems = [];
        }
        //#endregion

        //#region Methods: Private
        private saveState(): void {
            this.carveOutJson = JSON.stringify(this.carveOut);
        }

        private initNewCarveOut(): void {
            this.carveOut = <IManagementCarveOut>{
                carveOutBasis: CarveOutBasis.FixedAmount,
                details: [],
                issueDate: new Date(),
                payoutBasis: PayoutBasis.EnterpriseValue,
            };
        }

        private clearDetail(): void {
            this.detail = <ICarveOutValueDetail>{};
        }

        private initNextDetail(): void {
            const endValues = this.carveOut.details
                .map(x => x.endValue === null ? Number.POSITIVE_INFINITY : x.endValue);
            const maxValue = Math.max(...endValues);
            if (maxValue !== Number.POSITIVE_INFINITY) {
                this.detail.startValue = maxValue + 1;
            }
        }

        private persistCarveOut(shouldExit: boolean) {
            this.uiAlertsService.clearAlerts();
            this.validationService.setFormDirty(this.carveOutForm);

            if (this.carveOutForm.$invalid) {
                this.uiAlertsService.createErrorAlert(saveErrorMessage);
                return;
            }

            if (!this.isValidDetails(this.carveOut.details)) {
                this.uiAlertsService.createErrorAlert(carveOutSegmentsMustNotOverlapMessage);
                return;
            }

            this.analyticsSvc.isInitialized.initialized = false;
            this.uiAlertsService.createSavingAlert();

            return this.isNew
                ? this.createCarveOut(shouldExit)
                : this.updateCarveOut(shouldExit);
        }

        private createCarveOut(shouldExit: boolean) {
            return this.analyticsSvc.createCarveOut(this.carveOut)
                .then(result => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createSavedAlert();
                    this.saveState();
                    if (shouldExit) {
                        this.exit();
                    } else if (result.createdIds && result.createdIds[0]) {
                        this.analyticsSvc.navigateToCarveOutEditPage({...this.carveOut, id: result.createdIds[0]});
                    }
                })
                .catch(response => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(response);
                }).finally(() => {
                    this.analyticsSvc.isInitialized.initialized = true;
                });
        }

        private updateCarveOut(shouldExit: boolean) {
            if (this.isVariable) {
                this.carveOut.rateOrAmount = null;
            }
            return this.analyticsSvc.updateCarveOut(this.carveOutId, this.carveOut)
                .then(result => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createSavedAlert();
                    this.saveState();
                    if (shouldExit) {
                        this.exit();
                    } else {
                        this.loadData();
                    }
                })
                .catch(response => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(response);
                }).finally(() => {
                    this.analyticsSvc.isInitialized.initialized = true;
                });
        }

        private loadData() {
            this.analyticsSvc.isInitialized.initialized = false;
            const dataPromise = this.analyticsSvc.getCarveOut(this.carveOutId);
            dataPromise.then(result => {
                if (this.carveOut && this.dataSourcePromise) {
                    this.carveOut.details.splice(0, this.carveOut.details.length);
                    this.carveOut.details.push(...result.data.details);
                    result.data.details = this.carveOut.details; 
                }
                this.carveOut = result.data;
            });
            dataPromise.catch(response => {
                console.error(response);
                this.uiAlertsService.createErrorAlert('Error while retrieving Carve-Out');
            });
            dataPromise.finally(() => {
                this.analyticsSvc.isInitialized.initialized = true;
            });
            return dataPromise;
        }

        private isInvalidDetail(): boolean {
            let startValue = this.detail.startValue;
            let endValue = this.detail.endValue == null ? Infinity : this.detail.endValue;
            let range = this.detail.range;

            if (this.isRate && (range < 0 || range > 100)) {
                return true;
            }

            return range == null ||
                startValue == null ||
                startValue >= endValue ||
                this.carveOut.details.some(x => {
                    let xEndValue = x.endValue == null ? Infinity : x.endValue;
                    return (startValue >= x.startValue && startValue <= xEndValue) ||
                        (endValue >= x.startValue && endValue <= xEndValue) ||
                        (startValue <= x.startValue && endValue >= xEndValue);
                });
        }

        private isValidDetails(details: ICarveOutValueDetail[]): boolean {
            for (let i = 0, len = details.length - 1; i < len; i++) {
                if (details[i].endValue >= details[i + 1].startValue) {
                    return false;
                }
            }

            return details.every(x => x.startValue < x.endValue);
        }

        private updateLabelsBasedOnSelection(): void {
            this.$scope.$watchGroup([
                () => this.carveOut.payoutBasis,
                () => this.carveOut.carveOutBasis
            ],
                (newValues, oldValues, scope) => {
                    let payoutBasis: PayoutBasis = newValues[0];
                    let carveOutBasis: CarveOutBasis = newValues[1];

                    this.rateOrAmountLabel = this.isRate ? 'FIXED RATE (%)' : 'FIXED AMOUNT ($)';

                    switch (payoutBasis) {
                        case PayoutBasis.EnterpriseValue:
                            this.detailsTitle = 'Variable Enterprise Value Details';
                            this.detailsStartValueLabel = 'START ENTERPRISE VALUE';
                            this.detailsEndValueLabel = 'END ENTERPRISE VALUE';
                            this.detailsRangeLabel = carveOutBasis == CarveOutBasis.VariableAmount ?
                                '($) WITHIN ENTERPRISE VALUE RANGE' :
                                '(%) WITHIN ENTERPRISE VALUE RANGE';
                            break;
                        case PayoutBasis.DistributableEquity:
                            this.detailsTitle = 'Variable Distributable Equity Details';
                            this.detailsStartValueLabel = 'START DISTRIBUTABLE EQUITY';
                            this.detailsEndValueLabel = 'END DISTRIBUTABLE EQUITY';
                            this.detailsRangeLabel = carveOutBasis == CarveOutBasis.VariableAmount ?
                                '($) WITHIN DISTRIBUTABLE VALUE RANGE' :
                                '(%) WITHIN DISTRIBUTABLE VALUE RANGE';
                            break;
                    }

                    this.getColumns().forEach(x => {
                        let index = this.columnDefs.findIndex(c => c.field === x.field);
                        if (index > -1) {
                            let column = this.columnDefs[index];
                            column.displayName = x.displayName;
                            column.type = x.type;
                            column.cellFilter = x.cellFilter;
                            column.enableCellEdit = x.enableCellEdit;
                            this.columnDefs[index] = { ...column };
                        } else {
                            this.columnDefs.push(x);
                        }
                    });

                    this.clearDetail();
                });
        }

        private getColumns(): uiGrid.IColumnDef[] {
            return [
                {
                    cellFilter: 'customCurrency',
                    displayName: this.detailsStartValueLabel,
                    enableCellEdit: this.safeForReadOnly,
                    field: nameof<ICarveOutValueDetail>('startValue'),
                    type: 'number',
                },
                {
                    cellFilter: 'customCurrency',
                    displayName: this.detailsEndValueLabel,
                    enableCellEdit: this.safeForReadOnly,
                    field: nameof<ICarveOutValueDetail>('endValue'),
                    type: 'number',
                },
                {
                    cellFilter: this.isRate ? 'percentage' : null,
                    displayName: this.detailsRangeLabel,
                    enableCellEdit: this.safeForReadOnly,
                    field: nameof<ICarveOutValueDetail>('range'),
                    type: 'number',
                },
            ];
        }
        //#endregion
    }

    (function () {
        angular.module('admin.analytics')
            .controller('AdminAnalyticsCarveOutDetailController', AdminAnalyticsCarveOutDetailController);
    })();
}
