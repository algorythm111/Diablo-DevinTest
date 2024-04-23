namespace settings.restrictions {
    class FilteringController {

        public selectedattributeCategories: IAttributeCategory[] = [];
        filteringEntities: IFilteringEntity[] = [];
        attributeCategories: IAttributeCategory[] = [];
        staticCategories: IStaticCategory[] = [];
        newFilterName: string = "";
        selectedFilteringIndex: number = -1;
        selectedFilteringId = -1;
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

        attributeCategoryClick(attributeCategory: IAttributeCategory) {
            console.log('before attributeCategory');
            console.log(attributeCategory);
            this.getFilterAttributeValuesById(attributeCategory.attributeCategoryId);
            console.log('end attributeCategory');
        }

        staticCategoryClick(staticCategory: IStaticCategory) {
            console.log('before staticCategory');
            console.log(staticCategory);
            this.getFilterStaticCategoryValuesById(staticCategory.fieldSourceId);
            console.log('end staticCategory');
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
            let tempFilterMembers = [{ name: "", nodes: [] }];
            this.filterMembers = [];
            this.restrictionSvc.isLoading = true;
            this.filteringSvc.getFilteringEntitiyMembers(id).then((data: any) => {
                if (!data) return;
                for (let d of data) {
                    this.constructTree(d, tempFilterMembers[0]);
                }
                this.filterMembers = tempFilterMembers[0].nodes;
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
                        attributeCategoryName: e.attributeCategoryName
                    }
                });
                this.staticCategories = entities.staticattrCategory.map(e => {
                    return {
                        id: e.id,
                        fieldName: e.fieldName,
                        fieldType: e.fieldType,
                        fieldSourceId: e.fieldSourceId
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

        getFilterAttributeValuesById(attributeId) {
            this.restrictionSvc.isLoading = true;
            this.filteringSvc.getFilterAttributeValuesById(attributeId).then((data: any) => {
                console.log(data);
                //this.filteringEntities = entities.filters.map(e => {
                //    return {
                //        id: e.filterId,
                //        name: e.filterName,
                //        selected: false
                //    }
                //});
                //this.attributeCategories = entities.attrCategory.map(e => {
                //    return {
                //        attributeCategoryId: e.attributeCategoryId,
                //        attributeCategoryName: e.attributeCategoryName
                //    }
                //});
                //this.staticCategories = entities.staticattrCategory.map(e => {
                //    return {
                //        id: e.id,
                //        fieldName: e.fieldName,
                //        fieldType: e.fieldType,
                //        fieldSourceId: e.fieldSourceId
                //    }
                //});

            })
                .catch((err) => {
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }

        getFilterStaticCategoryValuesById(staticCategoryId) {
            this.restrictionSvc.isLoading = true;
            this.filteringSvc.getFilterStaticCategoryValuesById(staticCategoryId).then((data: any) => {
                console.log(data);
                //this.filteringEntities = entities.filters.map(e => {
                //    return {
                //        id: e.filterId,
                //        name: e.filterName,
                //        selected: false
                //    }
                //});
                //this.attributeCategories = entities.attrCategory.map(e => {
                //    return {
                //        attributeCategoryId: e.attributeCategoryId,
                //        attributeCategoryName: e.attributeCategoryName
                //    }
                //});
                //this.staticCategories = entities.staticattrCategory.map(e => {
                //    return {
                //        id: e.id,
                //        fieldName: e.fieldName,
                //        fieldType: e.fieldType,
                //        fieldSourceId: e.fieldSourceId
                //    }
                //});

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
                if (res.result) {
                    if (res.result.successful && res.result.errors.length == 0) {
                        let newId = res.result.createdIds[0];
                        this.filteringEntities.push({ id: newId, name: this.newFilterName, selected: false });
                        this.newFilterName = "";
                    } else {
                        let msg = res.result.errors.length > 0 ? res.result.errors.join(",") : "Error while saving!";
                        this.uiAlertsService.createErrorAlert(msg);
                    }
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
            this.filterMembersFlat = [];
            for (let m of this.filterMembers) {
                this.flattenTree(m);
            }
            this.filterMembersFlat = this.filterMembersFlat.filter((m) => {
                return m.isDirty;
            }).map((m) => {
                let { ['isDirty']: _, ...newItem } = m;
                return newItem;
            })
            this.filteringSvc.saveFilterMembers(this.selectedFilteringId, this.filterMembersFlat).then((res) => {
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