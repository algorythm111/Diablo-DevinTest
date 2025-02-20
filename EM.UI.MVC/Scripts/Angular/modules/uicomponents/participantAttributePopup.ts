namespace uic {
    class ParticpantAttributeControllerDir implements ng.IController {

        public static readonly $inject = [
            "$scope",
            "$uibModalInstance",
            '$localStorage',
            'attributeslist', 'participantAttrPopUpEditMode', 'categories', 'isCreatingNew', 'participantAttributesCopy', 'getselectedcategoryvalues', "filterPopupTitle"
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
            private getselectedcategoryvalues,
            private filterPopupTitle?: string
        ) {
            this.filterPopupTitle = filterPopupTitle ?? "Participant Attributes";
            this.attributes = angular.copy(attributeslist);
            if (this.participantAttrPopUpEditMode && this.attributes?.length === 0) { this.add(); }
            this.isCurrentProfileReadOnly = this.localStorage.securityLevel === 1;
        }

        get localStorage() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        add = () => {
            let participantAttribute: any = {};
            participantAttribute.categoryDetails = this.categories?.filter(r =>
                !this.attributes?.some(cat => cat.participantAttributeId === r.id)
            );
            if (this.attributes === undefined)
                this.attributes = [];
            this.attributes.push(participantAttribute);
        };

        handleCategorySelect = (index, participantAttributeID) => {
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
                            equityHolderAttributeValue: eachval.equityHolderAttributeValue ?? eachval.grantAttributeValue,
                            disabled: false
                        })
                    );

                    selectedPA.participantAttributeDropdownValues = allDropdownValuesFromAPI;
                }).finally(() => this.isLoading = false);

                this.attributes.forEach(
                    (each) => {
                        each.categoryDetails = this.categories?.filter(r =>
                            !this.attributes?.some(cat => cat.participantAttributeId === r.id && cat.participantAttributeId !== each.participantAttributeId)
                        );
                    });
            }

        }

        deleteRow = (i) => {
            this.attributes.splice(i, 1);
            this.attributes.forEach(
                (each) => {
                    each.categoryDetails = this.categories?.filter(r =>
                        !this.attributes?.some(cat => cat.participantAttributeId === r.id && cat.participantAttributeId !== each.participantAttributeId)
                    );
                });
        };

        saveAndClose = () => {
            let participantAttributeDetails = [];

            this.attributes = this.attributes.filter((eachAttr) =>
                eachAttr.participantAttributeId !== undefined
                && eachAttr.participantAttributeValues?.length > 0
            );
            if (this.isCreatingNew) {
                participantAttributeDetails = this.saveNewRulePADetails();
            }
            else {
                participantAttributeDetails = this.saveExistingRulePADetails();
            }
            this.$uibModalInstance.close({ participantAttributeDetails: participantAttributeDetails, participantAttributes: this.attributes });
        }

        private saveNewRulePADetails = () => {
            let participantAttributeDetails = [];
            this.attributes.forEach((eachAttr) => {
                let payload = { participantAttributeId: 0, participantAttributeValues: [] };
                payload.participantAttributeId = eachAttr.participantAttributeId;
                payload.participantAttributeValues = eachAttr.participantAttributeValues.map(eachval => eachval.equityHolderAttributeValue ?? eachval.grantAttributeValue);
                participantAttributeDetails.push(payload);
            });
            return participantAttributeDetails;
        }

        saveExistingRulePADetails = () => {
            let participantAttributeDetails = [];
            let deletedAttr = [];
            this.attributes.forEach((eachItem, index) => {
                const existingItem = this.participantAttributesCopy.find(item =>
                    item.participantAttributeId === eachItem.participantAttributeId);

                if (existingItem) {
                    const updatedValues = eachItem.participantAttributeValues.filter(value =>
                        !existingItem.participantAttributeValues.some(existingVal =>
                            existingVal.equityHolderAttributeValue === value.equityHolderAttributeValue || existingVal.grantAttributeValue === value.grantAttributeValue));
                    let disabledValues = eachItem.participantAttributeValues.filter(value => value.disabled);

                    if (updatedValues.length > 0 || disabledValues?.length > 0 || (eachItem.participantAttributeValues.length !==
                        existingItem.participantAttributeValues.length)) {
                        participantAttributeDetails.push({
                            participantAttributeId: eachItem.participantAttributeId,
                            participantAttributeValues: eachItem.participantAttributeValues.filter(eachval =>
                                !eachval.disabled).map(item => item.equityHolderAttributeValue ?? item.grantAttributeValue)
                        });
                    }
                    if (disabledValues.length === eachItem.participantAttributeValues.length) {
                        deletedAttr.push(index);
                    }
                } else {
                    participantAttributeDetails.push({
                        participantAttributeId: eachItem.participantAttributeId,
                        participantAttributeValues: eachItem.participantAttributeValues.filter(eachval =>
                            !eachval.disabled).map(item => item.equityHolderAttributeValue ?? item.grantAttributeValue)
                    });
                }
                eachItem.participantAttributeValues = eachItem.participantAttributeValues.filter(value => !value.disabled);

            });
            this.participantAttributesCopy?.map(val => {
                if (this.attributes.find(item => item.participantAttributeId === val.participantAttributeId) === undefined) {
                    participantAttributeDetails.push({ participantAttributeId: val.participantAttributeId, participantAttributeValues: [] });
                }
            });
            deletedAttr.sort();
            deletedAttr.forEach((x, i) => this.deleteRow(x - i))
            return participantAttributeDetails;
        }

        cancel = () => {
            this.$uibModalInstance.dismiss('cancel');
        }
    }

    angular.module("uic")
        .controller("settingsUtilParticpantAttributeControllerDir", ParticpantAttributeControllerDir);
}
