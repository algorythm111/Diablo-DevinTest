namespace settings.bulkAccountingUpdate {
    class ServicePeriodOverrideUpdateController {

        public static readonly $inject = [
            "bulkAccountingService",
            "$scope",
            "$uibModalInstance",
            "selectedRows",
            "action"
        ];

        private readonly storage: ngStorage.StorageService;
        selectedGrantIds: any[];
        private readonly pageName: string = '';
        public newServicePeriod = this.getNewServicePeriod(); 
        addNewServicePeriodForm: any; 
        FormValid: boolean = false;
        isLoading: boolean = false;
        private readonly isPerformanceEnabled: boolean = false;
        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $scope,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly selectedRows: any[],
            private readonly action: string
        ) {
            this.addNewServicePeriodForm = this.$scope.addNewServicePeriodForm as IFormController;
            this.selectedGrantIds = selectedRows;
            this.isFormValid()
            this.$scope.$watch('ctrl.newServicePeriod', (newValue, oldValue) => {
                this.isFormValid();
            }, true);
            this.isPerformanceEnabled = this.bulkAccountingService.isPerformanceHybridEnabled;
        }

        private getNewServicePeriod(): IServicePeriod {
            return {
                asOfDate: null as Date,
                recognizeUnamortizedExpenseStraightline: false,
                servicePeriodBeginDate: null,
                servicePeriodEndDate: null,
                ...(this.isPerformanceEnabled && { vestingDate: null as Date })
            };
        }

        cancel = () => {
            this.$uibModalInstance.dismiss('cancel');
        }

        saveAndClose = () => {
            if (this.action === 'New') {
                this.processNewServiceOverrideSave();
            } else if (this.action === 'Update') {
                this.processServiceOverrideUpdate();
            }
        }

        processServiceOverrideUpdate = () => {
            this.isLoading = true;
            const shouldAddOverride = this.shouldAddOverride();

            if (shouldAddOverride) {
                const servicePeriodOverrides = this.getUniqueOverrides(this.newServicePeriodOverride());
                this.createServicePeriodOverrides(servicePeriodOverrides);
            } else {
                const servicePeriodOverrides = this.updateServicePeriodOverride();
                this.bulkAccountingService.updateServicePeriodOverrides(servicePeriodOverrides)
                    .then(this.handleSuccess)
                    .catch(this.handleError)
                    .finally(() => this.isLoading = false);
            }
        }

        processNewServiceOverrideSave = () => {
            this.isLoading = true;
            const servicePeriodOverrides = this.getUniqueOverrides(this.newServicePeriodOverride());
            this.createServicePeriodOverrides(servicePeriodOverrides);
        }

        shouldAddOverride = () => {
            return this.selectedGrantIds.some(override => !override.overrideId)
                && this.newServicePeriod.asOfDate != null &&
                ((this.newServicePeriod.recognizeUnamortizedExpenseStraightline || this.newServicePeriod.servicePeriodBeginDate)) &&
                this.newServicePeriod.servicePeriodEndDate != null &&
                (!this.isPerformanceEnabled || this.newServicePeriod.vestingDate != null);
        }

        newServicePeriodOverride = () => {
            return this.selectedGrantIds.map(g => ({
                optionId: g.optionId,
                awardId: g.awardId,
                asOfDate: this.newServicePeriod.asOfDate,
                beginDate: this.newServicePeriod.recognizeUnamortizedExpenseStraightline ? this.newServicePeriod.asOfDate : this.newServicePeriod.servicePeriodBeginDate,
                endDate: this.newServicePeriod.servicePeriodEndDate,
                ...(!this.isPerformanceEnabled && { unamortizedExpense: this.newServicePeriod.recognizeUnamortizedExpenseStraightline }),
                ...(this.isPerformanceEnabled && { vestingDate: this.newServicePeriod.vestingDate })
            }));
        }

        updateServicePeriodOverride = () => {
            return this.selectedGrantIds.map(selectedGrant => ({
                optionId: selectedGrant.optionId,
                awardId: selectedGrant.awardId,
                asOfDate: this.newServicePeriod.asOfDate ?? selectedGrant.asOfDate,
                beginDate: this.getBeginDate(selectedGrant),
                endDate: this.newServicePeriod.servicePeriodEndDate ?? selectedGrant.endDate,
                ...(!this.isPerformanceEnabled && {
                    unamortizedExpense: this.newServicePeriod.recognizeUnamortizedExpenseStraightline
                        ?? selectedGrant.unamortizedExpense
                }),
                ...(this.isPerformanceEnabled && { vestingDate: this.newServicePeriod.vestingDate ?? selectedGrant.vestingDate }),
                overrideId : selectedGrant.overrideId
            })).filter(g => g.overrideId != null);
        }

        private getBeginDate(selectedGrant: any): Date | null {
            let beginDate : Date | null;

            if (this.newServicePeriod.recognizeUnamortizedExpenseStraightline) {
                beginDate = this.newServicePeriod.asOfDate ?? selectedGrant.beginDate;
            }
            else {
                beginDate = this.newServicePeriod.servicePeriodBeginDate ?? selectedGrant.beginDate;
            }

            return beginDate;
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

        createServicePeriodOverrides = (servicePeriodOverrides) => {
            this.bulkAccountingService.createServicePeriodOverrides(servicePeriodOverrides)
                .then(this.handleSuccess)
                .catch(this.handleError)
                .finally(() => this.isLoading = false);
        }

        handleSuccess = (res) => {
            if (res.successful) {
                this.newServicePeriod = this.getNewServicePeriod();
                this.$uibModalInstance.close('saved');
            }
        }

        handleError = (ex) => {
            const errors = ex.data.errors.filter((item, index) => ex.data.errors.indexOf(item) === index).join('|');
            this.$uibModalInstance.close(errors);
        } 

        isFormValid = function () {
            if (this.action === "Update") {
                this.pageName = "Service Period Overrides (Update)";

                const hasValidDates = this.isPerformanceEnabled
                    ? this.newServicePeriod.servicePeriodBeginDate != null || this.newServicePeriod.servicePeriodEndDate != null || this.newServicePeriod.asOfDate != null || this.newServicePeriod.vestingDate != null
                    : this.newServicePeriod.servicePeriodBeginDate != null || this.newServicePeriod.servicePeriodEndDate != null || this.newServicePeriod.asOfDate != null;

                this.FormValid = hasValidDates;
            }

            else if (this.action === "New") {
                this.pageName = "Service Period Overrides (Add New)";

                const hasValidDates = this.newServicePeriod.recognizeUnamortizedExpenseStraightline
                    ? this.newServicePeriod.asOfDate != null && this.newServicePeriod.servicePeriodEndDate != null
                    : this.newServicePeriod.asOfDate != null && this.newServicePeriod.servicePeriodBeginDate != null && this.newServicePeriod.servicePeriodEndDate != null;

                this.FormValid = hasValidDates && (!this.isPerformanceEnabled || this.newServicePeriod.vestingDate != null);
            }
        };

    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("servicePeriodOverrideUpdateController", ServicePeriodOverrideUpdateController);
}