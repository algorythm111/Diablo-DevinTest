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
        isAttributeAccordianOpen: boolean = false;
        isStaticAccordianOpen: boolean = false;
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

        stopClickEvent(event) {
            event.stopPropagation();
        }

        public checkboxClick(event) {
            event.stopPropagation();
        }

        public attributeCategoryClick(attributeCategory: IAttributeCategory, index: number) {
            if (attributeCategory.values.length <= 0)
                this.getFilterAttributeValuesById(attributeCategory, this.selectedFilteringId);
        }

        public attributeCategoryValueChange(attributeCategory: IAttributeCategory) {
            this.isTabDirty = true;

            if (attributeCategory.selected.length <= 0) {
                this.filterDto.lstPartcipantattributeval
                    .filter(filterd => filterd.participantAttributeId === attributeCategory.attributeCategoryId)
                    .forEach(value => value.isSelected = false);
                return;
            }

            this.filterDto.lstPartcipantattributeval
                .filter(filterd => filterd.participantAttributeId === attributeCategory.attributeCategoryId)
                .forEach(value => {
                    const item = attributeCategory.selected
                        .find(x => x.particpantAttributeId === value.participantAttributeId
                            && x.particpantAttributeValue === value.participantAttributeValue);
                    value.isSelected = !!item;
                });

            attributeCategory.selected.forEach(value => {
                const item = this.filterDto.lstPartcipantattributeval
                    .find(x => x.participantAttributeId === value.particpantAttributeId
                        && x.participantAttributeValue === value.particpantAttributeValue);
                if (!item)
                    this.filterDto.lstPartcipantattributeval.push({
                        id: 0,
                        participantAttributeId: value.particpantAttributeId,
                        isSelected: true,
                        participantAttributeValue: value.particpantAttributeValue
                    } as IFieldLevelRestrictionFilterParAttributesDTO);
            });
        }
        editFilterEntity(event, filter) {
            event.stopPropagation();
            filter.underEdit = true;
            filter.editName = filter.name;
        }

        cancelEdit(event, filter) {
            event.stopPropagation();
            filter.underEdit = false;
        }

        public staticCategoryClick(staticCategory: IStaticCategory, index: number) {
            if (staticCategory.values.length <= 0)
                this.getFilterStaticCategoryValuesById(staticCategory, this.selectedFilteringId);
        }

        public staticCategoryValueChange(staticCategory: IStaticCategory) {
            this.isTabDirty = true;

            if (staticCategory.selected.length <= 0) {
                this.filterDto.lstFieldValues
                    .filter(filtered => filtered.fieldId === staticCategory.id)
                    .forEach(value => value.isSelected = false);
                return;
            }

            this.filterDto.lstFieldValues.filter(filtered => filtered.fieldId === staticCategory.id)
                .forEach(value => {
                    const item = staticCategory.selected.find(x => x.fieldId === value.fieldId
                        && x.fieldValue === value.fieldValueId);
                    value.isSelected = item ? true : false;
                });

            staticCategory.selected.forEach(value => {
                const item = this.filterDto.lstFieldValues.find(x => x.fieldId === value.fieldId
                    && x.fieldValueId === value.fieldValue);
                if (!item)
                    this.filterDto.lstFieldValues.push({
                        id: 0,
                        fieldId: value.fieldId,
                        isSelected: true,
                        fieldValueId: value.fieldValue
                    } as IFieldLevelRestrictionFilterFieldValuesDTO);
            });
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

            this.isAttributeAccordianOpen = false;
            this.isStaticAccordianOpen = false;
            this.staticCategories.forEach(x => {
                x.isAccordianOpen = false;
                x.values = [];
                x.selected = [];
            });
            this.attributeCategories.forEach(x => {
                x.isAccordianOpen = false;
                x.values = [];
                x.selected = [];
            });
        }

        public saveFilterEntity() {

            this.restrictionSvc.isLoading = true;
            this.uiAlertsService.clearAlerts();
            this.filteringSvc.saveFilteringEntity(this.newFilterName).then((res) => {
                if (res && res.successful) {
                    let newId = res.createdIds[0];
                    this.filteringEntities.unshift({ id: newId, name: this.newFilterName, selected: false });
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
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(err);
            })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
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
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }

        private deleteFilterEntities() {
            this.uiAlertsService.clearAlerts();
            this.$confirm({ text: "Are you sure you want to delete selected entities?" }, { size: "sm" }).then(() => {
                let filterIds = this.filteringEntities.filter((m) => m.selected).map((m) => m.id);
                this.restrictionSvc.isLoading = true;
                this.filteringSvc.deleteFilterEntities(filterIds).then((res) => {
                    if (res.successful && res.errors.length == 0) {
                        this.selectedFilteringIndex = -1;
                        this.selectedFilteringId = -1;
                        this.filteringEntities = [];
                        this.isTabDirty = false;
                        this.getFilteringEntities();

                        this.uiAlertsService.addNewAlert({
                            type: 'success',
                            message: 'Delete Successful'
                        });

                    } else {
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
            });


        }

       private updatefilterEntity(event, filter) {
            this.uiAlertsService.clearAlerts();
            event.stopPropagation();
            this.restrictionSvc.isLoading = true;
           let oldName = filter.name;
           filter.name = filter.editName;
           this.filteringSvc.updatefilterEntity(filter).then((res) => {
                
                if (res.successful && res.errors.length == 0) {
                    filter.underEdit = false;

                    this.uiAlertsService.addNewAlert({
                        type: 'success',
                        message: 'Update Successful'
                    });

                } else {
                    filter.name = oldName;
                    let msg = res.errors.length > 0 ? res.errors.join(",") : "Error while saving!";
                    this.uiAlertsService.createErrorAlert(msg);
                }
                
            })
                .catch((err) => {
                    filter.name = oldName;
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
                        particpantAttributeValue: e.particpantAttributeName,
                        isSelecetd: e.isSelecetd
                    }
                });

                attributeCategory.selected = attributeCategory.values.filter(x => x.isSelecetd) ?? [];

            })
                .catch((err) => {
                    this.uiAlertsService.clearAlerts();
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
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }

        private saveFilterSettings(id = null, ind = null) {
            if (!id) return;
            this.restrictionSvc.isLoading = true;
            this.uiAlertsService.clearAlerts();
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