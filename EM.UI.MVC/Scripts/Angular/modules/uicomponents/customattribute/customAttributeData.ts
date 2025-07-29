namespace uic {
    import IModalService = ng.ui.bootstrap.IModalService;

    export class CustomAttributeDataDirective {
        static $inject = ['$scope', '$uibModal', '$q', 'customAttributeService'];

        public attributeslist: any;
        public categories: any;
        public isnewrule: boolean;
        public attributeslistcopy: any;
        public attributesjsonpayload: any;
        public getselectedcategoryvalues: any;
        public filterPopupTitle: string;
        public customAttributeType: string;
        public filtersSelected: any;
        public isFilterDisabled: boolean;

        private attributes = [] as IParticipantAttributes[];
        private grantAttributes = [] as IGrantAttributes[];

        constructor(
            private $scope: IListPageScope,
            private $uibModal: IModalService,
            private $q: ng.IQService,
            private customAttributeService: CustomAttributeService  
        ) {

        }

        public $onInit() {
            this.loadCustomAttributes();
            this.$scope.$watch(() => this.attributeslist, (newVal, oldVal) => {
                if (newVal !== oldVal && Array.isArray(newVal)) {
                    this.filtersSelected = [];
                    newVal.forEach(item => {
                        this.filtersSelected.push({
                            attributeId: item.participantAttributeId,
                            attributeValues: item.participantAttributeValues.map(value => value.equityHolderAttributeValue)
                        });
                    });
                }
            }, true);
        }

        public loadCustomAttributes = () => {
            if (this.customAttributeType == "participant") {
                this.customAttributeService.getCategoryNames().then((result) => {
                    this.categories = result.data || [];
                    this.updateParticipantAttributes();
                });
            }
            else if (this.customAttributeType == "grant") {
                this.customAttributeService.getGrantAttributeCategoryNames().then((result) => {
                    this.categories = result.data || [];
                    this.updateGrantAttributes();
                });
            }
        };

        public updateParticipantAttributes = () => {

            const attributePromises = this.attributes.map(attribute => this.updateParticipantAttributeDetails(attribute));

            this.$q.all(attributePromises).finally(() => {
                this.customAttributeService.participantAttributes = [...this.attributes];
                this.attributeslistcopy = angular.copy(this.attributes);
            });
        };

        public updateGrantAttributes = () => {

            const attributePromises = this.grantAttributes.map(attribute => this.updateGrantAttributeDetails(attribute));

            this.$q.all(attributePromises).finally(() => {
                this.customAttributeService.grantAttributeFilters = [...this.grantAttributes];
                this.attributeslistcopy = angular.copy(this.grantAttributes);
            });
        };

        public updateParticipantAttributeDetails = (attribute: IParticipantAttributes) => {
            this.setParticipantAttributeCategoryDetails(attribute);

            return this.customAttributeService.getSelectedCategoryValues(attribute.participantAttributeId)
                .then(result => this.setParticipantAttributeDropdownValues(attribute, result));
        };

        public updateGrantAttributeDetails = (attribute: IGrantAttributes) => {
            this.setGrantAttributeCategoryDetails(attribute);

            return this.customAttributeService.getSelectedGrantAttributeCategoryValues(attribute.grantAttributeId)
                .then(result => this.setGrantAttributeDropdownValues(attribute, result));
        };

        public setParticipantAttributeCategoryDetails = (attribute: IParticipantAttributes) => {
            if (!this.customAttributeService.categories) return;

            attribute.categoryDetails = this.customAttributeService.categories.filter(category =>
                !this.attributes.some(attributeCategory =>
                    attributeCategory.participantAttributeId === category.id && attributeCategory.participantAttributeId !== attribute.participantAttributeId
                )
            );
        };

        public setGrantAttributeCategoryDetails = (attribute: IGrantAttributes) => {
            if (!this.customAttributeService.categories) return;

            attribute.grantCategoryDetails = this.customAttributeService.categories.filter(category =>
                !this.grantAttributes.some(attributeCategory =>
                    attributeCategory.grantAttributeId === category.id && attributeCategory.grantAttributeId !== attribute.grantAttributeId
                )
            );
        };

        public setParticipantAttributeDropdownValues = (attribute: IParticipantAttributes, apiValues: any[]) => {
            const allDropdownValues = apiValues.map(categoryValue => ({
                equityHolderAttributeValue: categoryValue.equityHolderAttributeValue,
                disabled: false
            }));

            const unavailableValues = attribute.participantAttributeValues
                .filter(selectedValue => !allDropdownValues.some(unavailableVal => unavailableVal.equityHolderAttributeValue === selectedValue))
                .map(eachDelVal => ({
                    equityHolderAttributeValue: eachDelVal,
                    disabled: true
                }));

            attribute.participantAttributeDropdownValues = [...allDropdownValues, ...unavailableValues];

            attribute.participantAttributeValues = attribute.participantAttributeValues.map(selectedValue => {
                const foundValue = allDropdownValues.find(val => val.equityHolderAttributeValue === selectedValue.equityHolderAttributeValue);
                return {
                    equityHolderAttributeValue: selectedValue.equityHolderAttributeValue,
                    disabled: !foundValue
                };
            });
        };

        public setGrantAttributeDropdownValues = (attribute: IGrantAttributes, apiValues: any[]) => {
            const allDropdownValues = apiValues.map(categoryValue => ({
                grantAttributeValue: categoryValue.grantAttributeValue,
                disabled: false
            }));

            const unavailableValues = attribute.grantAttributeValues
                .filter(selectedValue => !allDropdownValues.some(unavailableVal => unavailableVal.grantAttributeValue === selectedValue))
                .map(eachDelVal => ({
                    grantAttributeValue: eachDelVal,
                    disabled: true
                }));

            attribute.grantAttributeDropdownValues = [...allDropdownValues, ...unavailableValues];

            attribute.grantAttributeValues = attribute.grantAttributeValues.map(selectedValue => {
                const foundValue = allDropdownValues.find(val => val.grantAttributeValue === selectedValue.grantAttributeValue);
                return {
                    grantAttributeValue: selectedValue.grantAttributeValue,
                    disabled: !foundValue
                };
            });
        };

        public customAttribute = (data: string) => {
            const modalInstance = this.$uibModal.open({
                controller: "settingsUtilParticpantAttributeControllerDir",
                controllerAs: "ctrl",
                resolve: {
                    filterPopupTitle: () => this.filterPopupTitle,
                    attributeslist: () => this.attributeslist,
                    participantAttrPopUpEditMode: () => data === "edit",
                    categories: () => this.categories,
                    isCreatingNew: () => this.isnewrule,
                    participantAttributesCopy: () => this.attributeslistcopy,
                    getselectedcategoryvalues: () => {
                        return (param: any) => {
                            let id = param;
                            if (typeof param === 'object' && param !== null) {
                                id = param.id;
                            }

                            if (this.customAttributeType === "participant") {
                                return this.customAttributeService.getSelectedCategoryValues(id);
                            } else {
                                return this.customAttributeService.getSelectedGrantAttributeCategoryValues(id);
                            }
                        };
                    }
                },
                scope: this.$scope,
                size: "lg",
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/participantAttributePopUp.html"
            });

            modalInstance.result.then((result) => {
                this.attributeslist = result.participantAttributes;
                this.attributesjsonpayload = result.participantAttributeDetails;
            }).catch((error) => {
                console.log('Modal dismissed or error:', error);
            });
        };
    }

    uicModule.directive("customAttributedata",
        (): ng.IDirective => {
            const directive = {
                controller: CustomAttributeDataDirective, 
                controllerAs: "vm",
                bindToController: true,
                restrict: "E",
                scope: {
                    filterPopupTitle: "@filterPopupTitle",
                    customAttributeType: "@customAttributeType",
                    filtersSelected: "=filtersSelected",
                    isFilterDisabled:"=?isFilterDisabled",
                },
                templateUrl: "/em/Scripts/Angular/modules/uicomponents/customattribute/customAttributeData.html"
            };
            return directive;
        }
    );
}