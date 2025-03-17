/*/// <reference path="settings.bulkaccounting.ts" />*/

namespace settings.bulkAccountingUpdate {

    class GrantModalController {
        public static readonly $inject = ["$uibModalInstance", "bulkAccountingService", "$sessionStorage", "selectedGrants", "uiAlertsService", "$scope", "action"];
        private readonly storage: ngStorage.StorageService;
        isLoading: boolean = false;
        FormValid: boolean = false;

        public newGrantInfo: IGrantInfo = {
            accountingMethod: null,
            expenseStartType: null,
            accountingCreateDate: null as Date,
            reEligibilityDate: null as Date,
            amortizationMethod: null,
            forfeitureMethod: null,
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

        forfeitureMethods = Object.keys(ForfeitureMethod)
            .filter(key => key)
            .map(key => ({ name: key, id: ForfeitureMethod[key] }));

        constructor(
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly selectedGrants: any,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $scope: ng.IScope,
            private readonly action: string,
        ) {
            this.storage = $sessionStorage;
            this.$scope.$watch('ctrl.newGrantInfo', (newValue, oldValue) => {
                this.isFormValid();
            }, true);
            this.newGrantInfo.awardIds = selectedGrants.map(s => s.awardId);
            this.newGrantInfo.optionIds = selectedGrants.map(s => s.optionId);
        }

        /** Check if at least one field is filled */
        isFormValid = function () {
            if (
                (
                    this.newGrantInfo.accountingMethod ||
                    this.newGrantInfo.expenseStartType ||
                    this.newGrantInfo.accountingCreateDate ||
                    this.newGrantInfo.reEligibilityDate ||
                    this.newGrantInfo.amortizationMethod ||
                    this.newGrantInfo.forfeitureMethod
                ) &&
                (
                    typeof (this.newGrantInfo.accountingCreateDate) != 'undefined' &&
                    typeof (this.newGrantInfo.reEligibilityDate) != 'undefined'
                )
            ) {
                this.FormValid = true;
            } else {
                this.FormValid = false;
            }
        };

        public cancel(): void {
            this.$uibModalInstance.dismiss();
        }

        public saveAndClose(): void {
            this.isLoading = true;
            this.bulkAccountingService.UpdateGrantInfo(this.newGrantInfo)
                .then((updatedData) => {
                    this.$uibModalInstance.close(updatedData);
                })
                .catch((ex) => {
                    this.$uibModalInstance.close((ex.data.errors.filter((item, index) => ex.data.errors.indexOf(item) === index)).join('|'));
                }).finally(() => {
                    this.isLoading = false;
                });
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("GrantModalController", GrantModalController);
}
