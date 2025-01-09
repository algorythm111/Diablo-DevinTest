namespace admin.status {
    class StatusCustomImportModalController {

        initialized: boolean = false;
        fileTypes: settings.utilities.CustomImportLayoutDescriptor[] = [];
        selectedFileId: any = null;
        loadedFile: Uint8Array = null;
        actionType = settings.utilities.Action;
        selectedActionType: settings.utilities.Action = this.actionType.Validate;
        cImpLayoutEditModalTemplate: string;
        protocol: any;
        host:any;

        // Injection notation needed for proper minification
        public static $inject: string[] = [
            "$scope",
            "statusGateway",
            "$uibModalInstance",
            "$location",
            "$uibModal", 
            "uiAlertsService"
        ];

        constructor(
            private readonly $scope: ng.IScope,
            private readonly statusGateway,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly $location: ng.ILocationService,
            private readonly $uibModal,
            private readonly uiAlertsService
        ) {
            this.init();
        }

        //#region Methods: Public
        public ok(): void {
            var returnObj = {
                layoutId: this.fileTypes.find(ft => ft.cImpLayoutId === this.selectedFileId.cImpLayoutId).cImpLayoutId,
                actionType: this.selectedActionType,
                file: this.loadedFile
            } as settings.utilities.ImportFileInfo;
            this.$uibModalInstance.close(returnObj);
        }

        public cancel(): void {
            this.$uibModalInstance.dismiss();
        }
        public openCImpLayoutModifyModal(): void {
            var modalInstance = this.$uibModal.open({
                templateUrl: this.cImpLayoutEditModalTemplate,
                controller: 'cImpLayoutModifyModalController',
                controllerAs: 'ctrl',
                size: 'bulk-edit',
                backdrop: 'static',
                keyboard: false,
                scope: this.$scope,
                // feed these into the controller
                resolve: {
                    cImplog: {
                        layoutId: this.selectedFileId.cImpLayoutId,
                        fileTypeId: this.fileTypes.find(ft => ft.cImpLayoutId === this.selectedFileId.cImpLayoutId).fileTypeId,
                        layoutName: this.fileTypes.find(ft => ft.cImpLayoutId === this.selectedFileId.cImpLayoutId).name,
                        actionType: this.selectedActionType
                    }
                }
            });
            modalInstance.result.then((result)=> {
                if (result) {
                    var prevLayoutIndex =
                        this.fileTypes.findIndex(ft => ft.cImpLayoutId === this.selectedFileId.cImpLayoutId);
                    if (prevLayoutIndex > -1) {
                        this.fileTypes[this.fileTypes.findIndex(ft => ft.cImpLayoutId ===
                                this.selectedFileId.cImpLayoutId)].cImpLayoutId =
                            result.createdIds[0];
                        this.selectedFileId =
                            this.fileTypes[this.fileTypes.findIndex(ft => ft.cImpLayoutId === result.createdIds[0])];
                    }
                }
                return;
            });
        }
        public deleteLayout(): void {
            var deleteCImpLayoutPromise = this.statusGateway.deleteCustomImportLayout(this.selectedFileId.cImpLayoutId);
            deleteCImpLayoutPromise.then(() => {
                this.uiAlertsService.success("Layout Deleted Successfully");
                this.$uibModalInstance.dismiss();
            });
        }
        //#endregion

        //#region Methods: Private
        private init(): void {
            var fileTypesPromise = this.statusGateway.getCustomImportLayouts();
            fileTypesPromise.then((result) => {
                this.fileTypes = result.value;
                this.selectedFileId = this.fileTypes[0];
                this.initialized = true;
                this.protocol = this.$location.protocol();
                this.host = this.$location.host();
                this.cImpLayoutEditModalTemplate = this.protocol + "://" + this.host + "/em/Areas/Administration/Angular/Status/admin.status.modal.modifycimplayout.html";
            });
        }
        //#endregion
    }

    (function () {
        angular.module('admin.status')
            .controller('StatusCustomImportModalController', StatusCustomImportModalController);
    })();
}