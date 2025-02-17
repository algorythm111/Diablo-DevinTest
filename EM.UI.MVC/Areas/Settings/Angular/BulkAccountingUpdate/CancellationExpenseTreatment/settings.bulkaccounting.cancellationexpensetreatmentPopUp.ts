namespace settings.bulkAccountingUpdate {

    class CancellationExpenseTreatmentUpdateController {
        public static readonly $inject = ["$uibModalInstance", "$sessionStorage", "selectedGrants", "bulkAccountingService","uiAlertsService"];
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
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly uiAlertsService: uic.UiAlertsService,
        ) {
            this.newCancellationExpenseTreatment.awardIds = selectedGrants.map(s => s.awardId);
            this.newCancellationExpenseTreatment.optionIds = selectedGrants.map(s => s.optionId);
        }

        public cancel(): void {
            this.$uibModalInstance.dismiss();
        }

        public saveAndClose(): void {
            if (this.newCancellationExpenseTreatment.expenseTreatment) {
                this.isLoading = true;
                this.bulkAccountingService.UpdateCancellationExpenseTreatment(this.newCancellationExpenseTreatment)
                    .then((updatedData) => {
                        this.$uibModalInstance.close(updatedData);
                        this.uiAlertsService.success("Cancellation Expense Treatment Updated Successfully");
                    })
                    .catch((ex) => {
                        this.$uibModalInstance.close((ex.data.errors.filter((item, index) => ex.data.errors.indexOf(item) === index)).join('|'));
                    }).finally(() => {
                        this.isLoading = false;
                    });
            }
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("CancellationExpenseTreatmentUpdateController", CancellationExpenseTreatmentUpdateController);
}
