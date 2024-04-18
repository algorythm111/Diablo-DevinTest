namespace settings.restrictions {
    class MaskingController {


        maskingEntities: IMaskingEntity[] = [];
        newMaskName: string = "";
        selectedMaskingIndex: number = -1;
        maskMembers: any = [
            //{ name: "Node", nodes: [{ name: "test", nodes: [{ name: "test2", nodes: [] }] }, { name: "test", nodes: [{ name: "test2", nodes: [] }] }], isOpen: true }
        ];

        public static readonly $inject = [
            "restrictionSvc",
            '$localStorage',
            'uiAlertsService'
        ];

        constructor(
            private restrictionSvc: RestrictionService,
            private $localStorage: LocalStorageService,
            private uiAlertsService: uic.UiAlertsService
        ) {
            this.getMaskingEntities();
        }


        get localStorage() {
            return (this.$localStorage['userProfileLocal'] || {}) as UserProfileLocalStorage;
        }

        checkboxClick(event) {
            event.stopPropagation();
        }

        loadMaskMembers(id, ind) {
            if (this.selectedMaskingIndex == ind) return;
            this.selectedMaskingIndex = ind;
            this.restrictionSvc.isLoading = true;
            this.restrictionSvc.getMaskingEntitiyMembers(id).then((data: any) => {
                    if (!data) return;
                    for (let d of data) {
                        this.constructTree(d, null);
                    } 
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
            this.restrictionSvc.getMaskingEntities().then((entities: any) => {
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
            this.restrictionSvc.saveMaskEntity(this.newMaskName, companyId).then((res) => {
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

        constructTree(newMember, curMember) {
            
        }
    }

    (function () {
        angular.module('settings.restrictions')
            .controller('maskingController', MaskingController);

    })();
}