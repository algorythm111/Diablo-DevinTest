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
        selectedGrants: any[];// This will hold the selected grants
        public newServicePeriod = this.getNewServicePeriod(); // This will hold the form data
        addNewServicePeriodForm: any; // This will hold the form reference
        FormValid: boolean = false;
        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly $scope,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
           private readonly selectedRows: any[],
            private readonly action: string,

        ) {
            this.addNewServicePeriodForm = this.$scope.addNewServicePeriodForm as IFormController;
            this.storage = $sessionStorage;
            this.selectedGrants = selectedRows;
            this.isFormValid()
            this.$scope.$watch('ctrl.newServicePeriod', (newValue, oldValue) => {
                this.isFormValid();
            }, true);
        }
        pageName = "Service Period Overrides";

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

        isFormValid = function () {
            if (this.action == "Update") {
                if (this.newServicePeriod.asOfDate || this.newServicePeriod.servicePeriodBeginDate || this.newServicePeriod.servicePeriodEndDate) {
                    this.FormValid = true;
                } else {
                    this.FormValid = false;
                }
            }
            else if (this.action == "New") {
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