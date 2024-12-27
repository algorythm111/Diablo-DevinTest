(() => {
    class AdminGrantsPerfCycleSegmentDetailsController implements ng.IController {
        public pcs: any;
        public alerts: any[] = [];
        public validationContext: any = {
            updatePerformanceCycleSegmentForm: true
        };

        static readonly $inject = ["perfCycleSegment", "validationService", "$uibModalInstance", "modalAlertService", "$scope", "grantService"];

        constructor(
            private readonly perfCycleSegment,
            private readonly validationService,
            private readonly $uibModalInstance,
            private readonly modalAlertService,
            private readonly $scope,
            private readonly grantService
        ) {
            this.pcs = angular.copy(perfCycleSegment);
            this.pcs.vestDate = new Date(this.pcs.vestDate);
            if (this.pcs.accountingEffectiveDate) {
                this.pcs.accountingEffectiveDate = new Date(this.pcs.accountingEffectiveDate);
            }

            $scope.$watch('updatePerformanceCycleSegmentForm.$valid', (value) => {
                if (!angular.isUndefined(value)) {
                    this.validationContext.updatePerformanceCycleSegmentForm = value;
                }
            });

            $scope.$on("updatePerformanceCycleSegmentForm", (event, data) => {
                this.validationService.setFormDirty($scope.updatePerformanceCycleSegmentForm);
            });
        }

        public saveAndClose() {
            let alert = {};
            this.modalAlertService.clearAlerts();

            if (this.pcs.accountingEffectiveDate && this.pcs.vestDate > this.pcs.accountingEffectiveDate) {
                alert = {
                    type: 'danger',
                    message: 'Accounting Effective Date should be greater than or equal to Vest Date. The Vest Date is ' + this.pcs.vestDate.toLocaleDateString() + '.'
                };
                this.modalAlertService.addNewAlert(alert);
                return;
            }

            const isValid = this.validationContext.updatePerformanceCycleSegmentForm;
            if (isValid) {
                this.$uibModalInstance.close(this.pcs);
            } else {
                alert = {
                    type: 'danger',
                    message: 'Please fix all the issues before updating Performance Cycle Segment.'
                };
                this.modalAlertService.addNewAlert(alert);
                this.$scope.$broadcast("updatePerformanceCycleSegmentForm", true);
            }
        }

        public cancel() {
            this.modalAlertService.clearAlerts();
            this.$uibModalInstance.dismiss('cancel');
        }
    }
   
    // this is the modal detail controller for performance cycle segment detail
    angular.module("admin.grants").controller("adminGrantsPerfCycleSegmentDetailsController", AdminGrantsPerfCycleSegmentDetailsController);
})();