namespace admin.analytics {

    class AdminAnalyticsCarveOutDetailController {

        public detailsTitle: string;
        public detailsStartValueLabel: string;
        public detailsEndValueLabel: string;
        public detailsRangeLabel: string;

        public carveOut: IManagementCarveOutSecurity;
        public detail: IEquityDetail;
        public selectedItems: IEquityDetail[] = [];
        public columnDefs: uiGrid.IColumnDef[] = [];
        public datasourcepromise: Promise<IEquityDetail[]>;

        public actions = [
            { displayName: "Save", action: () => this.save(), safeForReadOnly: false },
            { displayName: "Save and Exit", action: () => this.saveAndExit(), safeForReadOnly: false },
            { displayName: "Exit without Saving", action: () => this.exit(), safeForReadOnly: true },
        ];

        public YNValues = [
            { value: false, label: 'No' },
            { value: true, label: 'Yes' },
        ];

        public get isNew() {
            return !this.carveOutId;
        }

        public get safeForReadOnly() {
            return this.$localStorage.userProfileLocal.securityLevel >= 2;
        }

        private carveOutId: number;

        // Injection notation needed for proper minification
        public static $inject: string[] = [
            "$localStorage",
            "$scope",
            "$state",
            "$stateParams",
            "$uibModal",
            "analyticsSvc",
            "uiAlertsService",
            "validationService",
            "$timeout",
        ];

        constructor(
            private $localStorage,
            private $scope: ng.IScope,
            private $state: ng.ui.IState,
            private $stateParams: ng.ui.IStateService,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private analyticsSvc,
            private uiAlertsService,
            private validationService,
            private $timeout: ng.ITimeoutService,
        ) {
            this.carveOutId = Number($state.params.id);
            analyticsSvc.isInitialized.initialized = true;
            uiAlertsService.clearAlerts();

            if (this.isNew) {
                this.initNewCarveOut();
                this.initNewDetail();
            } else {
                this.loadData();
            }

            this.updateLabelsBasedOnSelection();
            this.datasourcepromise = Promise.resolve(this.carveOut.details);
        }

        get showDetails(): boolean {
            return this.carveOut.carveOutBasis == CarveOutBasis.VariableAmount ||
                this.carveOut.carveOutBasis == CarveOutBasis.VariableRates;
        }

        public save() {
            this.persistCarveOut(false);
        }

        public saveAndExit() {
            this.persistCarveOut(true);
        }

        public exit() {
            window.location.href = "/em/Administration/Analytics/Index#/ManagementCarveOut";
        }

        public addNew() {
            this.carveOut.details.push(Object.assign({}, this.detail));
            this.initNewDetail();
        }

        public deleteSelected() {
            this.selectedItems.forEach(x => {
                var index = this.carveOut.details.findIndex(y =>
                    y.startValue === x.startValue &&
                    y.endValue === x.endValue &&
                    y.range === x.range
                );
                if (index > -1) {
                    this.carveOut.details.splice(index, 1);
                }
            });
        }

        private initNewCarveOut() {
            this.carveOut = {
                amount: null,
                carveOutBasis: CarveOutBasis.FixedAmount,
                carveOutName: "",
                details: [],
                issueDate: new Date(),
                payoutBasis: PayoutBasis.DistributableEquity,
            };
        }

        private initNewDetail() {
            this.detail = {
                startValue: null,
                endValue: null,
                range: null,
                endLimitRequired: false
            };
        }

        private persistCarveOut(shouldExit) {
            this.analyticsSvc.isInitialized.initialized = false;

            this.analyticsSvc.createCarveOut(this.carveOut)
                .then(result => {
                    alert(result);
                    if (shouldExit) this.exit();
                })
                .catch(response => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(response);
                }).finally(x => {
                    this.analyticsSvc.isInitialized.initialized = true;
                });
        }

        private loadData() {
            this.analyticsSvc.isInitialized.initialized = false;
            var dataPromise = this.analyticsSvc.getCarveOut(this.carveOutId);
            dataPromise.then(result => {
                this.carveOut = result;
            });
            dataPromise.catch(response => {
                this.uiAlertsService.createErrorAlert(response);
            });
            dataPromise.finally(x => {
                this.analyticsSvc.isInitialized.initialized = true;
            });
        }

        private updateLabelsBasedOnSelection() {
            this.$scope.$watchGroup([() => this.carveOut.payoutBasis, () => this.carveOut.carveOutBasis],
                (newValues, oldValues, scope) => {
                    let payoutBasis: PayoutBasis = newValues[0];
                    let carveOutBasis: CarveOutBasis = newValues[1];
                    switch (payoutBasis) {
                        case PayoutBasis.EnterpriseValue:
                            this.detailsTitle = "Variable Enterprise Value Details";
                            this.detailsStartValueLabel = "START ENTERPRISE VALUE";
                            this.detailsEndValueLabel = "END ENTERPRISE VALUE";
                            this.detailsRangeLabel = carveOutBasis == CarveOutBasis.VariableAmount ?
                                "($) WITHIN ENTERPRISE VALUE RANGE" :
                                "(%) WITHIN ENTERPRISE VALUE RANGE";
                            break;
                        case PayoutBasis.DistributableEquity:
                            this.detailsTitle = "Variable Distributable Equity Details";
                            this.detailsStartValueLabel = "START DISTRIBUTABLE EQUITY";
                            this.detailsEndValueLabel = "END DISTRIBUTABLE EQUITY";
                            this.detailsRangeLabel = carveOutBasis == CarveOutBasis.VariableAmount ?
                                "($) WITHIN DISTRIBUTABLE VALUE RANGE" :
                                "(%) WITHIN DISTRIBUTABLE VALUE RANGE";
                            break;
                    }

                    this.getColumns().forEach(x => {
                        let index = this.columnDefs.findIndex(c => c.field === x.field);
                        if (index > -1) {
                            let column = this.columnDefs[index];
                            column.displayName = x.displayName;
                            column.type = x.type;
                            this.columnDefs[index] = Object.assign({}, column);
                        } else {
                            this.columnDefs.push(x);
                        }
                    });

                    //this.carveOut.equityDetails = [];
                    this.initNewDetail();
                });
        }

        private getColumns() {
            return [
                { field: 'startValue', displayName: this.detailsStartValueLabel, type: 'number', enableCellEdit: this.safeForReadOnly },
                { field: 'endValue', displayName: this.detailsEndValueLabel, type: 'number', enableCellEdit: this.safeForReadOnly },
                { field: 'range', displayName: this.detailsRangeLabel, type: 'number', enableCellEdit: this.safeForReadOnly },
            ];
        }
    }

    (function () {
        angular.module("admin.analytics")
            .controller("AdminAnalyticsCarveOutDetailController", AdminAnalyticsCarveOutDetailController);
    })();
}
