namespace admin.participants {
    class ParticipantBeneficiaryController implements ng.IController {

        static readonly $inject = [
            "$scope",
            "$confirm",
            "participantSvc",
            "validationService",
            "uiAlertsService"
        ];

        constructor(
            private readonly $scope,
            private readonly $confirm: IConfirmFactory,
            public readonly participantSvc,
            private readonly validationService: ValidationService,
            private readonly uiAlertsService: uic.UiAlertsService,
        ) {
            this.participantSvc.validationContext.activeForm = 'Beneficiary';

            // validation
            this.$scope.$watch('beneficiariesForm.$valid', (value) => {
                if (!angular.isUndefined(value)) {
                    this.participantSvc.validationContext.beneficiariesForm = value;

                    //Force the field validation
                    if (this.participantSvc.validationContext.persistTabErrors) {
                        this.validationService.setFormDirty(this.$scope.beneficiariesForm);
                    }
                }
            });

            this.$scope.$on("manualValidation", (event, data) => {
                this.validationService.setFormDirty($scope.beneficiariesForm);
            });
        }
    }

    angular.module("admin.participants")
        .controller("adminParticipantBeneficiaryController", ParticipantBeneficiaryController);
}