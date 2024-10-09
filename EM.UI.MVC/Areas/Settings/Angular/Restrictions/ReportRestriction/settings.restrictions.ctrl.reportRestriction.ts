namespace settings.restrictions {
    class ReportRestrictionController {
        newReportRestrictionName: string = "";
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: "Save",
                action: () => this.saveReportRestrictionMembers(),
                disabled: false,
            },
            {
                displayName: "",
                action: () => null,
                hide: true
            }
        ];

        public static readonly $inject = [
            "restrictionSvc",
            "reportRestrictionSvc",
            '$localStorage',
            'uiAlertsService',
            '$timeout',
            '$confirm'
        ];
        reportRestrictions: IReportRestrictionEntity[] = [];
        isTabDirty: boolean = false;
        selectedReportRestrictionIndex: number = -1;
        selectedReportRestrictionId = -1;
        restrictionMembers: any = [];
        reportRestrictionMembersFlat: any[];
        constructor(
            private restrictionSvc: RestrictionService,
            private reportRestrictionSvc: ReportRestrictionService,
            private $localStorage: LocalStorageService,
            private uiAlertsService: uic.UiAlertsService,
            private $timeout: ng.ITimeoutService,
            private $confirm
        ) {
            this.getReportRestrictions();
        }

        get localStorage() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        stopClickEvent(event) {
            event.stopPropagation();
        }

        editReportRestriction(event, reportRestriction) {
            event.stopPropagation();
            reportRestriction.underEdit = true;
            reportRestriction.editName = reportRestriction.name;
        }

        cancelEdit(event, restriction) {
            event.stopPropagation();
            restriction.underEdit = false;
        }

        getReportRestrictions() {
            this.restrictionSvc.isLoading = true;
            this.reportRestrictionSvc.getReportRestrictions().then((entities: any) => {
                this.reportRestrictions = entities.map(e => {
                    return {
                        id: e.restrictionId,
                        name: e.restrictionName,
                        selected: false,
                        isDeleted: "N"
                    }
                }).sort((a, b) => a.name.toLowerCase().localeCompare(b.name.toLowerCase()));
            })
                .catch((err) => {
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }

        delimitReportRestrictionName() {
            if (this.newReportRestrictionName.length > 50) {
                this.newReportRestrictionName = this.newReportRestrictionName.slice(0, 50);
            }
        }

        saveReportRestriction() {
            this.uiAlertsService.clearAlerts();
            this.restrictionSvc.isLoading = true;
            this.reportRestrictionSvc.saveReportRestriction(this.newReportRestrictionName).then((res) => {
                if (res) {
                    if (res.successful && res.errors.length == 0) {
                        let newId = res.createdIds[0];
                        this.reportRestrictions.unshift({
                            id: newId,
                            name: this.newReportRestrictionName,
                            selected: false,
                            isDeleted: "N"
                        });
                        if (this.selectedReportRestrictionIndex > 0) this.selectedReportRestrictionIndex += 1;
                        this.newReportRestrictionName = "";
                        this.uiAlertsService.success(`Created Successfully`);
                    } else {
                        let msg = res.errors.length > 0 ? res.errors.join(",") : "Error while saving!";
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

        saveReportRestrictionMembers(id = null, ind = null) {
            this.uiAlertsService.clearAlerts();
            this.restrictionSvc.isLoading = true;
            this.reportRestrictionMembersFlat = [];
            for (let m of this.restrictionMembers) {
                this.flattenTree(m);
            }
            this.reportRestrictionMembersFlat = this.reportRestrictionMembersFlat.filter((m) => {
                return (m.isCategorySelected || m.isSubCategorySelected || m.isReportSelected);
            }).map((m) => {
                let { ['isDirty']: _, ...newItem } = m;
                return newItem;
            })
            this.reportRestrictionSvc.saveReportRestrictionMembers(this.reportRestrictionMembersFlat, this.selectedReportRestrictionId).then((res) => {
                if (res.successful) {
                    this.uiAlertsService.addNewAlert({
                        type: 'success',
                        message: 'Updated Successfully'
                    });
                    this.isTabDirty = false;
                    if (id && ind) {
                        this.loadReportRestrictions(id, ind);
                    } else {
                        for (let m of this.restrictionMembers) {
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

        deleteReportRestrictions() {
            this.uiAlertsService.clearAlerts();
            this.$confirm({ text: "Are you sure you want to delete selected restrictions?" }, { size: "sm" }).then(() => {
            let reportRestrictionIds = this.reportRestrictions.filter((m) => m.selected).map((m) => m.id);
            this.restrictionSvc.isLoading = true;
            this.reportRestrictionSvc.deleteReportRestrictions(reportRestrictionIds).then((res) => {
                if (res.successful && res.errors.length == 0) {
                    this.uiAlertsService.success(`Deleted Successfully`);
                } else {
                    let msg = res.errors.length > 0 ? res.errors.join(",") : "Error while saving!";
                    this.uiAlertsService.createErrorAlert(msg);
                }
            })
                .catch((err) => {
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.selectedReportRestrictionIndex = -1;
                    this.selectedReportRestrictionId = -1;
                    this.restrictionMembers = [];
                    this.reportRestrictions = [];
                    this.isTabDirty = false;
                    this.getReportRestrictions();
                    this.restrictionSvc.isLoading = false;
                });
            });
        }

        updateReportRestriction(event, restriction) {
            this.uiAlertsService.clearAlerts();
            event.stopPropagation();
            this.restrictionSvc.isLoading = true;
            let oldName = restriction.name;
            restriction.name = restriction.editName;
            this.reportRestrictionSvc.updateReportRestriction(restriction).then((res) => {
                if (res) {
                    if (res.successful && res.errors.length == 0) {
                        restriction.underEdit = false;
                        this.uiAlertsService.success(`Updated Successfully`);
                    } else {
                        restriction.name = oldName;
                        let msg = res.errors.length > 0 ? res.errors.join(",") : "Error while saving!";
                        this.uiAlertsService.createErrorAlert(msg);
                    }
                }
            })
                .catch((err) => {
                    restriction.name = oldName;
                    this.uiAlertsService.createErrorAlert(err);
                })
                .finally(() => {
                    this.restrictionSvc.isLoading = false;
                });
        }

        nodeSelected(node) { 
            this.isTabDirty = true;
            node.isDirty = true;
        }

        flattenTree(node) {
            this.reportRestrictionMembersFlat.push({
                restrictionId: this.selectedReportRestrictionId,
                isCategory: node.isCategory,
                isSubCategory: node.isSubCategory,
                isCategorySelected: node.isCategory && (node.isSelected || node.isSelected == null),
                isSubCategorySelected: node.isSubCategory && (node.isSelected == null || node.isSelected),
                categoryId: node.isCategory || node.isSubCategory ? (node.isCategory ? node.id : node.parentId) : node.parent.parentId,
                subCategoryId: node.isSubCategory ? node.id : node.parentId,
                parentId: node.parentId,
                isDirty: node.isDirty,
                reportCode: node.reportCode,
                isReportSelected: !node.isCategory && !node.isSubCategory && (node.isSelected || node.isSelected == null),
                includeAllSubCategories: node.isCategory && node.isSelected,
                includeAllReports: node.isSubCategory && node.isSelected
            });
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

        reportRestrictionSelected(id, ind) {
            if (this.selectedReportRestrictionIndex == ind) return;
            if (this.isTabDirty) {
                this.$confirm({ text: "Do you want to save the changes?" }, { size: "sm" }).then(() => {
                    this.saveReportRestrictionMembers(id, ind);
                }).catch(() => {
                    this.isTabDirty = false;
                    this.loadReportRestrictions(id, ind);
                });
            } else {
                this.loadReportRestrictions(id, ind);
            }
        }

        loadReportRestrictions(id, ind) {
            this.selectedReportRestrictionIndex = ind;
            this.selectedReportRestrictionId = id;
            this.restrictionMembers = [];
            this.restrictionSvc.isLoading = true;
            this.reportRestrictionSvc.getRestrictionMembers(id).then((data: any) => {
                if (!data) return;
                var list = [];
                for (let d of data) {
                    if (d.subCategories) {
                        let nodes = [];
                        let category = {
                            id: d.categoryId, name: d.categoryName, parentId: null, parent: null, isDirty: false, nodes: null, isCategory: true,
                            isSelected: false
                        };
                        for (let s of d.subCategories) {
                            let reports = [];
                            let subcategory = {
                                id: s.categoryId, name: s.categoryName, parent: category, parentId: s.parentId, isDirty: false, nodes: null, isSubCategory: true,
                                isSelected: s.isSelected == "Y" ? true : false
                            };
                            if (s.subCategories) {
                                for (let r of s.subCategories) {
                                    reports.push({
                                        id: r.reportCode, reportCode: r.reportCode, name: r.categoryName, isSelected: r.isSelected == "Y" ? true : false, parent: subcategory, parentId: r.parentId, isDirty: false, nodes: []
                                    });
                                }
                            }
                            subcategory.nodes = reports;
                            nodes.push(subcategory);
                        }
                        category.nodes = nodes;
                        list.push(category);
                    }
                }

                this.restrictionMembers = list;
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
            .controller('reportRestrictionController', ReportRestrictionController);

    })();
} 