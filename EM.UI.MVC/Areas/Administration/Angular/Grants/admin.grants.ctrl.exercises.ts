(() => {
    class AdminGrantsExercisesController {
        public readonly safeForReadOnly = this.$localStorage.userProfileLocal.securityLevel >= 2;
        public readonly gridOptions = {} as uiGrid.IGridOptions;

        public isInitialized = false;
        public selectedExercises = [];

        static readonly $inject = [
            "grantService",
            "$scope",
            "$window",
            "$q",
            "uiAlertsService",
            "$confirm",
            "$localStorage",
            "uiMessageProvider"
        ];

        constructor(
            private readonly grantService: GrantService,
            private readonly $scope,
            private readonly $window,
            private readonly $q,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $confirm,
            private readonly $localStorage,
            private readonly uiMessageProvider,
        ) {
            this.setupDateForExercises();

            $scope.$on("grantDataReady", () => {
                this.setupDateForExercises();
            });
            this.isInitialized = true;
        }

        private getColumnDefs = () => [
            {
                field: "sequenceNumber",
                displayName: "Sequence Number",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 150,
            },
            {
                field: "exerciseDate",
                displayName: "Exercise Date",
                enableColumnMenu: false,
                cellFilter: "companyDate",
                filterCellFiltered: true,
                enableCellEdit: false,
                cellClass: 'grid-align-center',
                type: "date",
                width: 150,
            },
            {
                field: "sharesExercised",
                displayName: "Shares Exercised",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "number",
                cellClass: 'grid-align-number-right',
                width: 150,
                cellFilter: 'companyShare',
            },
            {
                field: "grantPrice",
                displayName: "Grant Price",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "number",
                cellClass: 'grid-align-number-right',
                cellFilter: this.grantService.priceCellFilter,
                width: 150,
            },
            {
                field: "taxableGain",
                displayName: "Taxable Gain",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "number",
                cellClass: 'grid-align-number-right',
                cellFilter: this.grantService.priceCellFilter,
                width: 150,
            },
            {
                field: "paymentMethod",
                displayName: "Grant Price Payment Method",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "text",
                width: 220,
            },
            {
                field: "taxPayment",
                displayName: "Tax Payment Method",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "text",
                width: 200,
            },
            {
                field: "shareElection",
                displayName: "Share Election",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "text",
                width: 150,
            },
            {
                field: "exerciseStatus",
                displayName: "Status",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "text",
                width: 150,
            },
            {
                field: "dateTraded",
                displayName: "Date Traded",
                enableColumnMenu: false,
                cellFilter: "companyDate",
                filterCellFiltered: true,
                enableCellEdit: false,
                cellClass: 'grid-align-center',
                type: "date",
                width: 150,
            }
        ];

        onClickToDetail = (rowEntity) => {
            var url = "/em/Administration/Transactions/Index#/Transactions/EquityTransactions/TransactionDetails/" +
                rowEntity.id +
                "/Detail";
            this.$window.open(url, '_self');
        };

        isLongSharesEnabled = () => {
            return typeof this.$localStorage.userProfileLocal.enableLongShares === "boolean" &&
                this.$localStorage.userProfileLocal.enableLongShares;
        };

        deleteExercise = () => {
            this.uiAlertsService.clearAlerts();
            const hasActiveLots = this.selectedExercises.filter((t) => t.hasLongSharesLots === true).length > 0;
            if (hasActiveLots) {
                this.uiAlertsService.addWarning(this.uiMessageProvider.ActiveLotsWarning);
                return;
            }

            var confirmMessage = 'Deleting exercise(s). Continue?';
            if (this.isLongSharesEnabled()) {
                confirmMessage = 'Deleting exercise(s). Long Share lots associated with this transaction will also be deleted. Continue?';
            }

            this.$confirm({ text: confirmMessage }, { size: 'sm' }).then(() => {
                this.isInitialized = false;
                this.uiAlertsService.addInfo("Deleting...");

                var deletePromises = [];
                this.selectedExercises.forEach((exercise) => {
                    deletePromises.push(this.grantService.deleteExercise(exercise.id));
                });

                this.$q.all(deletePromises).then((results) => {
                    var deleteNum = 0;
                    results.forEach((result) => {
                        if (result.successful) deleteNum++;
                    });
                    if (deleteNum === this.selectedExercises.length) {
                        this.uiAlertsService.success('Deleted all selected exercise(s).');
                    } else {
                        this.uiAlertsService.warning('Unable to delete all selected exercise(s).');
                    }
                    this.selectedExercises = [];
                    this.isInitialized = true;
                    this.grantService.isInitialized.initialized = false;
                    this.$scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                }, (err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                }).finally(() => {
                    this.isInitialized = true;
                });
            });
        };

        setupDateForExercises = () => {
            this.gridOptions.columnDefs = this.getColumnDefs();
            this.gridOptions.data = this.grantService.grant.exercises;
        };
    }

    angular.module('admin.grants').controller('adminGrantsExercisesController', AdminGrantsExercisesController);

})();