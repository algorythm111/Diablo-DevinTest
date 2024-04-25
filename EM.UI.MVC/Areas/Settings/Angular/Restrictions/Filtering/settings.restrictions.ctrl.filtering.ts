namespace settings.restrictions {
    class FilteringController {

        public lookups: Data = { attrCategory: [], filters: [], staticattrCategory: [] } as Data;
        public filterDto: IFieldLevelRestrictionFilter = {} as IFieldLevelRestrictionFilter;
        public selectedattributeCategories: IAttributeCategory[] = [];
        public selectedStaticCategoriess: IStaticCategory[] = [];
        filteringEntities: IFilteringEntity[] = [];
        attributeCategories: IAttributeCategory[] = [];
        staticCategories: IStaticCategory[] = [];
        newFilterName: string = "";
        selectedFilteringIndex: number = -1;
        selectedFilteringId = -1;
        selectedAttributeFilteringIndex: number = -1;
        selectedStaticFilteringIndex: number = -1;
        filterMembers: any = [];
        filterMembersFlat: any = [];
        isTabDirty: boolean = false;
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: "Save",
                action: () => this.saveFilterSettings(),
                disabled: false,
            },
            {
                displayName: "",
                action: () => null
            }
        ];

        public static readonly $inject = [
            "restrictionSvc",
            "filteringSvc",
            '$localStorage',
            'uiAlertsService',
            '$timeout',
            '$confirm'
        ];

        constructor(
            private restrictionSvc: RestrictionService,
            private filteringSvc: FilteringService,
            private $localStorage: LocalStorageService,
            private uiAlertsService: uic.UiAlertsService,
            private $timeout: ng.ITimeoutService,
            private $confirm
        ) {
            this.getFilteringEntities();
        }


        get localStorage() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        checkboxClick(event) {
            event.stopPropagation();
        }

        attributeCategoryClick(attributeCategory: IAttributeCategory, index: number) {

            this.selectedAttributeFilteringIndex = index;

            if (attributeCategory.values.length <= 0)
                this.getFilterAttributeValuesById(attributeCategory, this.selectedFilteringId);
        }

        attributeCategoryValueChange() {
            console.log('attributeCategoryValueChange');
            this.isTabDirty = true;
        }

        staticCategoryValueChange() {
            console.log('staticCategoryValueChange');
            this.isTabDirty = true;
        }

        staticCategoryClick(staticCategory: IStaticCategory, index: number) {
            this.selectedStaticFilteringIndex = index;

            if (staticCategory.values.length <= 0)
                this.getFilterStaticCategoryValuesById(staticCategory, this.selectedFilteringId);

        }

        filterEntitySelected(id, ind) {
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

        loadFilterMembers(id, ind) {
            this.selectedFilteringIndex = ind;
            this.selectedFilteringId = id;
            this.restrictionSvc.isLoading = true;
            this.filteringSvc.getFilteringEntitiyMembers(id).then((data: any) => {
                console.log(data);
            })
                .catch((err) => {
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }

        getFilteringEntities() {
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
                        values: []
                    }
                });
                this.staticCategories = entities.staticattrCategory.map(e => {
                    return {
                        id: e.id,
                        fieldName: e.fieldName,
                        fieldType: e.fieldType,
                        fieldSourceId: e.fieldSourceId,
                        values: []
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

        getFilterAttributeValuesById(attributeCategory: IAttributeCategory, filterId: number) {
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

            })
                .catch((err) => {
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }

        getFilterStaticCategoryValuesById(staticCategory: IStaticCategory, filterId: number) {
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

            })
                .catch((err) => {
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }

        saveFilterEntity() {

            this.restrictionSvc.isLoading = true;
            this.filteringSvc.saveFilterEntity(this.newFilterName).then((res) => {
                if (res && res.successful) {
                    let newId = res.createdIds[0];
                    this.filteringEntities.push({ id: newId, name: this.newFilterName, selected: false });
                    this.newFilterName = "";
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

        saveFilterSettings(id = null, ind = null) {
            this.restrictionSvc.isLoading = true;
            this.filterDto.filterId = this.selectedFilteringId;
            this.filterDto.filterName = this.filteringEntities.filter(x => x.id === this.filterDto.filterId)[0].name;
            let lstPartcipantattributeval = [] as IFieldLevelRestrictionFilterParAttributesDTO[];
            let lstFieldValues = [] as IFieldLevelRestrictionFilterFieldValuesDTO[];
            for (let attributeCategory of this.attributeCategories) {
                const value = attributeCategory.selected.map(x => {
                    return {
                        id: 0,
                        participantAttributeId: x.particpantAttributeId,
                        isSelected: true,
                        filterId: this.selectedFilteringId,
                        participanyattributevalue: x.particpantAttributeValue
                    } as IFieldLevelRestrictionFilterParAttributesDTO;
                });
                console.log(value);
                value.forEach(x => lstPartcipantattributeval.push(x));
            }

            for (let statiCategory of this.staticCategories) {
                const value = statiCategory.selected.map(x => {
                    return {
                        id: 0,
                        fieldId: statiCategory.id,
                        filterId: this.selectedFilteringId,
                        isSelected: true,
                        fieldValueId: x.fieldId
                    } as IFieldLevelRestrictionFilterFieldValuesDTO;
                });
                console.log(value);
                value.forEach(x => lstFieldValues.push(x));
            }

            this.filterDto.lstPartcipantattributeval = lstPartcipantattributeval;
            this.filterDto.lstFieldValues = lstFieldValues;
            this.filteringSvc.saveFilterMembers(this.filterDto).then((res) => {
                if (res.data.successful) {
                    this.uiAlertsService.addNewAlert({
                        type: 'success',
                        message: 'Save successful'
                    });
                    this.isTabDirty = false;
                    if (id && ind) {
                        this.loadFilterMembers(id, ind);
                    } else {
                        for (let m of this.filterMembers) {
                            this.makeUndirty(m);
                        }
                    }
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

        delimitFilterName() {
            if (this.newFilterName.length > 50) {
                this.newFilterName = this.newFilterName.slice(0, 50);
            }
        }

        nodeSelected(node) {
            this.isTabDirty = true;
            node.isDirty = true;
        }

        constructTree(newMember, curMember) {
            let node = { id: newMember.memberId, name: newMember.displayName, type: newMember.memberType, isSelected: newMember.isSelected, isDirty: false, parentId: newMember.parentMemberId, nodes: [] };
            if (!newMember.parentMemberId || newMember.parentMemberId === curMember.id) {
                curMember.nodes.push(node);
            } else {
                for (let d of curMember.nodes) {
                    this.constructTree(newMember, d);
                }
            }
        }

        flattenTree(node) {
            this.filterMembersFlat.push({ memberId: node.id, displayName: node.name, memberType: node.type, isSelected: node.isSelected, isDirty: node.isDirty });
            for (let n of node.nodes) {
                this.flattenTree(n);
            }
        }

        makeUndirty(node) {
            node.isDirty = false;
            for (let n of node.nodes) {
                this.makeUndirty(n);
            }
        }
    }

    (function () {
        angular.module('settings.restrictions')
            .controller('filteringController', FilteringController);

    })();
}