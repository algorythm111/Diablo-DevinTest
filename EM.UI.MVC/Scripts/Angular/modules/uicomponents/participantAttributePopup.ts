namespace uic {
    class ParticpantAttributeControllerDir implements ng.IController {

        public static readonly $inject = [
            "$scope",
            "$uibModalInstance",
            '$localStorage',
            'attributeslist', 'participantAttrPopUpEditMode', 'categories', 'isCreatingNew', 'participantAttributesCopy', 'getselectedcategoryvalues'
        ];

        isLoading: boolean = false;
        isCurrentProfileReadOnly: boolean;
        attributes: any[];

        constructor(
            private $scope: ng.IScope,
            private $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private $localStorage: LocalStorageService,
            private attributeslist,
            private participantAttrPopUpEditMode,
            private categories,
            private isCreatingNew,
            private participantAttributesCopy,
            private getselectedcategoryvalues
        ) {
            this.attributes = JSON.parse(JSON.stringify(attributeslist));
            this.isLoading = false;
            if (this.participantAttrPopUpEditMode && this.attributes?.length === 0) { this.add(); }
            this.isCurrentProfileReadOnly = this.localStorage.securityLevel === 1;
        }

        get localStorage() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        private add = () => {
            let participantAttribute: any = {};
            participantAttribute.categoryDetails = this.categories?.filter(r =>
                !this.attributes?.some(cat => cat.participantAttributeId === r.id)
            );
            if (this.attributes === undefined)
                this.attributes = [];
            this.attributes.push(participantAttribute);
        };

        private handleCategorySelect = (index, participantAttributeID) => {
            let selectedPA = this.attributes[index];
            let selectedCat = this.categories.find(cat => cat.id === participantAttributeID);
            if (participantAttributeID && selectedCat.name !== selectedPA.participantAttributeName) {
                this.isLoading = true;
                selectedPA.participantAttributeName = selectedCat.name;
                if (selectedPA.participantAttributeValues !== undefined) { selectedPA.participantAttributeValues = [] };
                let paDropdownValues = this.getselectedcategoryvalues({ id: participantAttributeID });
                paDropdownValues.then(eachItem => {
                    let allDropdownValuesFromAPI = [];
                    eachItem.map(eachval =>
                        allDropdownValuesFromAPI.push({
                            participantAttributeValue: eachval.participantAttributeValue,
                            disabled: false
                        })
                    );

                    selectedPA.participantAttributeDropdownValues = allDropdownValuesFromAPI;
                }).catch((err) => {
                    console.log(err);
                }).finally(() => this.isLoading = false);

                this.attributes.forEach(
                    (each) => {
                        each.categoryDetails = this.categories?.filter(r =>
                            !this.attributes?.some(cat => cat.participantAttributeId === r.id && cat.participantAttributeId !== each.participantAttributeId)
                        );
                    });
            }

        }

        private deleteRow = (i) => {
            this.attributes.splice(i, 1);
            this.attributes.forEach(
                (each) => {
                    each.categoryDetails = this.categories?.filter(r =>
                        !this.attributes?.some(cat => cat.participantAttributeId === r.id && cat.participantAttributeId !== each.participantAttributeId)
                    );
                });
        };

        private saveAndClose = () => {
            let partAttrJSONPayload = [];

            this.attributes = this.attributes.filter((eachAttr) =>
                eachAttr.participantAttributeId !== undefined
                && eachAttr.participantAttributeValues !== undefined
                && eachAttr.participantAttributeValues?.length > 0
            );
            if (this.isCreatingNew) {
                partAttrJSONPayload = this.saveNewRulePADetails();
            }
            else {
                partAttrJSONPayload = this.saveExistingRulePADetails();
            }
            this.$uibModalInstance.close({ partAttrJSONPayload: partAttrJSONPayload, participantAttributes: this.attributes });
        }

        private saveNewRulePADetails = () => {
            let partAttrJSONPayload = [];
            this.attributes.forEach((eachAttr) => {
                let payload = { participantAttributeId: 0, participantAttributeValues: [] };
                payload.participantAttributeId = eachAttr.participantAttributeId;
                payload.participantAttributeValues = eachAttr.participantAttributeValues.map(eachval => eachval.participantAttributeValue);
                partAttrJSONPayload.push(payload);
            });
            return partAttrJSONPayload;
        }

        private saveExistingRulePADetails = () => {
            let partAttrJSONPayload = [];
            let deletedAttr = [];
            this.attributes.forEach((eachItem, index) => {
                const existingItem = this.participantAttributesCopy.find(item =>
                    item.participantAttributeId === eachItem.participantAttributeId);

                if (existingItem) {
                    const updatedValues = eachItem.participantAttributeValues.filter(value =>
                        !existingItem.participantAttributeValues.some(existingVal =>
                            existingVal.participantAttributeValue === value.participantAttributeValue));
                    let disabledValues = eachItem.participantAttributeValues.filter(value => value.disabled);

                    if (updatedValues.length > 0 || disabledValues?.length > 0 || (eachItem.participantAttributeValues.length !==
                        existingItem.participantAttributeValues.length)) {
                        partAttrJSONPayload.push({
                            participantAttributeId: eachItem.participantAttributeId,
                            participantAttributeValues: eachItem.participantAttributeValues.filter(eachval =>
                                !eachval.disabled).map(item => item.participantAttributeValue)
                        });
                    }
                    if (disabledValues.length === eachItem.participantAttributeValues.length) {
                        deletedAttr.push(index);
                    }
                } else {
                    partAttrJSONPayload.push({
                        participantAttributeId: eachItem.participantAttributeId,
                        participantAttributeValues: eachItem.participantAttributeValues.filter(eachval =>
                            !eachval.disabled).map(item => item.participantAttributeValue)
                    });
                }
                eachItem.participantAttributeValues = eachItem.participantAttributeValues.filter(value => !value.disabled);

            });
            this.participantAttributesCopy?.map(val => {
                if (this.attributes.find(item => item.participantAttributeId === val.participantAttributeId) === undefined) {
                    partAttrJSONPayload.push({ participantAttributeId: val.participantAttributeId, participantAttributeValues: [] });
                }
            });
            deletedAttr.sort();
            deletedAttr.forEach((x, i) => this.deleteRow(x - i))
            return partAttrJSONPayload;
        }

        private cancel = () => {
            this.$uibModalInstance.dismiss('cancel');
        }
    }

    angular.module("uic")
        .controller("settingsUtilParticpantAttributeControllerDir", ParticpantAttributeControllerDir);
}
