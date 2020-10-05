namespace admin.analytics {

    class AdminAnalyticsCarveOutDetailController {

        public carveOut: IManagementCarveOutSecurity;
        public equityDetail: IEquityDetail;
        public selectedItems = [];

        public detailsTitle: string;
        public detailsStartEquityLabel: string;
        public detailsEndEquityLabel: string;
        public detailsRangeLabel: string;

        public gridOptions = {
            columnDefs: [
                { field: 'startEquity', displayName: 'START EQUITY', type: 'number', enableCellEdit: this.safeForReadOnly },
                { field: 'endEquity', displayName: 'END EQUITY', type: 'number', enableCellEdit: this.safeForReadOnly },
                { field: 'range', displayName: 'RANGE', type: 'number', enableCellEdit: this.safeForReadOnly },
            ],
            data: {}
        }

        public columnDefs: uiGrid.IColumnDef[] = [
            { field: 'startEquity', displayName: 'START EQUITY', type: 'number', enableCellEdit: this.safeForReadOnly },
            { field: 'endEquity', displayName: 'END EQUITY', type: 'number', enableCellEdit: this.safeForReadOnly },
            { field: 'range', displayName: 'RANGE', type: 'number', enableCellEdit: this.safeForReadOnly },
        ];

        public actions = [
            { displayName: "Save", action: () => this.save(), safeForReadOnly: false },
            { displayName: "Save and Exit", action: () => this.saveAndExit(), safeForReadOnly: false },
            { displayName: "Exit without Saving", action: () => this.exit() },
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
            "analyticsSvc",
            "$stateParams",
            "uiAlertsService",
            "$scope",
            "validationService",
            "$state",
            "$uibModal",
            "$localStorage"
        ];

        constructor(
            private analyticsSvc,
            private $stateParams: ng.ui.IStateService,
            private uiAlertsService,
            private $scope: ng.IScope,
            private validationService,
            private $state,
            private $uibModal,
            private $localStorage
        ) {
            this.carveOutId = Number($state.params.id);
            analyticsSvc.isInitialized.initialized = true;
            uiAlertsService.clearAlerts();

            if (this.isNew) {
                this.initNewCarveOut();
            } else {
                this.loadData();
            }

            this.updateLabelsBasedOnSelection();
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

        public createEquity() {
            let equityDetails = this.carveOut.equityDetails || [];
            equityDetails.push(Object.assign({}, this.equityDetail));
            this.carveOut.equityDetails = equityDetails;
            this.gridOptions.data = equityDetails;
        }

        public deleteSelectedEquities() {
            console.log('deleteEquity');
        }

        private initNewCarveOut() {
            this.carveOut = {
                amount: null,
                carveOutBasis: CarveOutBasis.FixedAmount,
                carveOutName: "",
                createDate: new Date(),
                createdBy: "",
                equityDetails: [],
                id: 0,
                issueDate: new Date(),
                payoutBasis: PayoutBasis.DistributableEquity,
                totalAllocated: 0,
            };
            this.equityDetail = {
                startEquity: null,
                endEquity: null,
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
                            this.detailsStartEquityLabel = "START ENTERPRISE VALUE";
                            this.detailsEndEquityLabel = "END ENTERPRISE VALUE";
                            this.detailsRangeLabel = carveOutBasis == CarveOutBasis.VariableAmount ?
                                "($) WITHIN ENTERPRISE VALUE RANGE" :
                                "(%) WITHIN ENTERPRISE VALUE RANGE";
                            break;
                        case PayoutBasis.DistributableEquity:
                            this.detailsTitle = "Variable Distributable Equity Details";
                            this.detailsStartEquityLabel = "START DISTRIBUTABLE EQUITY";
                            this.detailsEndEquityLabel = "END DISTRIBUTABLE EQUITY";
                            this.detailsRangeLabel = carveOutBasis == CarveOutBasis.VariableAmount ?
                                "($) WITHIN DISTRIBUTABLE VALUE RANGE" :
                                "(%) WITHIN DISTRIBUTABLE VALUE RANGE";
                            break;
                    }
                });
        }
    }

    (function () {
        angular.module("admin.analytics")
            .controller("AdminAnalyticsCarveOutDetailController", AdminAnalyticsCarveOutDetailController);
    })();
}
