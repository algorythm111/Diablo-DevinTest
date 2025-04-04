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
        public newFairValueOverride: IFairValueOverride; 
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
            this.newFairValueOverride = this.getNewFairValueOverride();
            this.vestingDateOrTrancheDate = this.bulkAccountingService.isPerformanceHybridEnabled ? "VESTING DATE" : "TRANCHE DATE";
        }

        private getNewFairValueOverride(): IFairValueOverride {
            let accountingStandard = null;

            if (this.fasOrIrsfExpenseRewrite) {
                if (this.action === "Add") {
                    accountingStandard = AccountingStandard.FAS;
                }
            }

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
                accountingStandard: accountingStandard,
                };
            }

        isFormValid = () => {
            if (this.action === "Add") {
                this.FormValid = this.newFairValueOverride.asOfDate != null
                    && this.newFairValueOverride.fairValue != null
                    && (this.newFairValueOverride.vestingDate == null
                        || this.newFairValueOverride.asOfDate <= this.newFairValueOverride.vestingDate);

                let asOfDate = this.newFairValueOverride.asOfDate as unknown as ng.INgModelController;
                let validationErrorKey = "AsOfDate cannot be greater than Vesting/Tranche Date";
                asOfDate.$setValidity(validationErrorKey, this.FormValid);


            }
            else if (this.action == "Update") {
                this.FormValid = [
                    this.newFairValueOverride.fairValue,
                    ...(this.fasOrIrsfExpenseRewrite ? [this.newFairValueOverride.accountingStandard] : []),
                    this.newFairValueOverride.dividendYield,
                    this.newFairValueOverride.marketPrice,
                    this.newFairValueOverride.purchasePrice,
                    this.newFairValueOverride.volatilityRate,
                    this.newFairValueOverride.expectedTerm,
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
                ...(this.fasOrIrsfExpenseRewrite && { accountingStandard: this.newFairValueOverride.accountingStandard }),
            }));
        }

        updateFairValueOverrides = () => {
            return this.selectedRows.map(g => ({
                optionId: g.optionId,
                awardId: g.awardId,
                overrideId: g.overrideId,
                fairValue: this.newFairValueOverride.fairValue ?? g.fairValue,
                purchasePrice: this.newFairValueOverride.purchasePrice ?? g.purchasePrice,
                marketPrice: this.newFairValueOverride.marketPrice ?? g.marketPrice,
                volatilityRate: this.newFairValueOverride.volatilityRate ?? g.volatilityRate,
                expectedTerm: this.newFairValueOverride.expectedTerm ?? g.expectedTerm,
                dividendYield: this.newFairValueOverride.dividendYield ?? g.dividendYield,
                riskFreeInterestRate: this.newFairValueOverride.riskFreeInterestRate ?? g.riskFreeInterestRate,
                ...(this.fasOrIrsfExpenseRewrite && { accountingStandard: this.newFairValueOverride.accountingStandard ?? g.accountingStandard }),
            })).filter(x => x.overrideId != null);
        }

        addFairValueOverrides = (fairValueOverrides) => {
            this.bulkAccountingService.addFairValueOverrides(fairValueOverrides)
                .then(this.handleSuccess)
                .catch(this.handleError)
                .finally(() => this.isLoading = false);
        }

        processFairValueOverrideUpdate = () => {
            let fairValueOverridesToUpdate = this.updateFairValueOverrides();
            this.bulkAccountingService.updateFairValueOverrides(fairValueOverridesToUpdate)
                .then(this.handleSuccess)
                .catch(this.handleError)
                .finally(() => this.isLoading = false);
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