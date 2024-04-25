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
            '$confirm',
            "$q"
        ];

        constructor(
            private restrictionSvc: RestrictionService,
            private filteringSvc: FilteringService,
            private $localStorage: LocalStorageService,
            private uiAlertsService: uic.UiAlertsService,
            private $timeout: ng.ITimeoutService,
            private $confirm,
            private $q: ng.IQService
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

            this.isTabDirty = true;
        }

        staticCategoryValueChange() {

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
            let FilteringEntitiyMembersPromise = this.filteringSvc.getFilteringEntitiyMembers(id);

            this.$q.all([FilteringEntitiyMembersPromise])
                .then(p => {
                    this.filterDto = p[0] as IFieldLevelRestrictionFilter;
                    console.log(this.filterDto);
                }).catch((err) => {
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

        getFilterAttributeValuesById(attributeCategory: IAttributeCategory, filterId: number) {
            this.restrictionSvc.isLoading = true;
            this.filteringSvc.getFilterAttributeValuesById(attributeCategory.attributeCategoryId, filterId).then((data: any) => {
                attributeCategory.values = data.data.map(e => {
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
                staticCategory.values = data.data.map(e => {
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
                for (let selected of attributeCategory.selected) {
                    const value = {
                        id: 0,
                        participantAttributeId: attributeCategory.attributeCategoryId,
                        isSelected: true,
                        participantAttributeValue: selected.particpantAttributeValue
                    } as IFieldLevelRestrictionFilterParAttributesDTO;
                    lstPartcipantattributeval.push(value)
                }
            }

            for (let statiCategory of this.staticCategories) {
                for (let selected of statiCategory.selected) {
                    const value = {
                        id: 0,
                        fieldId: statiCategory.id,
                        isSelected: true,
                        fieldValueId: selected.fieldId
                    } as IFieldLevelRestrictionFilterFieldValuesDTO;
                    lstFieldValues.push(value)
                }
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
    }

    (function () {
        angular.module('settings.restrictions')
            .controller('filteringController', FilteringController);

    })();
}