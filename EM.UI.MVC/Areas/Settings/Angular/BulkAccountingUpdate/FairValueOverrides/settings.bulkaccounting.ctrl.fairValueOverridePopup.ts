namespace settings.bulkAccountingUpdate {
    class FairValueOverrideUpdateController {
        public static readonly $inject = [
            "bulkAccountingService",
            "$scope",
            "$uibModalInstance",
            "$localStorage",
            "selectedRows",
            "action"
        ];
        public selectedRowData: any[];
        private readonly pageName: string = '';
        public newFairValueOverride: IFairValueOverride = this.getNewFairValueOverride(); 
        public isLoading: boolean = false;
        public FormValid: boolean = false;
        public isNew: boolean = false;
        public fasOrIrsfExpenseRewrite: boolean = false;

        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $scope: ng.IScope,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly $localStorage: LocalStorageService,
            private readonly selectedRows: any[],
            private readonly action: string
        ) {
            this.selectedRowData = selectedRows;
            this.isNew = action === "Add";
            this.pageName = this.isNew ? "Add New Fair value Override" : "Fair value Overrides Value Updates";
            this.fasOrIrsfExpenseRewrite = this.$localStorage.userProfileLocal.fasOrIrsfExpenseRewrite;
            this.isFormValid()
            this.$scope.$watch('ctrl.newFairValueOverride', (newValue, oldValue) => {
                this.isFormValid();
            }, true);
        }

        private getNewFairValueOverride(): IFairValueOverride {
            return {
                asOfDate: null,
                fairValue: null,
                vestingDate: null,
                marketPrice: null,
                purchasePrice: null,
                volatilityRate: null,
                expectedTerm: null,
                interestRate: null,
                dividendYield: null,
                accountingStandard: null,
            };
        }

        isFormValid = () => {
            if (this.action === "Add") {
                this.FormValid = this.newFairValueOverride.asOfDate != null && this.newFairValueOverride.fairValue != null;
            }
            else if (this.action == "Update") {
                this.FormValid = [
                    this.newFairValueOverride.asOfDate,
                    this.newFairValueOverride.fairValue,
                    this.newFairValueOverride.accountingStandard,
                    this.newFairValueOverride.dividendYield,
                    this.newFairValueOverride.marketPrice,
                    this.newFairValueOverride.purchasePrice,
                    this.newFairValueOverride.volatilityRate,
                    this.newFairValueOverride.expectedTerm,
                    this.newFairValueOverride.vestingDate,
                    this.newFairValueOverride.interestRate
                ].some(value => value != null);
            }
        }

        cancel = () => {
            this.$uibModalInstance.dismiss('cancel');
        }

        saveAndClose = () => {
            if (this.isNew) {
                this.processFairValueOverrideAdd();
            }
            else {
                this.processFairValueOverrideUpdate();
            }
        }

        processFairValueOverrideAdd = () => {

        }

        processFairValueOverrideUpdate = () => {

        }
    }
    angular.module("settings.bulkAccountingUpdate")
        .controller("fairValueOverrideUpdateController", FairValueOverrideUpdateController);
}