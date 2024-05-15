namespace settings.utilities {
    class ParticpantAttributeController implements ng.IController {

        public static readonly $inject = [
            "$scope",
            "$uibModalInstance",
            "retirementEligibilitySvc",
            "validationService"
        ];

        categories: ICategoryDetails[];
        values: string[];
        isLoading: boolean = false;
        attributes: IParticipantAttributes[]=[];
        alerts = [];
        participantAttrPopUpEditMode: boolean;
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
            this.participantAttrPopUpEditMode = this.retirementEligibilitySvc.participantAttrPopUpEditMode;
        }

        private add() {
            let participantAttribute: any = {};
            participantAttribute.categoryDetails = this.categories?.filter(r =>
                !this.attributes?.some(cat => cat.participantAttributeId === r.id )
            );
            if (this.attributes === undefined)
                this.attributes = [];
            this.attributes.push(participantAttribute);
        };

        private handleCategorySelect(i, paID) {
            let x = this.attributes[i];
            if (paID) {
                let selectedPA = this.retirementEligibilitySvc.categories.find(cat => cat.id === paID);
                x.participantAttributeName = selectedPA.name;
                let paDropdownValues = this.retirementEligibilitySvc.getSelectedCategoryValues(paID);
                paDropdownValues.then(result1 => {
                    x.participantAttributeDropdownValues = result1.map(x => x.participantAttributeValue);
                }).catch((err) => {
                    console.log(err);
                });

                this.attributes.forEach(
                    (each) => {
                        each.categoryDetails = this.retirementEligibilitySvc.categories?.filter(r =>
                            !this.attributes?.some(cat => cat.participantAttributeId === r.id && cat.participantAttributeId !== each.participantAttributeId)
                        );
                    });
            }
            console.log("vaish add handleCategorySelect->", this.attributes)

        }

        private deleteRow(i) {
            this.attributes.splice(i, 1);
            this.attributes.forEach(
                (each) => {
                    each.categoryDetails = this.retirementEligibilitySvc.categories?.filter(r =>
                        !this.attributes?.some(cat => cat.participantAttributeId === r.id && cat.participantAttributeId !== each.participantAttributeId)
                    );
                });
        };

        private saveAndClose() {
            let partAttrJSONPayload = [];
            if (this.retirementEligibilitySvc.isCreatingNew) {
                this.attributes.forEach((eachAttr) => {
                    let payload = { participantAttributeId: 0, participantAttributeValues: [] };
                    payload.participantAttributeId = eachAttr.participantAttributeId;
                    payload.participantAttributeValues = eachAttr.participantAttributeValues;
                    partAttrJSONPayload.push(payload);
                });
            } else {
                this.attributes.forEach(updatedItem => {
                    const existingItem = this.retirementEligibilitySvc.participantAttributesCopy.find(item => item.participantAttributeId === updatedItem.participantAttributeId);

                    if (existingItem) {
                        const updatedValues = updatedItem.participantAttributeValues.filter(value => !existingItem.participantAttributeValues.includes(value));

                        if (updatedValues.length > 0) {
                            partAttrJSONPayload.push({ participantAttributeId: updatedItem.participantAttributeId, participantAttributeValues: updatedValues });
                        }
                    } else {
                        partAttrJSONPayload.push({ participantAttributeId: updatedItem.participantAttributeId, participantAttributeValues: updatedItem.participantAttributeValues });
                    }
                });
            }
            this.retirementEligibilitySvc.partAttrJSONPayload = partAttrJSONPayload;
            this.retirementEligibilitySvc.attributesText = this.retirementEligibilitySvc.convertAttributeToText(this.attributes);
            this.$uibModalInstance.close({ attributes: this.attributes, updatedSuccessful: true });
        }

        private cancel() {
            this.attributes = this.retirementEligibilitySvc.participantAttributesCopy;
            this.retirementEligibilitySvc.attributesText = this.retirementEligibilitySvc.convertAttributeToText(this.attributes);
            this.$uibModalInstance.dismiss('cancel');
        }
    }

    angular.module("settings.util")
        .controller("settingsUtilParticpantAttributeController", ParticpantAttributeController);
}
