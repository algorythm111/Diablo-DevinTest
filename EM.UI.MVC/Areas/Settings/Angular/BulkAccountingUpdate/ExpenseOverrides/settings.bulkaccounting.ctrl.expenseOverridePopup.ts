namespace settings.bulkAccountingUpdate {
    interface IExpenseOverride {
        asOfDate: Date | null;
        expenseToDate: number | null;
        commonEquivalentExpenseToDate: number | null;
        vestedExpense: number | null;
    }
    class ExpenseOverrideUpdateController {

        public static readonly $inject = [
            "bulkAccountingService",
            "$sessionStorage",
            "$scope",
            "$uibModalInstance",
            "action",
            "selectedRows"
        ];
        private readonly storage: ngStorage.StorageService;
        private newExpenseOverride: IExpenseOverride;
        FormValid: boolean = false;
        selectedGrantIds: any[];
        isLoading: boolean = false;
        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly $scope: ng.IScope,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly action: string,
            private readonly selectedRows: any[]
        ) {
            this.newExpenseOverride = this.getNewExpenseOverride();
            this.storage = $sessionStorage;
            this.$scope.$watch('ctrl.newExpenseOverride', (newValue, oldValue) => {
                this.isFormValid();
            }, true);
            this.selectedGrantIds = selectedRows;
        }
        pageName = "Expense Overrides";

        private getNewExpenseOverride(): IExpenseOverride {
            return {
                asOfDate: null,
                expenseToDate: null,
                commonEquivalentExpenseToDate: null,
                vestedExpense: null
            };
        }

        private isFormValid(): void {
            const { asOfDate, expenseToDate, commonEquivalentExpenseToDate, vestedExpense } = this.newExpenseOverride;

            if (this.action === "Update") {
                this.FormValid = Boolean(asOfDate || expenseToDate || commonEquivalentExpenseToDate || vestedExpense);
            } else if (this.action === "Add") {
                this.FormValid = Boolean(asOfDate && expenseToDate && commonEquivalentExpenseToDate && vestedExpense);
            }
        }


        saveAndClose = () => {
            this.isLoading = true;
            if (this.action === "Add") {
                const expensePeriodOverrides = this.createExpensePeriodOverrides();
                const uniqueExpensePeriodOverrides = this.getUniqueExpensePeriodOverrides(expensePeriodOverrides);

                this.bulkAccountingService.createExpensePeriodOverrides(uniqueExpensePeriodOverrides)
                    .then(createExpenseOverrideResult => this.handleSaveResponse(createExpenseOverrideResult, "added"))
                    .catch(createExpenseOverrideException => this.handleSaveError(createExpenseOverrideException))
                    .finally(() => this.isLoading = false);
            }
            if (this.action === "Update") {
                const shouldAddOverride = this.selectedGrantIds.some(expenseOverride => !expenseOverride.asOfDate || (expenseOverride.asOfDate !== this.newExpenseOverride.asOfDate && this.newExpenseOverride.asOfDate));
                if (shouldAddOverride) {
                    if (!(this.newExpenseOverride.asOfDate && this.newExpenseOverride.expenseToDate && this.newExpenseOverride.commonEquivalentExpenseToDate && this.newExpenseOverride.vestedExpense))
                        this.$uibModalInstance.close("error");
                    const expensePeriodOverrides = this.createExpensePeriodOverrides();
                    const uniqueExpensePeriodOverrides = this.getUniqueExpensePeriodOverrides(expensePeriodOverrides);
                    this.bulkAccountingService.updateExpensePeriodOverrides(uniqueExpensePeriodOverrides)
                        .then(updateExpenseOverrideResult => this.handleSaveResponse(updateExpenseOverrideResult, "updated"))
                        .catch(updateExpenseOverrideException => this.handleSaveError(updateExpenseOverrideException))
                        .finally(() => this.isLoading = false);
                }
                else {
                    const expensePeriodOverrides = this.updateExpensePeriodOverrides();
                    this.bulkAccountingService.updateExpensePeriodOverrides(expensePeriodOverrides)
                        .then(updateExpenseOverrideResult => this.handleSaveResponse(updateExpenseOverrideResult, "updated"))
                        .catch(updateExpenseOverrideException => this.handleSaveError(updateExpenseOverrideException))
                        .finally(() => this.isLoading = false);
                }
            }
        };

        private createExpensePeriodOverrides() {
            return this.selectedGrantIds.map(selectedGrant => ({
                grantId: selectedGrant.grantId,
                grantType: selectedGrant.grantType,
                asOfDate: this.newExpenseOverride.asOfDate,
                expenseToDate: this.newExpenseOverride.expenseToDate,
                commonEquivalentExpenseToDate: this.newExpenseOverride.commonEquivalentExpenseToDate,
                vestedExpense: this.newExpenseOverride.vestedExpense
            }));
        }

        private updateExpensePeriodOverrides() {
            return this.selectedGrantIds.map(selectedGrant => ({
                grantId: selectedGrant.grantId,
                grantType: selectedGrant.grantType,
                asOfDate: this.newExpenseOverride.asOfDate ?? selectedGrant.asOfDate,
                expenseToDate: this.newExpenseOverride.expenseToDate ?? selectedGrant.expenseToDate,
                commonEquivalentExpenseToDate: this.newExpenseOverride.commonEquivalentExpenseToDate ?? selectedGrant.commonEquivalentExpenseToDate,
                vestedExpense: this.newExpenseOverride.vestedExpense ?? selectedGrant.vestedExpense 
            }));
        }

        private getUniqueExpensePeriodOverrides(expensePeriodOverrides) {
            const expenseOverrideSet = new Set();
            return expensePeriodOverrides.filter(o => {
                const key = o.grantId + o.grantType;
                if (expenseOverrideSet.has(key)) return false;
                expenseOverrideSet.add(key);
                return true;
            });
        }

        private handleSaveResponse(expenseOverrideResult, message) {
            if (expenseOverrideResult.successful) {
                this.newExpenseOverride = this.getNewExpenseOverride();
                this.$uibModalInstance.close(message);
            } else {
                this.$uibModalInstance.close("error");
            }
        }

        private handleSaveError(expenseOverrideException) {
            this.$uibModalInstance.close((expenseOverrideException.data.errors.filter((item, index) => expenseOverrideException.data.errors.indexOf(item) === index)).join('|'));
        }


        cancel = () => {
            this.$uibModalInstance.dismiss('cancel');
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("expenseOverrideUpdateController", ExpenseOverrideUpdateController);
}