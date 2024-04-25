namespace settings.restrictions {
    class FilteringController {

        private filterDto: IFieldLevelRestrictionFilter = {} as IFieldLevelRestrictionFilter;
        private isTabDirty: boolean = false;

        public filteringEntities: IFilteringEntity[] = [];
        public attributeCategories: IAttributeCategory[] = [];
        public staticCategories: IStaticCategory[] = [];
        public newFilterName: string = "";
        public selectedFilteringIndex: number = -1;
        public selectedFilteringId = -1;
        public selectedAttributeFilteringIndex: number = -1;
        public selectedStaticFilteringIndex: number = -1;
        public actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: "Save",
                action: () => this.saveFilterSettings(),
                disabled: false,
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

        private loadFilterMembers(id, ind) {
            this.selectedFilteringIndex = ind;
            this.selectedFilteringId = id;
            this.restrictionSvc.isLoading = true;


            let FilteringEntitiyMembersPromise = this.filteringSvc.getFilteringEntitiyMembers(id);

            this.$q.all([FilteringEntitiyMembersPromise])
                .then(p => {
                    this.filterDto = p[0];
                    console.log(this.filterDto);
                }).catch((err) => {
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
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }

        private getFilterAttributeValuesById(attributeCategory: IAttributeCategory, filterId: number) {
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

        private getFilterStaticCategoryValuesById(staticCategory: IStaticCategory, filterId: number) {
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

        public saveFilterEntity() {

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

        private saveFilterSettings(id = null, ind = null) {
            this.restrictionSvc.isLoading = true;
            let lstPartcipantattributeval = [] as IFieldLevelRestrictionFilterParAttributesDTO[];
            let fieldValues = [] as IFieldLevelRestrictionFilterFieldValuesDTO[];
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
                        fieldId: selected.fieldId,
                        isSelected: true,
                        fieldValueId: selected.fieldValue
                    } as IFieldLevelRestrictionFilterFieldValuesDTO;
                    fieldValues.push(value)
                }
            }

            this.filterDto.lstFieldValues.forEach(x => {
                console.log(x);
                let selected = fieldValues.find(y => y.fieldId === x.fieldId
                    && y.fieldValueId === x.fieldValueId);
                if (selected) {
                    selected.id = x.id;
                }
                else
                    x.isSelected = false;
            });

            this.filterDto.lstPartcipantattributeval = lstPartcipantattributeval;
            this.filterDto.lstFieldValues = fieldValues;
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