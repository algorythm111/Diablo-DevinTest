namespace admin.status {
    class StatusCustomImportModalController {

        initialized: boolean = false;
        fileTypes: settings.utilities.CustomImportLayoutDescriptor[] = [];
        selectedFileId: number = null;
        loadedFile: Uint8Array = null;
        actionType = settings.utilities.Action;
        selectedActionType: settings.utilities.Action = this.actionType.Validate;

        // Injection notation needed for proper minification
        public static $inject: string[] = [
            "statusGateway",
            "$uibModalInstance"
        ];

        constructor(
            private readonly statusGateway,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
        ) {
            this.init();
        }

        //#region Methods: Public
        public ok(): void {
            var returnObj = {
                layoutId: this.fileTypes.find(ft => ft.cImpLayoutId === this.selectedFileId).cImpLayoutId,
                actionType: this.selectedActionType,
                file: this.loadedFile
            } as settings.utilities.ImportFileInfo;
            this.$uibModalInstance.close(returnObj);
        }

        public cancel(): void {
            this.$uibModalInstance.dismiss();
        }
        //#endregion

        //#region Methods: Private
        private init(): void {
            var fileTypesPromise = this.statusGateway.getCustomImportLayouts();
            fileTypesPromise.then((result) => {
                this.fileTypes = result.value;
                this.selectedFileId = this.fileTypes[0].cImpLayoutId;
                this.initialized = true;
            });
        }
        //#endregion
    }

    (function () {
        angular.module('admin.status')
            .controller('StatusCustomImportModalController', StatusCustomImportModalController);
    })();
}