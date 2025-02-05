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
            if (this.action == "Add") {
                this.isLoading = true;
                const expenseperiodOverrides = [];
                for (let g of this.selectedGrantIds) {
                    let expenseperiodOverride = {
                        grantId: g.grantId,
                        grantType: g.grantType,
                        asOfDate: this.newExpenseOverride.asOfDate,
                        expenseToDate: this.newExpenseOverride.expenseToDate,
                        commonEquivalentExpenseToDate: this.newExpenseOverride.commonEquivalentExpenseToDate,
                        vestedExpense: this.newExpenseOverride.vestedExpense
                    };
                    expenseperiodOverrides.push(expenseperiodOverride);
                }

                const expenseOverideSet = new Set();
                const uniqueExpensePeriodOverrides = expenseperiodOverrides.filter(o => {
                    if (expenseOverideSet.has(o.grantId + o.grantType)) {
                        return false;
                    }
                    expenseOverideSet.add(o.grantId + o.grantType);
                    return true;
                });

                this.bulkAccountingService.createExpensePeriodOverrides(uniqueExpensePeriodOverrides).then(res => {
                    debugger;
                    if (res.successful) {
                        this.newExpenseOverride = this.getNewExpenseOverride();
                        this.$uibModalInstance.close('saved');
                    } else {
                        this.$uibModalInstance.close("error");
                    }
                }).catch((ex) => {
                    this.$uibModalInstance.close((ex.data.errors.filter((item, index) => ex.data.errors.indexOf(item) === index)).join('|'));
                }).finally(() => {
                    this.isLoading = false;
                });
            }
        }

        cancel = () => {
            this.$uibModalInstance.dismiss('cancel');
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("expenseOverrideUpdateController", ExpenseOverrideUpdateController);
}