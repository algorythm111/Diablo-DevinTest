namespace admin.participants {
    class ParticipantBeneficiariesController implements ng.IController {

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
            this.participantSvc.validationContext.activeForm = 'Beneficiaries';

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

        public deleteContact(item: EquityHolderBeneficiary) {
            this.$confirm({ text: "This cannot be reversed. Continue?" }, { size: "sm" }).then(() => {
                this.participantSvc.isInitialized.initialized = false;
                this.participantSvc.deleteContact(item.companyContactId)
                    .then((result: ISaveResult) => {
                        if (!result.successful) throw result;
                        const index = this.participantSvc.equityHolder.beneficiaries
                            .findIndex((b: EquityHolderBeneficiary) => b.companyContactId == item.companyContactId
                                && b.lookupId == item.lookupId);
                        if (index > -1) {
                            this.participantSvc.equityHolder.beneficiaries.splice(index, 1);
                            this.participantSvc.initializeEquityHolderBeneficiaries();
                        }
                    })
                    .catch(e => this.uiAlertsService.danger('Error deleting contact.'))
                    .finally(() => {
                        this.participantSvc.isInitialized.initialized = true;
                    });
            });
        }
    }

    angular.module("admin.participants")
        .controller("adminParticipantBeneficiariesController", ParticipantBeneficiariesController);
}