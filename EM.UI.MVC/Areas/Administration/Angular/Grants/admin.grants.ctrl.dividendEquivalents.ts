(() => {
    class AdminGrantsDividendEquivalentsController {

        public isInitialized = false;

        public readonly gridOptions = { columnDefs: [], data: [] };

        static readonly $inject = [
            "grantService",
            "$scope",
            "$uibModal",
            "uiAlertsService"
        ];

        constructor(
            private readonly grantService: GrantService,
            private readonly $scope,
            private readonly $uibModal: ng.ui.bootstrap.IModalService,
            private readonly uiAlertsService: uic.UiAlertsService,
        ) {
            this.setupDataForDividend();
            this.$scope.$on("grantDataReady", () => {
                this.setupDataForDividend();
            });
            this.isInitialized = true;
        }

        private getColumnDefs() {
            return [
                {
                    field: "id",
                    displayName: "Dividend Equivalent ID",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    minWidth: 200,
                },
                {
                    field: "recordDate",
                    displayName: "Record Date",
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    filterCellFiltered: true,
                    enableCellEdit: false,
                    type: "date",
                    cellClass: 'grid-align-center',
                    minWidth: 150,
                },
                {
                    field: "paymentDate",
                    displayName: "Payment Date",
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    filterCellFiltered: true,
                    enableCellEdit: false,
                    type: "date",
                    cellClass: 'grid-align-center',
                    minWidth: 150,
                },
                {
                    field: "payoutType",
                    displayName: "Payout Type",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "text",
                    minWidth: 150,
                },
                {
                    field: "paymentRate",
                    displayName: "Payment Rate",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 150,
                },
                {
                    field: "unvestedAwardSharesOnRecordDate",
                    displayName: "Unvested Award Shares on Record Date",
                    enableColumnMenu: false,
                    filterCellFiltered: true,
                    enableCellEdit: false,
                    type: "number",
                    cellFilter: 'companyDeu',
                    cellClass: 'grid-align-number-right',
                    minWidth: 280,
                },
                {
                    field: "cashValue",
                    displayName: "Div/DE Cash",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 150,
                },
                {
                    field: "fairMarketValue",
                    displayName: "FMV",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 150,
                },
                {
                    field: "sharesAwarded",
                    displayName: "Shares Awarded",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    cellClass: "grid-align-number-right",
                    minWidth: 150,
                },
                {
                    field: "sharesCancelled",
                    displayName: "DE Shares Cancelled",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    cellClass: "grid-align-number-right",
                    minWidth: 150,
                    cellFilter: 'companyDeu'
                },
                {
                    field: "residualAmount",
                    displayName: "Current Residual Amount",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    cellClass: "grid-align-number-right",
                    cellFilter: this.grantService.priceCellFilterwithdecimalPrecision,
                    minWidth: 150,
                    visible: this.grantService.enableDividendProcessingNextgen && this.grantService.enableResidualCarryForward
                        && this.grantService.showResidualsForDEU(),
                },
                {
                    field: "accumulatedResidualAmount",
                    displayName: "Accumulated Residual Amount",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    cellClass: "grid-align-number-right",
                    cellFilter: this.grantService.priceCellFilterwithdecimalPrecision,
                    minWidth: 150,
                    visible: this.grantService.enableDividendProcessingNextgen && this.grantService.enableResidualCarryForward
                        && this.grantService.showResidualsForDEU(),
                }
            ];
        }

        public showDEUScheduleModal = (rowEntity) => {
            this.uiAlertsService.clearAlerts();
            const uibModalInsance = this.$uibModal.open({
                templateUrl: "/em/Areas/Administration/Angular/Grants/admin.grants.modal.deuVestingSchedule.html",
                controller: "adminGrantsDeuVestingScheduleController",
                controllerAs: "ctrl",
                size: "lg",
                resolve: {
                    divEquivId: () => {
                        return rowEntity.id;
                    }
                }
                //backdrop: 'static',
                //keyboard: false
            });

            uibModalInsance.result.then(() => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavedAlert();
            });
        }

        private setupDataForDividend() {
            this.gridOptions.columnDefs = this.getColumnDefs();
            if (this.grantService.grant.dividendEquivalents) {
                this.grantService.grant.dividendEquivalents.forEach((dividendEquivalent) => {
                    if (angular.isDefined(dividendEquivalent.cashValue)) {
                        dividendEquivalent.cashValue = parseFloat(dividendEquivalent.cashValue.toString().match(/^-?\d+(?:\.\d{0,2})?/)[0]);
                    }
                });

                this.gridOptions.data = this.grantService.grant.dividendEquivalents;
            }
        }
    }

    angular.module('admin.grants').controller('adminGrantsDividendEquivalentsController', AdminGrantsDividendEquivalentsController);

})();