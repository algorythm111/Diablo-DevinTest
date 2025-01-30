namespace settings.bulkAccountingUpdate {

    /** Enum for Accounting Method */
    enum AccountingMethod {
        Fixed = "Fixed",
        Variable = "Variable",
    }

    /** Enum for Amortization Expense From */
    enum ExpenseStartType {
        GrantDate = "Grant Date",
        VestingDate = "Vesting Date",
    }

    /** Enum for Amortization Method */
    enum AmortizationMethod {
        StraightLine = "Straight Line",
        Accelerated = "Accelerated",
    }

    /** Interface for Grant Information */
    interface IGrantInfo {
        accountingMethod: AccountingMethod | "";
        expenseStartType: ExpenseStartType | "";
        accountingCreateDate: Date | null;
        reEligibilityDate: Date | null;
        amortizationMethod: AmortizationMethod | "";
    }

    class GrantModalController {
        public static readonly $inject = ["$uibModalInstance"];

        public newGrantInfo: IGrantInfo = {
            accountingMethod: "",
            expenseStartType: "",
            accountingCreateDate: null,
            reEligibilityDate: null,
            amortizationMethod: "",
        };

        /** Convert Enum to Array for Binding */
        public accountingMethods = Object.values(AccountingMethod).map(value => ({ value }));
        public expenseStartTypes = Object.values(ExpenseStartType).map(value => ({ value }));
        public amortizationMethods = Object.values(AmortizationMethod).map(value => ({ value }));

        constructor(private readonly $uibModalInstance: ng.ui.bootstrap.IModalServiceInstance) { }

        /** Check if at least one field is filled */
        public isFormValid(): boolean {
            return !!(
                this.newGrantInfo.accountingMethod ||
                this.newGrantInfo.expenseStartType ||
                this.newGrantInfo.accountingCreateDate ||
                this.newGrantInfo.reEligibilityDate ||
                this.newGrantInfo.amortizationMethod
            );
        }

        public cancel(): void {
            this.$uibModalInstance.dismiss();
        }

        public saveAndClose(): void {
            if (this.isFormValid()) {
                this.$uibModalInstance.close(this.newGrantInfo);
            }
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("GrantModalController", GrantModalController);
}
