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
        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly selectedRows: any[],
            private readonly action: string
        ) {
            this.selectedRowData = selectedRows;
            this.isNew = action === "New";
            action === "New" ? this.pageName = "Add New Forfeiture Rate Override" : this.pageName = "Forfeiture Rate Overrides Value Updates";
        }

        private getNewForfeitureRateOverride(): IForfeitureRateOverride {
            return {
                asOfDate: null,
                forFeiturePercentage: null,
                metricNumber: null,
                vestingDate: null,
                awardId: null,
                optionId: null
            };
        }

        cancel = () => {
            this.$uibModalInstance.dismiss('cancel');
        }

        saveAndClose = () => {
            if (this.isNew) {
                this.processForfeitureRateOverrideAdd();
            }
            else {
                this.processForfeitureRateOverrideUpdate();
            }
        }

        processForfeitureRateOverrideAdd = () => {
            this.isLoading = true;
            let forfeitureRateOverrides: IForfeitureRateOverride[] = [];
            for (let data of this.selectedRowData) {
                let forfeitureRateOverride: IForfeitureRateOverride = {
                    optionId: !angular.isUndefined(data.optionId) ? data.optionId : null,
                    awardId: !angular.isUndefined(data.awardId) ? data.awardId : null,
                    asOfDate: this.newForfeitureRateOverride.asOfDate,
                    forFeiturePercentage: this.newForfeitureRateOverride.forFeiturePercentage,
                    metricNumber: this.bulkAccountingService.isPerformanceHybridEnabled ? this.newForfeitureRateOverride.metricNumber : null,
                    vestingDate: this.bulkAccountingService.isPerformanceHybridEnabled ? this.newForfeitureRateOverride.vestingDate : null
                };

                forfeitureRateOverrides.push(forfeitureRateOverride);
            }
            this.createForfeitureRateOverrides(forfeitureRateOverrides);
        }

        createForfeitureRateOverrides = (forfeitureRateOverrides: IForfeitureRateOverride[]) => {
            //this.bulkAccountingService.createForfeitureRateOverrides(forfeitureRateOverrides).then(res => {
            //    if (res.successful) {
            //        this.newForfeitureRateOverride = this.getNewForfeitureRateOverride();
            //        this.$uibModalInstance.close(this.action);
            //    }
            //}).catch((ex) => {
            //    this.$uibModalInstance.close('error');
            //}).finally(() => {
            //    this.isLoading = false;
            //});

            // uncomment above lines and Delete below line after integration with backend
            this.$uibModalInstance.close("Not implemented");
        }

        processForfeitureRateOverrideUpdate = () => {
            this.isLoading = true;
            let forfeitureRateOverrides: IUpdateForfeitureRateOverride[] = [];
            for (let data of this.selectedRowData) {
                let forfeitureRateOverride: IUpdateForfeitureRateOverride = {
                    optionId: !angular.isUndefined(data.optionId) ? data.optionId : null,
                    awardId: !angular.isUndefined(data.awardId) ? data.awardId : null,
                    forfeitureRateId: data.forfeitureRateId,
                    asOfDate: this.newForfeitureRateOverride.asOfDate,
                    forFeiturePercentage: this.newForfeitureRateOverride.forFeiturePercentage,
                    metricNumber: this.bulkAccountingService.isPerformanceHybridEnabled ? this.newForfeitureRateOverride.metricNumber : null,
                    vestingDate: this.bulkAccountingService.isPerformanceHybridEnabled ? this.newForfeitureRateOverride.vestingDate : null
                };

                forfeitureRateOverrides.push(forfeitureRateOverride);
            }
            this.updateForfeitureRateOverrides(forfeitureRateOverrides);
        }

        updateForfeitureRateOverrides = (forfeitureRateOverrides: IUpdateForfeitureRateOverride[]) => {
            //this.bulkAccountingService.updateForfeitureRateOverrides(forfeitureRateOverrides).then(res => {
            //    if (res.successful) {
            //        this.newForfeitureRateOverride = this.getNewForfeitureRateOverride();
            //        this.$uibModalInstance.close(this.action);
            //    }
            //}).catch((ex) => {
            //    this.$uibModalInstance.close('error');
            //}).finally(() => {
            //    this.isLoading = false;
            //});

            // uncomment above lines and Delete below line after integration with backend
            this.$uibModalInstance.close("Not implemented");
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("forfeitureRateOverrideUpdateController", ForfeitureRateOverrideUpdateController);
}