(() => {

    class AdminGrantsCustomExpensingDateController {

        // accordion controls
        public toggleAllText = "Collapse All";
        public grantDetailSection = { open: true };

        static readonly $inject = [
            "grantService",
            "$scope",
            "uiAlertsService",
            "validationService",
            "uiGridConstants",
            "$localStorage",
        ];

        constructor(
            private readonly grantService: GrantService,
            private readonly $scope,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly validationService: ValidationService,
            private readonly uiGridConstants: uiGrid.IUiGridConstants,
            private readonly $localStorage: LocalStorageService,
        ) {            
            this.grantService.grant.customExpensingDates = this.grantService.grant.customExpensingDates || [];
            this.setupCustomExpensingDate();

            // Observar mudanças em grantService.grant
            this.$scope.$watch(() => this.grantService.grant, (newGrant) => {
                if (newGrant) {
                    this.grantService.grant.customExpensingDates = newGrant.customExpensingDates || [];
                    this.setupCustomExpensingDate();
                }
            }, true);
        }

        public selectedCustomExpensingDateValues = [];
        public customExpensingDateGrid = { columnDefs: [], data: [] };
        public newCustomExpensingDate = this.getnewCustomExpensingDate();

        private getnewCustomExpensingDate() {
            return {
                amortizationStartDate: null as Date,
                amortizationEndDate: null as Date,
                sharesToExpense: null,
                fairValuePerShare: null,
                evf: null,
                estForfeitureRate: null
            };
        }

        // custom expensing date add functions
        public addCustomExpensingDate() {
            const activeForm = this.$scope.detailForm.customExpensingDateForm.addCustomExpensingDateForm as IFormController;
            if (activeForm.$invalid) {
                this.setInactive(activeForm);
                return;
            }
            const newOverrideKey = this.getComparableKey(this.newCustomExpensingDate);
            for (let i = 0, j = this.customExpensingDateGrid.data.length; i < j; i++) {
                const existingOverrideKey = this.getComparableKey(this.customExpensingDateGrid.data[i]);

                if (
                    newOverrideKey.amortizationStartDate === existingOverrideKey.amortizationStartDate &&
                    newOverrideKey.amortizationEndDate === existingOverrideKey.amortizationEndDate &&
                    newOverrideKey.sharesToExpense === existingOverrideKey.sharesToExpense &&
                    newOverrideKey.fairValuePerShare === existingOverrideKey.fairValuePerShare &&
                    newOverrideKey.evf === existingOverrideKey.evf && 
                    newOverrideKey.estForfeitureRate === existingOverrideKey.estForfeitureRate
                ) {
                    this.uiAlertsService.warning("An override already exists for that date. The existing record must be deleted to add a new record for that date.");
                    return;
                }                
            }

            if (newOverrideKey.amortizationStartDate > newOverrideKey.amortizationEndDate) {
                this.uiAlertsService.warning("Amortization End Date cannot be before the Amortization Start Date.");
                return;
            }

            if (newOverrideKey.amortizationEndDate > this.grantService.grantLastVestDate) {
                this.uiAlertsService.warning("Amortization End Date cannot be past the original last vesting date.");
                return;
            }

            this.customExpensingDateGrid.data.push(angular.copy(this.newCustomExpensingDate));
            this.grantService.grant.customExpensingDates = this.customExpensingDateGrid.data;

            // reset fields and form
            this.newCustomExpensingDate = this.getnewCustomExpensingDate();
            activeForm.$setPristine();
        }

        // custom expensing date delete functions
        public deleteCustomExpensingDate() {
            this.selectedCustomExpensingDateValues.forEach((forfeitureRate) => {
                this.customExpensingDateGrid.data.splice(this.customExpensingDateGrid.data.indexOf(forfeitureRate), 1);
            });
            this.grantService.grant.customExpensingDates = this.customExpensingDateGrid.data;
            this.selectedCustomExpensingDateValues = [];
        }

        public getComparableKey(overrideData) {
            return {
                amortizationStartDate: new Date(overrideData.amortizationStartDate).getTime(),
                amortizationEndDate: overrideData.amortizationEndDate ? new Date(overrideData.amortizationEndDate).getTime() : null,
                sharesToExpense: overrideData.sharesToExpense ?? null,
                fairValuePerShare: overrideData.fairValuePerShare ?? null,
                evf: overrideData.evf ?? null,
                estForfeitureRate: overrideData.estForfeitureRate ?? null,
            }
        }

        private setInactive(activeForm: IFormController) {
            const message = activeForm.$name === "addExpenseForm"
                ? "There are missing fields required for save. AsOfdate and at least one of the expense field is required."
                : "There are missing fields required for save. See the tabs and fields indicated below."
            this.uiAlertsService.danger(message);
            this.validationService.setFormDirty(activeForm);
        }

        private setupCustomExpensingDate() {
            this.customExpensingDateGrid.columnDefs = this.getCustomExpensingDateGridColumnDefs();

            this.customExpensingDateGrid.data = this.grantService.grant?.customExpensingDates || [];
        }

        // custom expensing date grid option
        private getCustomExpensingDateGridColumnDefs() {
            return [
                {
                    field: "amortizationStartDate",
                    displayName: "Amortization Start Date",
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    filterCellFiltered: true,
                    cellClass: 'grid-align-center',
                    enableCellEdit: false,
                    type: "date",
                    minWidth: 150,
                },
                {
                    field: "amortizationEndDate",
                    displayName: "Amortization End Date",
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    filterCellFiltered: true,
                    cellClass: 'grid-align-center',
                    enableCellEdit: false,
                    type: "date",
                    minWidth: 150,
                },
                {
                    field: "sharesToExpense",
                    displayName: "Custom Shares Expense",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    minWidth: 150,
                },
                {
                    field: "fairValuePerShare",
                    displayName: "Fair Value Per Share",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    minWidth: 150,
                },
                {
                    field: "evf",
                    displayName: "Evf Factor",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    minWidth: 150,
                },
                {
                    field: "estForfeitureRate",
                    displayName: "Estimated Forfeiture Rate",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    minWidth: 150
                }
            ] as uiGrid.IColumnDef[];
        }
    }

    angular.module('admin.grants').controller('adminGrantsCustomExpensingDateController', AdminGrantsCustomExpensingDateController);

})();