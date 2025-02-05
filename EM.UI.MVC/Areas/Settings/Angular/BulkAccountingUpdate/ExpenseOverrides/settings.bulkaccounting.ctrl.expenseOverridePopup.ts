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

        isFormValid = function () {
            if (this.newExpenseOverride.asOfDate && (this.newExpenseOverride.expenseToDate || (this.newExpenseOverride.commonEquivalentExpenseToDate == true)) && this.newExpenseOverride.vestedExpense) {
                this.FormValid = true;
            } else {
                this.FormValid = false;
            }
        };


        saveAndClose = () => {
            if (this.action === "Add") {
                this.isLoading = true;
                const expensePeriodOverrides = this.createExpensePeriodOverrides();
                const uniqueExpensePeriodOverrides = this.getUniqueExpensePeriodOverrides(expensePeriodOverrides);

                this.bulkAccountingService.createExpensePeriodOverrides(uniqueExpensePeriodOverrides)
                    .then(createExpenseOverrideResult => this.handleSaveResponse(createExpenseOverrideResult))
                    .catch(createExpenseOverrideException => this.handleSaveError(createExpenseOverrideException))
                    .finally(() => this.isLoading = false);
            }
        };

        private createExpensePeriodOverrides() {
            return this.selectedGrantIds.map(g => ({
                grantId: g.grantId,
                grantType: g.grantType,
                asOfDate: this.newExpenseOverride.asOfDate,
                expenseToDate: this.newExpenseOverride.expenseToDate,
                commonEquivalentExpenseToDate: this.newExpenseOverride.commonEquivalentExpenseToDate,
                vestedExpense: this.newExpenseOverride.vestedExpense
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

        private handleSaveResponse(createExpenseOverrideResult) {
            if (createExpenseOverrideResult.successful) {
                this.newExpenseOverride = this.getNewExpenseOverride();
                this.$uibModalInstance.close('saved');
            } else {
                this.$uibModalInstance.close("error");
            }
        }

        private handleSaveError(createExpenseOverrideException) {
            this.$uibModalInstance.close((createExpenseOverrideException.data.errors.filter((item, index) => createExpenseOverrideException.data.errors.indexOf(item) === index)).join('|'));
        }


        cancel = () => {
            this.$uibModalInstance.dismiss('cancel');
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("expenseOverrideUpdateController", ExpenseOverrideUpdateController);
}