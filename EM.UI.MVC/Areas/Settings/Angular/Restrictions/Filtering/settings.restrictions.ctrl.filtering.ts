namespace settings.restrictions {
    class FilteringController {

        private filterDto: IFieldLevelRestrictionFilter = {} as IFieldLevelRestrictionFilter;
        private isTabDirty: boolean = false;

        filteringEntities: IFilteringEntity[] = [];
        filterMembers: any = [];
        selectedFilterMemberType: string = '';
        newFilterName: string = "";
        selectedFilteringIndex: number = -1;
        selectedFilteringId = -1;
        selectedFilterMemberName: string = ''
        attributeCategory: IParticipantAttributeValue = null;
        staticCategory: IStaticAttributeValue = null;
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: "Save",
                action: () => this.saveFilterSettings(this.selectedFilteringId, this.selectedFilteringIndex),
                disabled: false,
            },
            {
                displayName: "",
                action: () => null,
                hide: true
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

        public attributeCategoryClick(attributeCategory: any) {
            if (attributeCategory.values.length <= 0)
                this.getFilterAttributeValuesById(attributeCategory, this.selectedFilteringId);
            else
                this.attributeCategory = attributeCategory;
        }

        public attributeCategoryValueChange(attributeCategory: any) {
            this.isTabDirty = true;

            if (attributeCategory.selected.length > 0 && !attributeCategory.attributeFilterIds.includes(this.selectedFilteringId)) {
                attributeCategory.attributeFilterIds.push(this.selectedFilteringId);
            } else if (attributeCategory.selected.length == 0 && attributeCategory.attributeFilterIds.includes(this.selectedFilteringId)) {
                attributeCategory.attributeFilterIds = attributeCategory.attributeFilterIds.filter(i => i != this.selectedFilteringId)
            }
            this.setSelectedMembers(attributeCategory);

            if (attributeCategory.selected.length <= 0) {
                this.filterDto.lstPartcipantattributeval
                    .filter(filterd => filterd.participantAttributeId === attributeCategory.id)
                    .forEach(value => value.isSelected = false);
                return;
            }

            this.filterDto.lstPartcipantattributeval
                .filter(filterd => filterd.participantAttributeId === attributeCategory.id)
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

        public staticCategoryClick(staticCategory: any) {
            if (staticCategory.values.length <= 0)
                this.getFilterStaticCategoryValuesById(staticCategory, this.selectedFilteringId);
            else
                this.staticCategory = staticCategory;
        }

        public staticCategoryValueChange(staticCategory: any) {
            this.isTabDirty = true;

            if (staticCategory.selected.length > 0 && !staticCategory.fieldFilterIds.includes(this.selectedFilteringId)) {
                staticCategory.fieldFilterIds.push(this.selectedFilteringId);
            } else if (staticCategory.selected.length == 0 && staticCategory.fieldFilterIds.includes(this.selectedFilteringId)) {
                staticCategory.fieldFilterIds = staticCategory.fieldFilterIds.filter(i => i != this.selectedFilteringId);
            }
            this.setSelectedMembers(staticCategory);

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
                    this.getFilteringEntities();
                    this.loadFilterMembers(id, ind);
                    this.attributeCategory = null;
                    this.staticCategory = null;
                });
            } else {
                this.loadFilterMembers(id, ind);
                this.attributeCategory = null;
                this.staticCategory = null;
            }

            this.resetFilterMembers(this.filterMembers);
            
        }

        private resetFilterMembers(members) {
            for (let m of members) {
                m.selected = [];
                m.values = [];
                m.isOpen = true;
                this.setSelectedMembers(m);
                if (m.labelSelected) m.labelSelected = false;
                if (m.nodes && m.nodes.length > 0) this.resetFilterMembers(m.nodes);
            }
        }

        private setSelectedMembers(m) {
            if (m.type == 'SA') {
                m.isSelected = m.fieldFilterIds.includes(this.selectedFilteringId) ? null : false;
                m.preventSelect = m.fieldFilterIds.includes(this.selectedFilteringId) ? false : true;
            } else if (m.type == 'PA') {
                m.isSelected = m.attributeFilterIds.includes(this.selectedFilteringId) ? null : false;
                m.preventSelect = m.attributeFilterIds.includes(this.selectedFilteringId) ? false : true;
            }
        }

        public saveFilterEntity() {

            this.restrictionSvc.isLoading = true;
            this.uiAlertsService.clearAlerts();
            this.filteringSvc.saveFilteringEntity(this.newFilterName).then((res) => {
                if (res && res.successful) {
                    let newId = res.createdIds[0];
                    this.filteringEntities.unshift({ id: newId, name: this.newFilterName, selected: false });
                    if (this.selectedFilteringIndex > 0) this.selectedFilteringIndex += 1;
                    this.newFilterName = "";
                    this.uiAlertsService.addNewAlert({
                        type: 'success',
                        message: 'Created Successfully'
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
            this.resetFilterMembers(this.filterMembers);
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
            this.filterMembers = [];
            this.restrictionSvc.isLoading = true;
            this.filteringSvc.getFilteringEntities().then((entities: any) => {
                this.filteringEntities = entities.filters.map(e => {
                    return {
                        id: e.filterId,
                        name: e.filterName,
                        selected: false
                    }
                }).sort((a, b) => a.name.toLowerCase().localeCompare(b.name.toLowerCase()));

                let attributeCategories = entities.attrCategory.map(e => {
                    return {
                        id: e.attributeCategoryId,
                        name: e.attributeCategoryName,
                        type: 'PA',
                        isSelected: e.attributeFilterIds.includes(this.selectedFilteringId) ? null : false,
                        preventSelect: e.attributeFilterIds.includes(this.selectedFilteringId) ? false : true,
                        labelSelectable: true,
                        labelSelected: false,
                        attributeFilterIds: e.attributeFilterIds,
                        values: [],
                        selected: [],
                        nodes: []
                    }
                }).sort((a, b) => a.name.toLowerCase().localeCompare(b.name.toLowerCase()));

                this.filterMembers.push({ id: -1, name: "Participant Attributes", preventSelect: true, nodes: attributeCategories })

                this.filterMembers = [...this.filterMembers, ...entities.staticattrCategory.map(e => {
                    return {
                        id: e.id,
                        name: e.fieldName,
                        type: 'SA',
                        isSelected: e.fieldFilterIds.includes(this.selectedFilteringId) ? null : false,
                        preventSelect: e.fieldFilterIds.includes(this.selectedFilteringId) ? false : true,
                        fieldType: e.fieldType,
                        fieldFilterIds: e.fieldFilterIds,
                        labelSelectable: true,
                        labelSelected: false,
                        fieldSourceId: e.fieldSourceId,
                        values: [],
                        selected: [],
                        nodes: []
                    }
                }).sort((a, b) => a.name.toLowerCase().localeCompare(b.name.toLowerCase()))];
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
                    this.selectedFilteringIndex = -1;
                    this.selectedFilteringId = -1;
                    this.filteringEntities = [];
                    this.isTabDirty = false;
                    this.getFilteringEntities();
                    if (res.successful && res.errors.length == 0) {                        
                        this.uiAlertsService.addNewAlert({
                            type: 'success',
                            message: 'Deleted Successfully'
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
                        message: 'Updated Successfully'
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

        private getFilterAttributeValuesById(attributeCategory: any, filterId: number) {
            this.restrictionSvc.isLoading = true;
            this.filteringSvc.getFilterAttributeValuesById(attributeCategory.id, filterId).then((data: any) => {
                attributeCategory.values = data.map(e => {
                    return {
                        particpantAttributeId: e.particpantAttributeId,
                        particpantAttributeName: e.particpantAttributeName,
                        particpantAttributeValue: e.particpantAttributeName,
                        isSelecetd: e.isSelecetd
                    }
                });

                attributeCategory.selected = attributeCategory.values.filter(x => x.isSelecetd) ?? [];

                this.attributeCategory = attributeCategory;

            })
                .catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }

        private getFilterStaticCategoryValuesById(staticCategory: any, filterId: number) {
            this.restrictionSvc.isLoading = true;
            this.filteringSvc.getFilterStaticCategoryValuesById(staticCategory.id, filterId).then((data: any) => {
                staticCategory.values = data.map(e => {
                    return {
                        fieldId: e.fieldId,
                        fieldValue: e.fieldValue,
                        fieldName: e.fieldName,
                        isSelecetd: e.isSelecetd
                    }
                });

                let selectedValues = this.filterDto.lstFieldValues.filter(v => v.fieldId == staticCategory.id).map(v => v.fieldValueId);

                staticCategory.selected = staticCategory.values.filter(x => selectedValues.includes(x.fieldValue)) ?? [];

                this.staticCategory = staticCategory;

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
                        message: 'Updated Successfully'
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

        private labelSelected = (node) => {
            this.selectedFilterMemberName = node.name;
            if (node.type == 'PA') {
                this.selectedFilterMemberType = 'PA';
                this.attributeCategoryClick(node);
            } else {
                this.selectedFilterMemberType = 'SA';
                this.staticCategoryClick(node);
            }
        }

        private preventDefault = (event, node) => { }
    }

    (function () {
        angular.module('settings.restrictions')
            .controller('filteringController', FilteringController);

    })();
}