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
            "selectedRows",
            "action"
        ];
        private readonly storage: ngStorage.StorageService;
        private newExpenseOverride: IExpenseOverride;
        FormValid: boolean = false;
        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly $scope: ng.IScope,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly selectedRows: any[],
            private readonly action: string,
        ) {
            this.newExpenseOverride = this.getNewExpenseOverride();
            this.storage = $sessionStorage;
            this.$scope.$watch('ctrl.newExpenseOverride', (newValue, oldValue) => {
                this.isFormValid();
            }, true);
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
            } else if (this.action === "New") {
                this.FormValid = Boolean(asOfDate && expenseToDate && commonEquivalentExpenseToDate && vestedExpense);
            }
        }


        saveAndClose = () => {
        }

        cancel = () => {
            this.$uibModalInstance.dismiss('cancel');
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("expenseOverrideUpdateController", ExpenseOverrideUpdateController);
}