namespace settings.bulkAccountingUpdate {
    class ForfeitureRateOverrideUpdateController {

        public static readonly $inject = [
            "bulkAccountingService",
            "$uibModalInstance",
            "selectedRows",
            "action"
        ];
        public selectedRowData: any[];// This will hold the selected grant data
        private readonly pageName: string = '';
        public newForfeitureRateOverride: IForfeitureRateOverride = this.getNewForfeitureRateOverride(); // This will hold the form data
        public isLoading: boolean = false;
        public isNew: boolean = false;
        private readonly isPerformanceEnabled: boolean = false;
        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly selectedRows: any[],
            private readonly action: string
        ) {
            this.selectedRowData = selectedRows;
            this.isNew = action === "New";
            this.pageName = this.isNew ? "Add New Forfeiture Rate Override" : "Forfeiture Rate Overrides Value Updates";
            this.isPerformanceEnabled = this.bulkAccountingService.isPerformanceHybridEnabled;
        }

        private getNewForfeitureRateOverride(): IForfeitureRateOverride {
            return {
                asOfDate: null,
                forFeiturePercentage: null,
                ...(this.isPerformanceEnabled && { vestingDate: null as Date }),
                awardId: null,
                optionId: null,
                awardType: null
            };
        }

        newForfeitureRate = () => {
            return this.selectedRowData.map(g => ({
                optionId: g.optionId,
                awardId: g.awardId,
                forfeitureRateId: g.forfeitureRateId,
                awardType: g.awardType,
                asOfDate: this.newForfeitureRateOverride.asOfDate,
                forFeiturePercentage: this.newForfeitureRateOverride.forFeiturePercentage,
                ...(this.isPerformanceEnabled && { vestingDate: this.newForfeitureRateOverride.vestingDate })
            }));
        }

        shouldAddOverride = () => {
            return this.selectedRowData.some(forfeitureRateOverride => !forfeitureRateOverride.forfeitureRateId || (forfeitureRateOverride.asOfDate !== this.newForfeitureRateOverride.asOfDate && this.newForfeitureRateOverride.asOfDate)) &&
                this.newForfeitureRateOverride.forFeiturePercentage != null;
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
                this.newForfeitureRateOverride = this.getNewForfeitureRateOverride();
                this.$uibModalInstance.close('saved');
            }
        }

        handleError = (ex) => {
            const errors = ex.data.errors.filter((item, index) => ex.data.errors.indexOf(item) === index).join('|');
            this.$uibModalInstance.close(errors);
        }

        cancel = () => {
            this.$uibModalInstance.dismiss('cancel');
        }

        saveAndClose = () => {
            if (this.isNew) {
                // yet to implement
            }
            else {
                this.processForfeitureRateOverrideUpdate();
            }
        }

        createForfeitureRateOverrides = (forfeitureRateOverrides: IForfeitureRateOverride[]) => {
            this.bulkAccountingService.createForfeitureRateOverrides(forfeitureRateOverrides).then(this.handleSuccess)
                .catch(this.handleError)
                .finally(() => this.isLoading = false);
        }

        processForfeitureRateOverrideUpdate = () => {
            this.isLoading = true;
            const shouldAddOverride = this.shouldAddOverride();
            if (shouldAddOverride) {
                const forfeitureRateOverrides = this.getUniqueOverrides(this.newForfeitureRate());
                this.createForfeitureRateOverrides(forfeitureRateOverrides);
            }
            else {
                const forfeitureRateOverrides = this.selectedRowData
                    .filter(data => data.forfeitureRateId != null)
                    .map(data => this.updateForfeitureRateOverride(data));

                if (forfeitureRateOverrides.length > 0) {
                    this.updateForfeitureRateOverrides(forfeitureRateOverrides);
                }
                else {
                    this.$uibModalInstance.close("Please fill the required fields.");
                    this.isLoading = false;
                }
            }
        }


        updateForfeitureRateOverride = (data: any): IUpdateForfeitureRateOverride => {
            return {
                optionId: data.optionId ?? null,
                awardId: data.awardId ?? null,
                forfeitureRateId: data.forfeitureRateId,
                asOfDate: this.newForfeitureRateOverride.asOfDate ?? data.asOfDate,
                forFeiturePercentage: this.newForfeitureRateOverride.forFeiturePercentage ?? data.forfeiturePercentage,
                ...(this.isPerformanceEnabled && { vestingDate: this.newForfeitureRateOverride.vestingDate ?? data.vestingDate }),
            };
        }

        updateForfeitureRateOverrides = (forfeitureRateOverrides: IUpdateForfeitureRateOverride[]) => {
            this.bulkAccountingService.updateForfeitureRateOverrides(forfeitureRateOverrides).then(this.handleSuccess)
                .catch(this.handleError)
                .finally(() => this.isLoading = false);

        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("forfeitureRateOverrideUpdateController", ForfeitureRateOverrideUpdateController);
}