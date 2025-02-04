/*/// <reference path="settings.bulkaccounting.ts" />*/

namespace settings.bulkAccountingUpdate {

    class GrantModalController {
        public static readonly $inject = ["$uibModalInstance", "bulkAccountingService", "$sessionStorage", "selectedGrants","uiAlertsService"];
        private readonly storage: ngStorage.StorageService;
        // Using the imported interface for newGrantInfo
        public newGrantInfo: IGrantInfo = {
            accountingMethod: "",           
            expenseStartType: "",          
            accountingCreateDate: null, 
            reEligibilityDate: null,   
            amortizationMethod: "",   
            awardIds: [], 
            optionIds:[],
        };

        /** Convert Enum to Array for Binding */
        public accountingMethods = Object.values(AccountingMethod).map(value => ({ value }));
        public expenseStartTypes = Object.values(ExpenseStartType).map(value => ({ value }));
        public amortizationMethods = Object.values(AmortizationMethod).map(value => ({ value }));

        constructor(
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalServiceInstance,
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly selectedGrants: any,
            private uiAlertsService: uic.UiAlertsService,
        ) {
            this.storage = $sessionStorage;
            this.newGrantInfo.awardIds = selectedGrants.map(s => s.awardId).filter(id => id);
            this.newGrantInfo.optionIds = selectedGrants.map(s => s.optionId).filter(id => id);

        }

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

        public save(): void {
            if (this.isFormValid()) {
                this.bulkAccountingService.UpdateGrantInfo(this.newGrantInfo)
                    .then((updatedData) => {
                        // Send updated data back to GrantInfoController
                        this.$uibModalInstance.close(updatedData);
                        this.uiAlertsService.success("Grant Info Updated Successfully");
                    })
            }
        }

    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("GrantModalController", GrantModalController);
}
