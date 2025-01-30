namespace settings.bulkAccountingUpdate {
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
        private newExpenseOverride = this.getNewExpenseOverride();
        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly $scope: ng.IScope,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly selectedRows: any[],
            private readonly action: string,
        ) {
            this.storage = $sessionStorage;
            this.$scope.$watch('ctrl.newExpenseOverride', (newValue, oldValue) => {
                this.isFormValid();
            }, true);
        }
        pageName = "Expense Overrides";

        private getNewExpenseOverride() {
            return {
                asOfDate: null as Date,
                expenseToDate: null,
                commonEquivalentExpenseToDate: null,
                vestedExpense: null
            };
        }
        isFormValid = function () {
            if (this.action == "Update") {
                if (this.newExpenseOverride.asOfDate || this.newExpenseOverride.expenseToDate || this.newExpenseOverride.commonEquivalentExpenseToDate || this.newExpenseOverride.vestedExpense) {
                    this.FormValid = true;
                } else {
                    this.FormValid = false;
                }
            }
            else if (this.action == "New") {
                if (this.newExpenseOverride.asOfDate && this.newExpenseOverride.expenseToDate && this.newExpenseOverride.commonEquivalentExpenseToDate && this.newExpenseOverride.vestedExpense) {
                    this.FormValid = true;
                } else {
                    this.FormValid = false;
                }
            }
        };

        saveAndClose = () => {
        }

        cancel = () => {
            this.$uibModalInstance.dismiss('cancel');
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("expenseOverrideUpdateController", ExpenseOverrideUpdateController);
}