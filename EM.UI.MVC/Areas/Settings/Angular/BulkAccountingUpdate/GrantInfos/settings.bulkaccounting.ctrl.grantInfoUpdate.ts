/*/// <reference path="settings.bulkaccounting.ts" />*/

namespace settings.bulkAccountingUpdate {

    class GrantModalController {
        public static readonly $inject = ["$uibModalInstance"];

        // Using the imported interface for newGrantInfo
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
