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
                action: () => null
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

        checkboxClick(event) {
            event.stopPropagation();
        }

        maskEntitySelected(id, ind) {
            if (this.selectedMaskingIndex == ind) return;
            if (this.isTabDirty) {
                this.$confirm({ text: "Changes will be lost. Do you want to save ?" }, { size: "sm" }).then(() => {
                    this.saveMaskSettings(id, ind);
                }).catch(() => {
                    this.isTabDirty = false;
                    this.loadMaskMembers(id, ind);
                });
            } else {
                this.loadMaskMembers(id, ind);
            }
        }

        loadMaskMembers(id, ind) {
            this.selectedMaskingIndex = ind;
            this.selectedMaskingId = id;
            this.maskMembers = [{ name: "", nodes: [] }];
            this.restrictionSvc.isLoading = true;
            this.maskingSvc.getMaskingEntitiyMembers(id).then((data: any) => {
                if (!data) return;
                for (let d of data) {
                    this.constructTree(d, this.maskMembers[0]);
                }
                this.maskMembers = this.maskMembers[0].nodes;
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
                });
            })
            .catch((err) => {
                this.uiAlertsService.createErrorAlert(err);
            })
            .finally(() => {
                this.restrictionSvc.isLoading = false;
            });
        }

        saveMaskEntity() {

            let companyId = this.$localStorage['companyId'];

            this.restrictionSvc.isLoading = true;
            this.maskingSvc.saveMaskEntity(this.newMaskName, companyId).then((res) => {
                if (res.result) {
                    if (res.result.successful && res.result.errors.length == 0) {
                        let newId = res.result.createdIds[0];
                        this.maskingEntities.push({ id: newId, name: this.newMaskName, selected: false });
                        this.newMaskName = "";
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

        saveMaskSettings(id = null, ind = null) {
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
                        message: 'Save successful'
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
            this.$timeout(() => {
                if (node.isSelected) this.selectChildren(node);
            }, 0);
        }

        constructTree(newMember, curMember) {
            let node = { id: newMember.memberId, name: newMember.displayName, type: newMember.memberType, isSelected: newMember.isSelected, isDirty: false, nodes: [] };
            if (!newMember.parentMemberId || newMember.parentMemberId === curMember.id) {
                curMember.nodes.push(node);
            } else {
                for (let d of curMember.nodes) {
                    this.constructTree(newMember, d);
                }
            }
        }

        selectChildren(node) {
            node.isSelected = true;
            node.isDirty = true;
            for (let n of node.nodes) {
                this.selectChildren(n);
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