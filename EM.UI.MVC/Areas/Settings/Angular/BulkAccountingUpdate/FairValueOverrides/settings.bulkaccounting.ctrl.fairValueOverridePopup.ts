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
        private readonly pageName: string = '';
        public newFairValueOverride: IFairValueOverride = this.getNewFairValueOverride(); 
        public isLoading: boolean = false;
        public FormValid: boolean = false;
        public isNew: boolean = false;
        public fasOrIrsfExpenseRewrite: boolean = false;
        public vestingDateOrTrancheDate: string;
        public accountingStandards = Object.keys(AccountingStandard)
            .filter(key => key)
            .map(key => ({ name: key, id: AccountingStandard[key] }));

        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $scope: ng.IScope,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly $localStorage: LocalStorageService,
            private readonly selectedRows: any[],
            private readonly action: string
        ) {
            this.isNew = action === "Add";
            this.pageName = this.isNew ? "Add New Fair value Override" : "Fair value Overrides Value Updates";
            this.fasOrIrsfExpenseRewrite = this.bulkAccountingService.fasOrIrsfExpenseRewrite;
            this.$scope.$watch('ctrl.newFairValueOverride', (newValue, oldValue) => {
                this.isFormValid();
            }, true);
            this.vestingDateOrTrancheDate = this.bulkAccountingService.isPerformanceHybridEnabled ? "VESTING DATE" : "TRANCHE DATE";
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
                riskFreeInterestRate: null,
                dividendYield: null,
                accountingStandard: AccountingStandard.FAS,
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
                    this.newFairValueOverride.riskFreeInterestRate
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
            this.isLoading = true;
            const fairValueOverrides = this.getUniqueOverrides(this.newFairValueOverrides());
            this.addFairValueOverrides(fairValueOverrides);
        }

        newFairValueOverrides = () => {
            return this.selectedRows.map(g => ({
                optionId: g.optionId,
                awardId: g.awardId,
                asOfDate: this.newFairValueOverride.asOfDate,
                fairValue: this.newFairValueOverride.fairValue,
                vestDate: this.newFairValueOverride.vestingDate,
                purchasePrice: this.newFairValueOverride.purchasePrice,
                marketPrice: this.newFairValueOverride.marketPrice,
                volatilityRate: this.newFairValueOverride.volatilityRate,
                expectedTerm: this.newFairValueOverride.expectedTerm,
                dividendYield: this.newFairValueOverride.dividendYield,
                riskFreeInterestRate: this.newFairValueOverride.riskFreeInterestRate,
                accountingStandard: this.newFairValueOverride.accountingStandard,
            }));
        }

        addFairValueOverrides = (fairValueOverrides) => {
            this.bulkAccountingService.addFairValueOverrides(fairValueOverrides)
                .then(this.handleSuccess)
                .catch(this.handleError)
                .finally(() => this.isLoading = false);
        }

        processFairValueOverrideUpdate = () => {

        }

        getUniqueOverrides = (overrides) => {
            const seen = new Set();
            return overrides.filter(o => {
                const identifier = (o.optionId || o.awardId) + (o.optionId ? 'O' : 'R');
                if (seen.has(identifier)) return false;
                seen.add(identifier);
                return true;
            });
        }

        handleSuccess = (res) => {
            if (res.successful) {
                this.newFairValueOverride = this.getNewFairValueOverride();
                this.$uibModalInstance.close('saved');
            }
        }

        handleError = (ex) => {
            const errors = ex.data.errors.filter((item, index) => ex.data.errors.indexOf(item) === index).join('|');
            this.$uibModalInstance.close(errors);
        } 

    }
    angular.module("settings.bulkAccountingUpdate")
        .controller("fairValueOverrideUpdateController", FairValueOverrideUpdateController);
}