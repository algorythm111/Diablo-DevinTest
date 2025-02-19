namespace settings.bulkAccountingUpdate {
    class ServicePeriodOverrideUpdateController {

        public static readonly $inject = [
            "bulkAccountingService",
            "$sessionStorage",
            "$scope",
            "$uibModalInstance",
            "selectedRows",
            "action"
        ];

        private readonly storage: ngStorage.StorageService;
        selectedGrantIds: any[];// This will hold the selected grants
        private readonly pageName: string = '';
        public newServicePeriod = this.getNewServicePeriod(); // This will hold the form data
        addNewServicePeriodForm: any; // This will hold the form reference
        FormValid: boolean = false;
        isLoading: boolean = false;
        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly $scope,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly selectedRows: any[],
            private readonly action: string
        ) {
            this.addNewServicePeriodForm = this.$scope.addNewServicePeriodForm as IFormController;
            this.storage = $sessionStorage;
            this.selectedGrantIds = selectedRows;
            this.isFormValid()
            this.$scope.$watch('ctrl.newServicePeriod', (newValue, oldValue) => {
                this.isFormValid();
            }, true);
        }

        private getNewServicePeriod() {
            return {
                asOfDate: null as Date,
                recognizeUnamortizedExpenseStraightline: false,
                servicePeriodBeginDate: null,
                servicePeriodEndDate: null
            };
        }

        cancel = () => {
            this.$uibModalInstance.dismiss('cancel');
        }

        saveAndClose = () => {
            if (this.action == "New") {
                this.processNewServiceOverrideSave();   
            }
        }

        processNewServiceOverrideSave = () => {
            this.isLoading = true;
            let servicePeriodOverrides = [];
            for (let g of this.selectedGrantIds) {
                let servicePeriodOverride = {
                    optionId: g.optionId,
                    awardId: g.awardId,
                    asOfDate: this.newServicePeriod.asOfDate,
                    beginDate: this.newServicePeriod.recognizeUnamortizedExpenseStraightline ? this.newServicePeriod.asOfDate : this.newServicePeriod.servicePeriodBeginDate,
                    endDate: this.newServicePeriod.servicePeriodEndDate,
                    unamortizedExpense: this.newServicePeriod.recognizeUnamortizedExpenseStraightline
                };
                servicePeriodOverrides.push(servicePeriodOverride);
            }

            const seen = new Set();
            servicePeriodOverrides = servicePeriodOverrides.filter(o => {
                let grantId = o.optionId || o.awardId;
                let awardType = o.optionId ? 'O' : 'R';
                if (seen.has(grantId + awardType)) {
                    return false; // Skip if already seen
                }
                seen.add(grantId + awardType);
                return true;
            });

            this.createServicePeriodOverrides(servicePeriodOverrides);
            
        }

        createServicePeriodOverrides = (servicePeriodOverrides) => {
            this.bulkAccountingService.createServicePeriodOverrides(servicePeriodOverrides).then(res => {
                if (res.successful) {
                    this.newServicePeriod = this.getNewServicePeriod();
                    this.$uibModalInstance.close('saved');
                }
            }).catch((ex) => {
                this.$uibModalInstance.close((ex.data.errors.filter((item, index) => ex.data.errors.indexOf(item) === index)).join('|'));
            }).finally(() => {
                this.isLoading = false;
            });
        } 

        isFormValid = function () {
            if (this.action == "Update") {
                this.pageName = "Service Period Overrides (Update)";
                if (this.newServicePeriod.asOfDate || this.newServicePeriod.servicePeriodBeginDate || this.newServicePeriod.servicePeriodEndDate) {
                    this.FormValid = true;
                } else {
                    this.FormValid = false;
                }
            }
            else if (this.action == "New") {
                this.pageName = "Service Period Overrides (Add New)";
                if (this.newServicePeriod.asOfDate && (this.newServicePeriod.servicePeriodBeginDate || (this.newServicePeriod.recognizeUnamortizedExpenseStraightline == true)) && this.newServicePeriod.servicePeriodEndDate) {
                    this.FormValid = true;
                } else {
                    this.FormValid = false;
                }
            }
        };

    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("servicePeriodOverrideUpdateController", ServicePeriodOverrideUpdateController);
}