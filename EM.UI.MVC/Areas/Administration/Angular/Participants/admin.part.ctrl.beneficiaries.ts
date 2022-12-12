namespace admin.participants {
    class ParticipantBeneficiariesController implements ng.IController {

        static readonly $inject = [
            "$scope",
            "$confirm",
            "participantSvc",
            "validationService",
            "uiAlertsService",
            "admin.documentmanagement.contactinfo.enumDetailLookup",
        ];

        constructor(
            private readonly $scope,
            private readonly $confirm: IConfirmFactory,
            public readonly participantSvc,
            private readonly validationService: ValidationService,
            private readonly uiAlertsService: uic.UiAlertsService,
            public readonly enumDetailLookup: admin.documentManagement.recipients.IEnumDetailsProvider,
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
            this.$confirm({ text: "Related company contact record will be deleted. This action cannot be reversed. Continue?" }, { size: "sm" }).then(() => {
                this.uiAlertsService.clearAlerts();
                this.participantSvc.isInitialized.initialized = false;
                this.participantSvc.deleteContact(item.contact.id)
                    .then((result: ISaveResult) => {
                        if (!result.successful) throw result;
                        const index = this.participantSvc.equityHolder.beneficiaries
                            .findIndex((b: EquityHolderBeneficiary) => b.contact?.id == item.contact.id
                                && b.lookup.id == item.lookup.id);
                        if (index > -1) {
                            this.participantSvc.equityHolder.beneficiaries.splice(index, 1);
                            this.participantSvc.initializeEquityHolderBeneficiaries();
                        }
                        this.uiAlertsService.success("Company contact deleted successfully.");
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

    angular.module("admin.participants")
        .filter("beneficiaryAuthFilter", () => {
            return (
                values: { [key: string]: IEnumDetail<admin.documentManagement.recipients.AuthenticationType> },
                benefitiary: EquityHolderBeneficiary) => {
                return _.values(values).filter(v => v.enum !== admin.documentManagement.recipients.AuthenticationType.Portal
                    && v.enum !== admin.documentManagement.recipients.AuthenticationType.None);
            };
        });
}