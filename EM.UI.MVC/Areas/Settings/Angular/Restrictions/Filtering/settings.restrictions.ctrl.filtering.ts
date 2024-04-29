namespace settings.restrictions {
    class FilteringController {

        private filterDto: IFieldLevelRestrictionFilter = {} as IFieldLevelRestrictionFilter;
        private isTabDirty: boolean = false;

        filteringEntities: IFilteringEntity[] = [];
        attributeCategories: IAttributeCategory[] = [];
        staticCategories: IStaticCategory[] = [];
        newFilterName: string = "";
        selectedFilteringIndex: number = -1;
        selectedFilteringId = -1;
        selectedAttributeFilteringIndex: number = -1;
        selectedStaticFilteringIndex: number = -1;
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: "Save",
                action: () => this.saveFilterSettings(this.selectedFilteringId, this.selectedFilteringIndex),
                disabled: false,
            }
        ];

        static readonly $inject = [
            "restrictionSvc",
            "filteringSvc",
            '$localStorage',
            'uiAlertsService',
            '$confirm'
        ];

        constructor(
            private restrictionSvc: RestrictionService,
            private filteringSvc: FilteringService,
            private $localStorage: LocalStorageService,
            private uiAlertsService: uic.UiAlertsService,
            private $confirm) {
            this.getFilteringEntities();
        }

        get localStorage() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        public checkboxClick(event) {
            event.stopPropagation();
        }

        public attributeCategoryClick(attributeCategory: IAttributeCategory, index: number) {
            this.selectedAttributeFilteringIndex = index;
            if (attributeCategory.values.length <= 0)
                this.getFilterAttributeValuesById(attributeCategory, this.selectedFilteringId);
        }

        public attributeCategoryValueChange() {
            this.isTabDirty = true;
        }

        public staticCategoryClick(staticCategory: IStaticCategory, index: number) {
            this.selectedStaticFilteringIndex = index;
            if (staticCategory.values.length <= 0)
                this.getFilterStaticCategoryValuesById(staticCategory, this.selectedFilteringId);
        }

        public staticCategoryValueChange() {
            this.isTabDirty = true;
        }

        public filterEntitySelected(id, ind) {
            if (this.selectedFilteringIndex == ind) return;
            if (this.isTabDirty) {
                this.$confirm({ text: "Do you want to save the changes?" }, { size: "sm" }).then(() => {
                    this.saveFilterSettings(id, ind);
                }).catch(() => {
                    this.isTabDirty = false;
                    this.loadFilterMembers(id, ind);
                });
            } else {
                this.loadFilterMembers(id, ind);
            }
        }

        public saveFilterEntity() {

            this.restrictionSvc.isLoading = true;
            this.filteringSvc.saveFilteringEntity(this.newFilterName).then((res) => {
                if (res && res.successful) {
                    let newId = res.createdIds[0];
                    this.filteringEntities.push({ id: newId, name: this.newFilterName, selected: false });
                    this.newFilterName = "";
                    this.uiAlertsService.addNewAlert({
                        type: 'success',
                        message: 'Save successful'
                    });
                }
                else {
                    let msg = res.errors.length > 0 ? res.errors.join(",") : "Error while saving!";
                    this.uiAlertsService.createErrorAlert(msg);
                }

            })
                .catch((err) => {
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }

        private loadFilterMembers(id, ind) {
            this.selectedFilteringIndex = ind;
            this.selectedFilteringId = id;
            this.restrictionSvc.isLoading = true;
            let filteringEntitiyMembersPromise = this.filteringSvc.getFilteringEntitiyMembers(id);

            filteringEntitiyMembersPromise.then(filterDto => {
                this.filterDto = filterDto;
            }).catch((err) => {
                this.uiAlertsService.createErrorAlert(err);
            })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                    this.staticCategories.forEach(x => {
                        x.values = [];
                        x.selected = [];
                    });
                    this.attributeCategories.forEach(x => {
                        x.values = [];
                        x.selected = [];
                    });
                });
        }

        private getFilteringEntities() {
            this.restrictionSvc.isLoading = true;
            this.filteringSvc.getFilteringEntities().then((entities: any) => {
                this.filteringEntities = entities.filters.map(e => {
                    return {
                        id: e.filterId,
                        name: e.filterName,
                        selected: false
                    }
                });
                this.attributeCategories = entities.attrCategory.map(e => {
                    return {
                        attributeCategoryId: e.attributeCategoryId,
                        attributeCategoryName: e.attributeCategoryName,
                        values: [],
                        selected: []
                    }
                });
                this.staticCategories = entities.staticattrCategory.map(e => {
                    return {
                        id: e.id,
                        fieldName: e.fieldName,
                        fieldType: e.fieldType,
                        fieldSourceId: e.fieldSourceId,
                        values: [],
                        selected: []
                    }
                });

            })
                .catch((err) => {
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }

        private getFilterAttributeValuesById(attributeCategory: IAttributeCategory, filterId: number) {
            this.restrictionSvc.isLoading = true;
            this.filteringSvc.getFilterAttributeValuesById(attributeCategory.attributeCategoryId, filterId).then((data: any) => {
                attributeCategory.values = data.map(e => {
                    return {
                        particpantAttributeId: e.particpantAttributeId,
                        particpantAttributeName: e.particpantAttributeName,
                        particpantAttributeValue: e.particpantAttributeValue,
                        source: e.source,
                        isSelecetd: e.isSelecetd
                    }
                });

                attributeCategory.selected = attributeCategory.values.filter(x => x.isSelecetd) ?? [];

            })
                .catch((err) => {
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }

        private getFilterStaticCategoryValuesById(staticCategory: IStaticCategory, filterId: number) {
            this.restrictionSvc.isLoading = true;
            this.filteringSvc.getFilterStaticCategoryValuesById(staticCategory.fieldSourceId, filterId).then((data: any) => {
                staticCategory.values = data.map(e => {
                    return {
                        fieldId: e.fieldId,
                        fieldValue: e.fieldValue,
                        fieldName: e.fieldName,
                        isSelecetd: e.isSelecetd
                    }
                });
                staticCategory.selected = staticCategory.values.filter(x => x.isSelecetd) ?? [];
            })
                .catch((err) => {
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }

        private saveFilterSettings(id = null, ind = null) {
            if (!id) return;
            this.restrictionSvc.isLoading = true;
            let lstPartcipantattributeval = [] as IFieldLevelRestrictionFilterParAttributesDTO[];
            let fieldValues = [] as IFieldLevelRestrictionFilterFieldValuesDTO[];
            for (let attributeCategory of this.attributeCategories) {
                for (let selected of attributeCategory.selected) {
                    const value = {
                        id: 0,
                        participantAttributeId: attributeCategory.attributeCategoryId,
                        isSelected: true,
                        participantAttributeValue: selected.particpantAttributeName
                    } as IFieldLevelRestrictionFilterParAttributesDTO;
                    lstPartcipantattributeval.push(value)
                }
            }

            for (let statiCategory of this.staticCategories) {
                for (let selected of statiCategory.selected) {
                    const value = {
                        id: 0,
                        fieldId: selected.fieldId,
                        isSelected: true,
                        fieldValueId: selected.fieldValue
                    } as IFieldLevelRestrictionFilterFieldValuesDTO;
                    fieldValues.push(value)
                }
            }

            this.filterDto.lstPartcipantattributeval.forEach(x => {
                let selected = lstPartcipantattributeval.find(y => y.participantAttributeId === x.participantAttributeId
                    && y.participantAttributeValue === x.participantAttributeValue);
                const isModified = this.attributeCategories.find(category => category.attributeCategoryId === x.participantAttributeId);
                if (selected) {
                    selected.id = x.id;
                }
                else if (isModified && isModified.selected.length > 0) {
                    x.isSelected = false;
                    lstPartcipantattributeval.push(x);
                }
            })


            this.filterDto.lstFieldValues.forEach(x => {
                let selected = fieldValues.find(y => y.fieldId === x.fieldId
                    && y.fieldValueId === x.fieldValueId);
                const isModified = this.staticCategories.find(category => category.id === x.fieldId);
                if (selected) {
                    selected.id = x.id;
                }
                else if (isModified && isModified.selected.length > 0) {
                    x.isSelected = false;
                    fieldValues.push(x);
                }

            });

            this.filterDto.lstPartcipantattributeval = lstPartcipantattributeval;
            this.filterDto.lstFieldValues = fieldValues;
            this.filteringSvc.saveFilterMembers(this.filterDto).then((res) => {
                if (res.successful) {
                    this.uiAlertsService.addNewAlert({
                        type: 'success',
                        message: 'Save successful'
                    });
                    this.isTabDirty = false;
                    this.loadFilterMembers(id, ind);

                } else {
                    this.uiAlertsService.addNewAlert({
                        type: 'danger',
                        message: 'Error while saving'
                    });
                }
            })
                .catch((err) => {
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }
    }

    (function () {
        angular.module('settings.restrictions')
            .controller('filteringController', FilteringController);

    })();
}