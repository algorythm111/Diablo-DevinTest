namespace settings.bulkAccountingUpdate {

    class CancellationExpenseTreatmentUpdateController {
        public static readonly $inject = ["$uibModalInstance", "bulkAccountingService", "$sessionStorage", "selectedGrants", "uiAlertsService", "$scope", "action"];
        private readonly storage: ngStorage.StorageService;
        isLoading: boolean = false;

        public newCancellationExpenseTreatment: ICancellationExpenseTreatment = {
            expenseTreatment: null,
            awardIds: [],
            optionIds: [],
        };

        expenseTreatments = Object.keys(ExpenseTreatment)
            .filter(key => !isNaN(Number(key)))
            .map(key => ({ name: ExpenseTreatment[key], id: Number(key) }));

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
            this.newCancellationExpenseTreatment.awardIds = selectedGrants.map(s => s.awardId);
            this.newCancellationExpenseTreatment.optionIds = selectedGrants.map(s => s.optionId);
        }

        public cancel(): void {
            this.$uibModalInstance.dismiss();
        }

        public saveAndClose(): void {
            if (this.newCancellationExpenseTreatment.expenseTreatment) {
                this.$uibModalInstance.close(this.newCancellationExpenseTreatment);
            }
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("CancellationExpenseTreatmentUpdateController", CancellationExpenseTreatmentUpdateController);
}
