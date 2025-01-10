namespace admin.status {
    class StatusCustomImportModalController {

        initialized: boolean = false;
        fileTypes: settings.utilities.CustomImportLayoutDescriptor[] = [];
        selectedFileId: number = null;
        loadedFile: Uint8Array = null;
        actionType = settings.utilities.Action;
        selectedActionType: settings.utilities.Action = this.actionType.Validate;
        fileName: string;

        // Injection notation needed for proper minification
        public static $inject: string[] = [
            "statusGateway",
            "$uibModalInstance",
            "$scope"
        ];

        constructor(
            private readonly statusGateway,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly $scope: ng.IScope
        ) {
            this.init();
            this.setupFileWatcher();
        }

        //#region Methods: Public
        public ok(): void {
            var returnObj = {
                layoutId: this.fileTypes.find(ft => ft.cImpLayoutId === this.selectedFileId).cImpLayoutId,
                actionType: this.selectedActionType,
                fileContent: Array.from(this.loadedFile),
                fileName: this.fileName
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

        private setupFileWatcher(): void {
            this.$scope.$watch(() => this.loadedFile, (newVal) => {
                if (newVal) {
                    const fileInput = document.getElementById('file-upload') as HTMLInputElement;
                    if (fileInput && fileInput.files.length > 0) {
                        this.fileName = fileInput.files[0].name;
                    }
                }
            });
        }
        //#endregion
    }

    (function () {
        angular.module('admin.status')
            .controller('StatusCustomImportModalController', StatusCustomImportModalController);
    })();
}