(function () {
    angular.module("uic")
        .controller("settingsUtilParticpantAttributeControllerDir", ParticpantAttributeControllerDir);

    ParticpantAttributeControllerDir.$inject = [
        "$scope",
        "$uibModalInstance",
        "validationService",
        '$localStorage',
        'attributeslist', 'participantAttrPopUpEditMode', 'categories', 'isCreatingNew', 'participantAttributesCopy','getselectedcategoryvalues',
        '$rootScope'
    ];

    function ParticpantAttributeControllerDir($scope, $uibModalInstance, validationService, $localStorage,
        attributeslist, participantAttrPopUpEditMode, categories, isCreatingNew, participantAttributesCopy, getselectedcategoryvalues,
        $rootScope) {

        this.isCurrentProfileReadOnly = $localStorage.userProfileLocal.securityLevel === 1;
        this.attributes = JSON.parse(JSON.stringify(attributeslist));
        this.participantAttrPopUpEditMode = participantAttrPopUpEditMode;
        this.categories = categories;
        this.isCreatingNew = isCreatingNew;
        this.participantAttributesCopy = participantAttributesCopy;
        this.getSelectedCategoryValues = getselectedcategoryvalues;
        
        this.$onInit = (): void => {
            this.isLoading = false;
            if (this.participantAttrPopUpEditMode && this.attributes?.length === 0) { this.add(); }
        }

        this.add = () => {
            let participantAttribute: any = {};
            participantAttribute.categoryDetails = this.categories?.filter(r =>
                !this.attributes?.some(cat => cat.participantAttributeId === r.id)
            );
            if (this.attributes === undefined)
                this.attributes = [];
            this.attributes.push(participantAttribute);
        };

        this.handleCategorySelect = (index, participantAttributeID) => {
            let selectedPA = this.attributes[index];
            let selectedCat = this.categories.find(cat => cat.id === participantAttributeID);
            if (participantAttributeID && selectedCat.name !== selectedPA.participantAttributeName) {
                this.isLoading = true;
                selectedPA.participantAttributeName = selectedCat.name;
                if (selectedPA.participantAttributeValues !== undefined) { selectedPA.participantAttributeValues = [] };
                let paDropdownValues = this.getSelectedCategoryValues({ id: participantAttributeID });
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

        this.deleteRow = (i) => {
            this.attributes.splice(i, 1);
            this.attributes.forEach(
                (each) => {
                    each.categoryDetails = this.categories?.filter(r =>
                        !this.attributes?.some(cat => cat.participantAttributeId === r.id && cat.participantAttributeId !== each.participantAttributeId)
                    );
                });
        };

        this.saveAndClose = () => {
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
            $uibModalInstance.close({ partAttrJSONPayload: partAttrJSONPayload, participantAttributes : this.attributes});
        }

        this.saveNewRulePADetails = () => {
            let partAttrJSONPayload = [];
            this.attributes.forEach((eachAttr) => {
                let payload = { participantAttributeId: 0, participantAttributeValues: [] };
                payload.participantAttributeId = eachAttr.participantAttributeId;
                payload.participantAttributeValues = eachAttr.participantAttributeValues.map(eachval => eachval.participantAttributeValue);
                partAttrJSONPayload.push(payload);
            });
            return partAttrJSONPayload;
        }

        this.saveExistingRulePADetails = () => {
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

        this.cancel = () => {
            $uibModalInstance.dismiss('cancel');
        }
    }
})();
