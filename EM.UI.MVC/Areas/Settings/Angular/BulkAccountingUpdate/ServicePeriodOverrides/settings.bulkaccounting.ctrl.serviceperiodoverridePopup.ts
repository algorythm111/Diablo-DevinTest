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
        isNew: boolean = false;
        asOfDateGreaterThanVestingDate: string = '';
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
            this.isNew = this.action === "New";
            this.asOfDateGreaterThanVestingDate = this.isPerformanceEnabled ? 'AS OF DATE cannot be greater than VESTING DATE' : '';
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
            const servicePeriodOverrides = this.updateServicePeriodOverride();
            this.bulkAccountingService.updateServicePeriodOverrides(servicePeriodOverrides)
                .then(updateServicePeriodOverride => this.handleSuccess(updateServicePeriodOverride, "updated"))
                .catch(this.handleError)
                .finally(() => this.isLoading = false);
        }

        processNewServiceOverrideSave = () => {
            this.isLoading = true;
            const servicePeriodOverrides = this.getUniqueOverrides(this.newServicePeriodOverride());
            this.createServicePeriodOverrides(servicePeriodOverrides);
        }

        newServicePeriodOverride = () => {
            return this.selectedGrantIds.map(g => ({
                optionId: g.optionId,
                awardId: g.awardId,
                awardType: g.awardId != null ? "R" : "O",
                asOfDate: this.newServicePeriod.asOfDate,
                beginDate: !this.newServicePeriod.recognizeUnamortizedExpenseStraightline || this.isPerformanceEnabled ? this.newServicePeriod.servicePeriodBeginDate : null,
                endDate: this.newServicePeriod.servicePeriodEndDate,
                isPerformanceHybridModel: this.isPerformanceEnabled,
                ...(!this.isPerformanceEnabled && { unamortizedExpense: this.newServicePeriod.recognizeUnamortizedExpenseStraightline }),
                ...(this.isPerformanceEnabled && { vestingDate: this.newServicePeriod.vestingDate })
            }));
        }

        updateServicePeriodOverride = () => {
            return this.selectedGrantIds.map(selectedGrant => ({
                optionId: selectedGrant.optionId,
                awardId: selectedGrant.awardId,
                awardType: selectedGrant.awardId != null ? "R" : "O",
                beginDate: !this.newServicePeriod.recognizeUnamortizedExpenseStraightline || this.isPerformanceEnabled ? (this.newServicePeriod.servicePeriodBeginDate ?? selectedGrant.beginDate) : null,
                endDate: this.newServicePeriod.servicePeriodEndDate ?? selectedGrant.endDate,
                ...(!this.isPerformanceEnabled && {
                    unamortizedExpense: this.newServicePeriod.recognizeUnamortizedExpenseStraightline
                        ?? selectedGrant.unamortizedExpense
                }),
                isPerformanceHybridModel: this.isPerformanceEnabled,
                overrideId: selectedGrant.overrideId
            })).filter(g => g.overrideId != null);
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
                .then(createServicePeriodOverride => this.handleSuccess(createServicePeriodOverride,"added"))
                .catch(this.handleError)
                .finally(() => this.isLoading = false);
        }

        handleSuccess = (res, message) => {
            if (res.successful) {
                this.newServicePeriod = this.getNewServicePeriod();
                this.$uibModalInstance.close(message);
            }
        }

        handleError = (ex) => {
            const errors = ex.data.errors.filter((item, index) => ex.data.errors.indexOf(item) === index).join('|');
            this.$uibModalInstance.close(errors);
        }

        isFormValid = function () {
            if (this.action === "Update") {
                this.pageName = "Service Period Overrides (Update)";
                this.FormValid = this.isUpdateFormValid();
            } else if (this.action === "New") {
                this.pageName = "Service Period Overrides (Add New)";
                this.FormValid = this.isNewFormValid();
            }
        };

        isUpdateFormValid = function () {
            const newServicePeriod = this.newServicePeriod;

            const hasAnyDate =
                newServicePeriod.asOfDate != null || newServicePeriod.vestingDate != null ||
                newServicePeriod.servicePeriodBeginDate != null || newServicePeriod.servicePeriodEndDate != null;

            const isRangeValid = newServicePeriod.servicePeriodBeginDate != null && newServicePeriod.servicePeriodEndDate != null
                ? newServicePeriod.servicePeriodBeginDate <= newServicePeriod.servicePeriodEndDate
                : true;

            return hasAnyDate && isRangeValid;
        };

        isNewFormValid = function () {
            const newServicePeriod = this.newServicePeriod;

            const hasValidDates = newServicePeriod.recognizeUnamortizedExpenseStraightline
                ? newServicePeriod.asOfDate != null && newServicePeriod.servicePeriodEndDate != null
                : newServicePeriod.asOfDate != null && newServicePeriod.servicePeriodBeginDate != null && newServicePeriod.servicePeriodEndDate != null;

            if (!hasValidDates) return false;

            if (newServicePeriod.vestingDate != null && newServicePeriod.asOfDate > newServicePeriod.vestingDate) {
                return false;
            }

            if (!newServicePeriod.recognizeUnamortizedExpenseStraightline &&
                newServicePeriod.servicePeriodBeginDate > newServicePeriod.servicePeriodEndDate) {
                return false;
            }

            return true;
        };


    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("servicePeriodOverrideUpdateController", ServicePeriodOverrideUpdateController);
}