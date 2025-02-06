/*/// <reference path="settings.bulkaccounting.ts" />*/

namespace settings.bulkAccountingUpdate {

    class GrantModalController {
        public static readonly $inject = ["$uibModalInstance", "bulkAccountingService", "$sessionStorage", "selectedGrants", "uiAlertsService"];
        private readonly storage: ngStorage.StorageService;
        isLoading: boolean = false;

        public newGrantInfo: IGrantInfo = {
            accountingMethod: null,
            expenseStartType: null,
            accountingCreateDate: null,
            reEligibilityDate: null,
            amortizationMethod: null,
            awardIds: [],
            optionIds: [],
        };
        expenseStartTypes = Object.keys(ExpenseStartType)
            .filter(key => key)
            .map(key => ({ name: key, id: ExpenseStartType[key] }));
        
        accountingMethods = Object.keys(AccountingMethod)
            .filter(key => key)
            .map(key => ({ name: key, id: AccountingMethod[key] }));

        amortizationMethods = Object.keys(AmortizationMethod)
            .filter(key => key)
            .map(key => ({ name: key, id: AmortizationMethod[key] }));


        constructor(
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalServiceInstance,
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly selectedGrants: any,
            private uiAlertsService: uic.UiAlertsService,
        ) {
            this.storage = $sessionStorage;
            this.newGrantInfo.awardIds = selectedGrants.map(s => s.awardId);
            this.newGrantInfo.optionIds = selectedGrants.map(s => s.optionId);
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

        public saveAndClose(): void {
            if (this.isFormValid()) {
                this.isLoading = true;
                this.bulkAccountingService.UpdateGrantInfo(this.newGrantInfo)
                    .then((updatedData) => {
                        this.$uibModalInstance.close(updatedData);
                        this.uiAlertsService.success("Grant Info Updated Successfully");
                    })
                    .catch((ex) => {
                        this.$uibModalInstance.close((ex.data.errors.filter((item, index) => ex.data.errors.indexOf(item) === index)).join('|'));
                    }).finally(() => {
                        this.isLoading = false;
                    });
            }
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("GrantModalController", GrantModalController);
}
