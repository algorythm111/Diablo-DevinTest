namespace settings.utilities {
    export class ParticpantAttributeController implements ng.IController {

        public static readonly $inject = [
            "$scope",
            "$uibModalInstance",
            "retirementEligibilitySvc",
            "validationService"
        ];
        categories: string[];
        values: string[];
        isLoading: boolean = false;
        attributes: IParticipantAttributes[];
        alerts = [];
        get currentScope() {
            return this.$scope as any;
        }
        constructor(
            private $scope: ng.IScope,
            private $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private retirementEligibilitySvc: utilities.RetirementEligibilityService,
            private validationService: ValidationService,
        ) {
            this.isLoading = false;
            this.categories = this.retirementEligibilitySvc.categories;
            this.attributes = this.retirementEligibilitySvc.participantAttributes;
        }
        private add() {
            let participantAttribute: any = {};
            participantAttribute.categories = this.categories;
            this.attributes.push(participantAttribute);
        };
        private deleteRow(i) {
            this.attributes.splice(i, 1);
        };
        private saveAndClose() {
            this.$uibModalInstance.close({ attributes: this.attributes, updatedSuccessful: true });
        }

        private cancel() {
            this.$uibModalInstance.dismiss('cancel');
        }
    }

    angular.module("settings.util")
        .controller("settingsUtilParticpantAttributeController", ParticpantAttributeController);
}
