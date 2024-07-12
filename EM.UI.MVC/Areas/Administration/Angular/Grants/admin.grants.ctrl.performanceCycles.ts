(() => {
    class AdminGrantsPerformanceCyclesController {
        private vestingSegments = null;

        static readonly $inject = [
            "grantService",
            "grantValidationService",
            "$scope",
            "validationService",
            "$timeout",
            "grantGateway",
            "$localStorage",
            "$uibModal",
        ];

        constructor(
            public readonly grantService: GrantService, // used in html template!
            private readonly valSvc: GrantValidationService,
            private readonly $scope,
            private readonly validationService: ValidationService,
            private readonly $timeout: ng.ITimeoutService,
            private readonly grantGateway,
            private readonly $localStorage: LocalStorageService,
            private readonly $uibModal: ng.ui.bootstrap.IModalService,
        ) {
            // validation
            this.$scope.$watch('newGrantDetailsForm.$valid', (value) => {

                if (angular.isDefined(value)) {
                    this.valSvc.validationContext.newGrantDetailsForm = value;

                    //Force the field validation
                    if (this.valSvc.validationContext.persistTabErrors) {
                        validationService.setFormDirty($scope.newGrantDetailsForm);
                    }
                }
            });

            this.$scope.$on("manualValidation", () => {
                validationService.setFormDirty($scope.newGrantDetailsForm);
            });
        }

        public getSelectedVestingSegments() {
            if (this.vestingSegments == null)
                this.vestingSegments = this.grantService.awardOptions.vestingTemplates.find(x => x.id == this.grantService.grant.vestingTemplateId).vestingTemplateSegments;
            return this.vestingSegments;
           
        }
    }

    angular.module('admin.grants').controller('adminGrantsPerformanceCyclesController', AdminGrantsPerformanceCyclesController);
})();