namespace admin.analytics {

    class AdminAnalyticsCarveOutDetailController implements ng.IController {

        private static readonly errorMissingOrInvalidFields = 'There are invalid values or missing fields required for save. See the fields indicated below.';
        private static readonly errorCarveOutSegmentsMustNotOverlap = 'Start/End values must be arranged from lower to higher without gaps or overlaps.';
        private static readonly errorCarveOutSegmentsMustNotBeEmpty = 'Add at least one Variable Detail record.';
        private static readonly errorCreatingCarveOut = 'Error creating Carve-Out';

        public readonly maxDetailValue = 999999999;
        public readonly carveOutForm: IFormController;
        public readonly detailsForm: IFormController;

        public detailsTitle: string;
        public detailsStartValueLabel: string;
        public detailsEndValueLabel: string;
        public detailsRangeLabel: string;
        public rateOrAmountLabel: string;

        public carveOut = {
            details: [] as ICarveOutValueDetail[],
        } as IManagementCarveOut;
        public detail: ICarveOutValueDetail;
        public selectedItems: ICarveOutValueDetail[] = [];
        public columnDefs: uiGrid.IColumnDef[] = [];
        public dataSourcePromise: Promise<ICarveOutValueDetail[]>;

        public readonly actions: uic.types.ICallbackAction[] = [
            {
                displayName: 'Save',
                action: () => this.save(),
                safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin,
            },
            {
                displayName: 'Save and Exit',
                action: () => this.saveAndExit(),
                safeForReadOnly: this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin,
            },
            {
                displayName: 'Exit without Saving',
                action: () => this.exit(),
                safeForReadOnly: true,
            },
        ];

        public YNValues = [
            { value: false, label: 'No' },
            { value: true, label: 'Yes' },
        ];

        private carveOutId: number;

        /** Injection notation needed for proper minification */
        public static $inject: string[] = [
            '$localStorage',
            '$scope',
            '$state',
            'analyticsSvc',
            'uiAlertsService',
            'validationService',
            'roleEnum'
        ];

        constructor(
            private $localStorage: LocalStorageService,
            private $scope: ng.IScope,
            private $state: ng.ui.IState,
            private analyticsSvc: AdminAnalyticsService,
            private uiAlertsService: uic.UiAlertsService,
            private validationService: ValidationService,
            private roleEnum: RoleEnum
        ) {
            this.carveOutId = Number(this.$state.params.id);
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
            this.updateDetailForm();
        }

        public get userProfileLocal() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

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
            return this.userProfileLocal.securityLevel >= 2 || this.userProfileLocal.roleId == this.roleEnum.Stock_Option_Admin;
        }

        public get minRateOrAmount(): number {
            return this.isRate ? 0 : 0.01;
        }

        public get maxRateOrAmount(): number {
            return this.isRate ? 100 : Number.MAX_SAFE_INTEGER;
        }

        public get minDetailEndValue(): number {
            return this.detail.startValue + 1;
        }

        public get maxDetailRange(): number {
            return this.isRate ? 100 : this.maxDetailValue;
        }

        public get isDetailsFormDisabled(): boolean {
            if (!this.carveOut.details.length || !this.isValidDetails()) {
                return false;
            }

            let lastEndValue = this.carveOut.details[this.carveOut.details.length - 1].endValue;
            return lastEndValue == null || lastEndValue === this.maxDetailValue;
        }

        public get isStartValueDisabled(): boolean {
            return !this.carveOut.details.length || this.isValidDetails();
        }

