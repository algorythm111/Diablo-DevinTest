(() => {
    class AdminGrantsUpdateCancellationDetailsController implements ng.IController {
        public constants: any;
        public cancellationInfo: any;
        public valSvc: any;
        public alerts: any[];
        public validationContext: { updateCancellationDetailForm: boolean };

        static readonly $inject = ["cancellationInfo", "validationService", "$uibModalInstance", "modalAlertService", "$scope", 'grantConstants'];

        constructor(
            cancellationInfo: any,
            private readonly validationService: any,
            private readonly $uibModalInstance: any,
            private readonly modalAlertService: any,
            private readonly $scope: any,
            private readonly grantConstants: any
        ) {
            this.constants = grantConstants;
            this.cancellationInfo = cancellationInfo;
            this.valSvc = validationService;
            this.alerts = [];

            this.validationContext = {
                updateCancellationDetailForm: true
            };

            this.$scope.$watch('updateCancellationDetailForm.$valid', (value: any) => {
                if (!angular.isUndefined(value)) {
                    this.validationContext.updateCancellationDetailForm = value;
                }
            });

            this.$scope.$on("updateCancellationDetailFormValidation", (event: any, data: any) => {
                this.valSvc.setFormDirty(this.$scope.updateCancellationDetailForm);
            });
        }

        saveAndClose() {
            if (this.cancellationInfo.cancellationDetail.cancellationDate > this.cancellationInfo.cancellationDetail.effectiveDate) {
                this.modalAlertService.clearAndError('Cancellation', 'Effective date should be greater than or equal to Cancellation date.');
                return;
            }

            const isValid = this.validationContext.updateCancellationDetailForm;
            if (isValid) {
                this.$uibModalInstance.close(this.cancellationInfo);
            } else {
                this.modalAlertService.clearAlerts();
                const alert = {
                    type: 'danger',
                    message: 'Please fix all of the issues before updating Cancellation Details.'
                };
                this.modalAlertService.addNewAlert(alert);
                this.$scope.$broadcast("updateCancellationDetailFormValidation", true);
            }
        }

        cancel() {
            this.modalAlertService.clearAlerts();
            this.$uibModalInstance.dismiss('cancel');
        }
    }

    angular.module("admin.grants").controller("adminGrantsUpdateCancellationDetailsController", AdminGrantsUpdateCancellationDetailsController);
})();