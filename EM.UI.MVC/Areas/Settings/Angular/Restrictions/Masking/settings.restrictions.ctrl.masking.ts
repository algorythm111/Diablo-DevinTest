namespace settings.restrictions{
    class MaskingController {


        maskingEntities: IMaskingEntity[] = [];
        newMaskName: string = "";
        selectedMaskingIndex: number = -1;
        selectedMaskingId = -1;
        maskMembers: any = [];
        maskMembersFlat: any = [];
        isTabDirty: boolean = false;
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: "Save",
                action: () => this.saveMaskSettings(),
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
            "maskingSvc",
            '$localStorage',
            'uiAlertsService',
            '$timeout',
            '$confirm'
        ];

        constructor(
            private restrictionSvc: RestrictionService,
            private maskingSvc: MaskingService,
            private $localStorage: LocalStorageService,
            private uiAlertsService: uic.UiAlertsService,
            private $timeout: ng.ITimeoutService,
            private $confirm
        ) {
            this.getMaskingEntities();
        }


        get localStorage() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        stopClickEvent(event) {
            event.stopPropagation();
        }

        maskEntitySelected(id, ind) {
            if (this.selectedMaskingIndex == ind) return;
            if (this.isTabDirty) {
                this.$confirm({ text: "Do you want to save the changes?" }, { size: "sm" }).then(() => {
                    this.saveMaskSettings(id, ind);
                }).catch(() => {
                    this.isTabDirty = false;
                    this.loadMaskMembers(id, ind);
                });
            } else {
                this.loadMaskMembers(id, ind);
            }
        }

        editMaskEntity(event, mask) {
            event.stopPropagation();
            mask.underEdit = true;
            mask.editName = mask.name;
        }

        cancelEdit(event, mask) {
            event.stopPropagation();
            mask.underEdit = false;
        }

        loadMaskMembers(id, ind) {
            this.selectedMaskingIndex = ind;
            this.selectedMaskingId = id;
            let tempMaskMembers = [{ name: "", nodes: [] }];
            this.maskMembers = [];
            this.restrictionSvc.isLoading = true;
            this.maskingSvc.getMaskingEntitiyMembers(id).then((data: any) => {
                if (!data) return;
                for (let d of data) {
                    this.constructTree(d, tempMaskMembers[0]);
                }
                this.maskMembers = tempMaskMembers[0].nodes;
                })
            .catch((err) => {
                this.uiAlertsService.createErrorAlert(err);
            })
            .finally(() => {
                this.restrictionSvc.isLoading = false;
            });
        }
        
        getMaskingEntities() {
            this.restrictionSvc.isLoading = true;
            this.maskingSvc.getMaskingEntities().then((entities: any) => {
                this.maskingEntities = entities.map(e => {
                    return {
                        id: e.maskId,
                        name: e.maskName,
                        selected: false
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

        saveMaskEntity() {
            this.uiAlertsService.clearAlerts();
            let companyId = this.$localStorage['companyId'];

            this.restrictionSvc.isLoading = true;
            this.maskingSvc.saveMaskEntity(this.newMaskName, companyId).then((res) => {
                if (res.result) {
                    if (res.result.successful && res.result.errors.length == 0) {
                        let newId = res.result.createdIds[0];
                        this.maskingEntities.unshift({
                            id: newId,
                            name: this.newMaskName,
                            selected: false
                        });
                        if (this.selectedMaskingIndex > 0) this.selectedMaskingIndex += 1;
                        this.newMaskName = "";
                        this.uiAlertsService.addNewAlert({
                            type: 'success',
                            message: 'Created Successfully'
                        });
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

        deleteMaskEntities() {
            this.uiAlertsService.clearAlerts();
            this.$confirm({ text: "Are you sure you want to delete selected entities?" }, { size: "sm" }).then(() => {
                let maskIds = this.maskingEntities.filter((m) => m.selected).map((m) => m.id);
                this.restrictionSvc.isLoading = true;
                this.maskingSvc.deleteMaskEntities(maskIds).then((res) => {
                    this.selectedMaskingIndex = -1;
                    this.selectedMaskingId = -1;
                    this.maskMembers = [];
                    this.maskingEntities = [];
                    this.isTabDirty = false;
                    this.getMaskingEntities();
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

        updateMaskEntity(event, mask) {
            this.uiAlertsService.clearAlerts();
            event.stopPropagation();
            this.restrictionSvc.isLoading = true;
            let oldName = mask.name;
            mask.name = mask.editName;
            this.maskingSvc.updateMaskEntity(mask).then((res) => {
                if (res.result) {
                    if (res.result.successful && res.result.errors.length == 0) {
                        mask.underEdit = false;

                        this.uiAlertsService.addNewAlert({
                            type: 'success',
                            message: 'Updated Successfully'
                        });

                    } else {
                        mask.name = oldName;
                        let msg = res.result.errors.length > 0 ? res.result.errors.join(",") : "Error while saving!";
                        this.uiAlertsService.createErrorAlert(msg);
                    }
                }
            })
            .catch((err) => {
                mask.name = oldName;
                this.uiAlertsService.createErrorAlert(err);
            })
            .finally(() => {
                this.restrictionSvc.isLoading = false;
            });
        }

        saveMaskSettings(id = null, ind = null) {
            this.uiAlertsService.clearAlerts();
            this.restrictionSvc.isLoading = true;
            this.maskMembersFlat = [];
            for (let m of this.maskMembers) {
                this.flattenTree(m);
            }
            this.maskMembersFlat = this.maskMembersFlat.filter((m) => {
                return m.isDirty;
            }).map((m) => {
                let { ['isDirty']: _, ...newItem } = m;
                return newItem;
            })
            this.maskingSvc.saveMaskMembers(this.selectedMaskingId, this.maskMembersFlat).then((res) => {
                if (res.data.successful) {
                    this.uiAlertsService.addNewAlert({
                        type: 'success',
                        message: 'Updated Successfully'
                    });
                    this.isTabDirty = false;
                    if (id && ind) {
                        this.loadMaskMembers(id, ind);
                    } else {
                        for (let m of this.maskMembers) {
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

        delimitMaskName() {
            if (this.newMaskName.length > 50) {
                this.newMaskName = this.newMaskName.slice(0, 50);
            }
        }

        nodeSelected(node) {
            this.isTabDirty = true;
            node.isDirty = true;
        }

        constructTree(newMember, curMember) {
            let node = { id: newMember.memberId, name: newMember.displayName, type: newMember.memberType, isSelected: newMember.isSelected, isDirty: false, parentId: newMember.parentMemberId, preventSelect: false, isChildrenSelectable: newMember.isChildrenSelectable, nodes: [] };
            if (!newMember.parentMemberId) {
                curMember.nodes.push(node);
            } else if (newMember.parentMemberId === curMember.id) {
                node.preventSelect = !curMember.isChildrenSelectable;
                curMember.nodes.push(node);
            } else {
                for (let d of curMember.nodes) {
                    this.constructTree(newMember, d);
                }
            }
        }

        flattenTree(node) {
            this.maskMembersFlat.push({ memberId: node.id, displayName: node.name, memberType: node.type, isSelected: node.isSelected, isDirty: node.isDirty });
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
            .controller('maskingController', MaskingController);

    })();
}