(() => {

    class AdminCreateGrantsCancellationsController implements ng.IController {
        public cancellation: any;
        public baseType: string;
        public awardId: number;
        public valSvc: any;
        public alerts: any[];
        public validationContext: any;
        public loadingShareBalance: any;

        static readonly $inject = ['$uibModalInstance', 'grantService', 'cancellationInfo', 'modalAlertService', 'validationService', '$scope', '$timeout'];

        constructor(
            private readonly $uibModalInstance: any,
            private readonly grantService: any,
            private readonly cancellationInfo: any,
            private readonly modalAlertService: any,
            private readonly validationService: any,
            private readonly $scope: any,
            private readonly $timeout: ng.ITimeoutService
        ) {
            this.cancellation = {};
            this.grantService = grantService;
            this.baseType = cancellationInfo.baseType;
            this.awardId = cancellationInfo.id;
            this.valSvc = validationService;
            this.alerts = [];

            this.validationContext = {
                createNewCancellation: true
            };

            if (this.baseType === 'option') {
                this.cancellation.availableSharesToCancel = this.grantService.grant.shareBalance;
                this.cancellation.sharesCancelled = this.grantService.grant.shareBalance;
            } else {
                this.cancellation.availableSharesToCancel = 0;
            }

            $scope.$watch('createNewCancellation.$valid', (value) => {
                if (!angular.isUndefined(value)) {
                    this.validationContext.createNewCancellation = value;
                }
            });

            $scope.$on("createNewCancellationValidation", () => {
                this.valSvc.setFormDirty($scope.createNewCancellation);
            });
        }

        getSharesForCancellation() {
            if (this.baseType !== 'option') {
                this.$timeout(() => {
                    if (this.cancellation.cancellationDate) {
                        this.loadingShareBalance = true;
                        const availableSharesToCancel = this.grantService.getAvailableSharesToCancelForAwards(this.awardId, this.cancellation.cancellationDate);
                        availableSharesToCancel.then((result: any) => {
                            this.cancellation.availableSharesToCancel = result.value;
                        });
                        availableSharesToCancel.finally(() => {
                            this.loadingShareBalance = false;
                        });
                    }
                });
            }
        }

        saveAndClose() {
            const isValid = this.validationContext.createNewCancellation;
            if (isValid) {
                this.$uibModalInstance.close(this.cancellation);
            } else {
                this.modalAlertService.clearAlerts();
                const alert = {
                    type: 'danger',
                    message: 'Please fix all the issues before the cancellation.'
                };
                this.modalAlertService.addNewAlert(alert);
                this.$scope.$broadcast("createNewCancellationValidation", true);
            }
        }

        cancel() {
            this.modalAlertService.clearAlerts();
            this.$uibModalInstance.dismiss('cancel');
        }
    }

    angular.module('admin.grants').controller('adminCreateGrantsCancellationsController', AdminCreateGrantsCancellationsController);
})();