        public onCarveOutBasisChange() {
            this.uiAlertsService.clearAlerts();
            this.carveOut.rateOrAmount = undefined;
        }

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
            else if (this.isOverlapping(this.detail)) {
                this.uiAlertsService.clearAndError(null, AdminAnalyticsCarveOutDetailController.errorCarveOutSegmentsMustNotOverlap);
            }
            else {
                this.uiAlertsService.clearAlerts();
                this.carveOut.details.push({ ...this.detail });
                this.sortDetails();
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

        private initNewCarveOut(): void {
            this.carveOut = <IManagementCarveOut>{
                carveOutBasis: CarveOutBasis.FixedAmount,
                details: [],
                issueDate: new Date(),
                payoutBasis: PayoutBasis.EnterpriseValue,
            };
        }

        private clearDetail(): void {
            this.detail = {
                endValue: null,
                startValue: null,
                range: null,
            };
        }

        private initNextDetail(): number {
            if (!this.isVariable) return;

            let details = this.getSortedDetails();

            // start value is not zero
            if (details.every(x => x.startValue !== 0)) {
                this.detail.startValue = 0;
                if (details.length) {
                    let minStartValue = Math.min(...details.map(x => x.startValue));
                    if (minStartValue > 0) {
                        this.detail.endValue = minStartValue - 1;
                    }
                }
                return;
            }

            // gap
            for (let i = 0, len = details.length; i < len - 1; i++) {
                if (details[i + 1].startValue - details[i].endValue > 1) {
                    this.detail.startValue = details[i].endValue + 1;
                    this.detail.endValue = details[i + 1].startValue - 1;
                    return;
                }
            }

            var endValues = details.map(x => x.endValue);
            if (endValues.every(x => x !== null)) {
                var nextStartValue = Math.max(...endValues) + 1;
                if (nextStartValue < this.maxDetailValue) {
                    this.detail.startValue = nextStartValue;
                }
            } else {
                this.clearDetail();
            }
        }

        private sortDetails(): void {
            this.sort(this.carveOut.details);
        }

        private getSortedDetails(): ICarveOutValueDetail[] {
            return this.sort([...this.carveOut.details]);
        }

        private sort(details: ICarveOutValueDetail[]): ICarveOutValueDetail[] {
            return details.sort((a, b) => a.startValue - b.startValue);
        }

        private persistCarveOut(shouldExit: boolean) {
            this.uiAlertsService.clearAlerts();
            this.validationService.setFormDirty(this.carveOutForm);
            this.sortDetails();

            if (this.carveOutForm.$invalid) {
                this.uiAlertsService.createErrorAlert(AdminAnalyticsCarveOutDetailController.errorMissingOrInvalidFields);
                return;
            }

            if (this.isVariable && !this.carveOut.details.length) {
                this.uiAlertsService.createErrorAlert(AdminAnalyticsCarveOutDetailController.errorCarveOutSegmentsMustNotBeEmpty);
                return;
            }

            if (!this.isValidDetails()) {
                this.uiAlertsService.createErrorAlert(AdminAnalyticsCarveOutDetailController.errorCarveOutSegmentsMustNotOverlap);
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
                    if (shouldExit) {
                        this.exit();
                    } else if (result.createdIds && result.createdIds[0]) {
                        this.analyticsSvc.navigateToCarveOutEditPage(result.createdIds[0]);
                    } else {
                        this.uiAlertsService.clearAndError(null, AdminAnalyticsCarveOutDetailController.errorCreatingCarveOut);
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
            return this.analyticsSvc.updateCarveOut(this.carveOutId, this.carveOut)
                .then(result => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createSavedAlert();
                    if (shouldExit) {
                        this.exit();
                    } else {
                        this.loadData();
                    }
                })
                .catch(response => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(response);
                    this.analyticsSvc.isInitialized.initialized = true;
                });
        }

        private loadData() {
            this.analyticsSvc.isInitialized.initialized = false;
            const dataPromise = this.analyticsSvc.getCarveOut(this.carveOutId).then(result => {
                if (this.carveOut && this.dataSourcePromise) {
                    this.carveOut.details.splice(0, this.carveOut.details.length);
                    this.carveOut.details.push(...result.data.details);
                    result.data.details = this.carveOut.details;
                }
                this.carveOut = result.data;
            }).catch(response => {
                console.error(response);
                this.uiAlertsService.createErrorAlert('Error loading Carve-Out');
            }).finally(() => {
                this.analyticsSvc.isInitialized.initialized = true;
            });
            return dataPromise;
        }

        private isOverlapping(detail: ICarveOutValueDetail): boolean {
            let startValue = detail.startValue;
            let endValue = detail.endValue == null ? Infinity : this.detail.endValue;
            return this.carveOut.details.some(x => !(x.endValue < startValue || endValue < x.startValue));
        }

        public isValidDetails(): boolean {
            let details = this.getSortedDetails().map(x => {
                let d = { ...x };
                if (d.endValue == null) d.endValue = Number.POSITIVE_INFINITY;
                return d;
            });

            for (let i = 0, len = details.length; i < len; i++) {

                // startValue of the first segment is not zero
                if (i === 0 && details[i].startValue !== 0) {
                    return false;
                }

                // last entry reached
                if (i === len - 1) {
                    break;
                }

                // gap
                let difference = details[i + 1].startValue - details[i].endValue;
                if (difference <= 0 || difference > 1) {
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
                    this.initNextDetail();
                });
        }

        private updateDetailForm(): void {
            this.$scope.$watchCollection(
                () => this.getDetailsAsFlattenArray(),
                () => this.initNextDetail()
            );
        }

        private getDetailsAsFlattenArray(): number[] {
            return this.carveOut.details
                .map(x => [x.startValue, x.endValue])
                .reduce((a, x) => a.concat(x), []);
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
                    cellFilter: this.isRate ? 'percentage' : 'customCurrency',
                    displayName: this.detailsRangeLabel,
                    enableCellEdit: this.safeForReadOnly,
                    field: nameof<ICarveOutValueDetail>('range'),
                    type: 'number',
                },
            ];
        }
    }

    (function () {
        angular.module('admin.analytics')
            .controller('AdminAnalyticsCarveOutDetailController', AdminAnalyticsCarveOutDetailController);
    })();
}
