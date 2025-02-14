namespace settings.bulkAccountingUpdate {

    class CancellationExpenseTreatmentUpdateController {
        public static readonly $inject = ["$uibModalInstance", "$sessionStorage", "selectedGrants"];
        private readonly storage: ngStorage.StorageService;
        isLoading: boolean = false;

        public newCancellationExpenseTreatment: ICancellationExpenseTreatment = {
            expenseTreatment: null,
            awardIds: [],
            optionIds: [],
        };

        ExpenseTreatments = Object.keys(settings.plans.CancellationExpenseTreatment)
            .filter(key => !isNaN(Number(key)))
            .map(key => ({ name: settings.plans.CancellationExpenseTreatment[key], id: Number(key) }));

        constructor(
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly selectedGrants: any,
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
