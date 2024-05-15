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
            console.log("before add", this.categories?.filter(r =>
                !this.attributes?.some(cat => cat.participantAttributeId === r.id)
            ));
            participantAttribute.categoryDetails = this.categories?.filter(r =>
                !this.attributes?.some(cat => cat.participantAttributeId === r.id )
            );
            console.log("after add", participantAttribute);
            if (this.attributes === undefined)
                this.attributes = [];
            this.attributes.push(participantAttribute);
            console.log("vaish add->", this.attributes)
        };

        private handleCategorySelect(i, paID) {
            let x = this.attributes[i];
            if (paID) {
                //x.participantAttributeId = paID;
                console.log(i, paID)

                let paDropdownValues = this.retirementEligibilitySvc.getSelectedCategoryValues(paID);
                paDropdownValues.then(result1 => {
                    x.participantAttributeDropdownValues = result1.map(x => x.participantAttributeValue);
                    let data = result1.map(x => x.participantAttributeValue);
                    console.log("yyy",data);
                }).catch((err) => {
                    console.log(err);
                });

                this.attributes.forEach(
                    (each) => {
                        console.log("cat", this.retirementEligibilitySvc.categories?.filter(r =>
                            !this.attributes?.some(cat => cat.participantAttributeId === r.id && cat.participantAttributeId !== each.participantAttributeId)
                        ))
                        each.categoryDetails = this.retirementEligibilitySvc.categories?.filter(r =>
                            !this.attributes?.some(cat => cat.participantAttributeId === r.id && cat.participantAttributeId !== each.participantAttributeId)
                        );
                    });
            }
            console.log("vaish add handleCategorySelect->", this.attributes)

        }

        private handleCategoryValuesSelected(i) {
            console.log("vaish add handleCategoryValuesSelected -> ", i, this.attributes)
        }

        private deleteRow(i) {
            this.attributes.splice(i, 1);
        };

        private saveAndClose() {
            console.log("vaish save and close->", this.attributes, this.retirementEligibilitySvc.isCreatingNew, this.retirementEligibilitySvc.participantAttributesCopy)
            let partAttrJSONPayload = [];
            if (this.retirementEligibilitySvc.isCreatingNew) {
                this.attributes.forEach((eachAttr) => {
                    let payload = { id: 0, values: [] };
                    payload.id = eachAttr.participantAttributeId;
                    payload.values = eachAttr.participantAttributeValues;
                    partAttrJSONPayload.push(payload);
                });
            } else {
                this.attributes.forEach(updatedItem => {
                    // Find the corresponding item in the existing data (x)
                    const existingItem = this.retirementEligibilitySvc.participantAttributesCopy.find(item => item.participantAttributeId === updatedItem.participantAttributeId);

                    // If the corresponding item exists
                    if (existingItem) {
                        // Filter out the values that are not in the existing data (x)
                        const updatedValues = updatedItem.participantAttributeValues.filter(value => !existingItem.participantAttributeValues.includes(value));

                        // Add the updated values to the result array (z)
                        if (updatedValues.length > 0) {
                            partAttrJSONPayload.push({ id: updatedItem.participantAttributeId, values: updatedValues });
                        }
                    } else {
                        // If the corresponding item does not exist in the existing data (x),
                        // add the entire updated item to the result array (z)
                        partAttrJSONPayload.push({ id: updatedItem.participantAttributeId, values: updatedItem.participantAttributeValues });
                    }
                });
            }
            console.log("post json payload", partAttrJSONPayload)
            this.$uibModalInstance.close({ attributes: this.attributes, updatedSuccessful: true });
        }

        private cancel() {
            console.log("vaish cancel->", this.attributes, this.retirementEligibilitySvc.isCreatingNew)
            this.$uibModalInstance.dismiss('cancel');
        }
    }

    angular.module("settings.util")
        .controller("settingsUtilParticpantAttributeController", ParticpantAttributeController);
}
