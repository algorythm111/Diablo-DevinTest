namespace admin.status {
    class StatusCustomImportModalController {

        initialized: boolean = false;
        fileTypes: settings.utilities.CustomImportLayoutDescriptor[] = [];
        selectedFile: settings.utilities.CustomImportLayoutDescriptor = null;
        loadedFile: Uint8Array = null;
        actionType = settings.utilities.Action;
        isValidateForErrorsOnlyDisabled: boolean = true;
        isImportIfNoErrorsDisabled: boolean = true;
        isImportSkippingErrorDisabled: boolean = true;
        selectedActionType: settings.utilities.Action = null;
        fileName: string;
        cImpLayoutEditModalTemplate: string;
        protocol: any;
        host:any;

        // Injection notation needed for proper minification
        public static $inject: string[] = [
            "$scope",
            "statusGateway",
            "$uibModalInstance",
            "modalAlertService",
            "$location",
            "$uibModal", 
            "uiAlertsService"
        ];

        constructor(
            private readonly $scope: ng.IScope,
            private readonly statusGateway,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly modalAlertService,
            private readonly $location: ng.ILocationService,
            private readonly $uibModal,
            private readonly uiAlertsService
        ) {
            this.init();
            this.setupFileWatcher();
        }

        //#region Methods: Public
        public ok(): void {
            var returnObj = {
                layoutId: this.fileTypes.find(ft => ft.cImpLayoutId === this.selectedFile?.cImpLayoutId).cImpLayoutId,
                actionType: this.selectedActionType,
                fileContent: this.loadedFile,
                fileName: this.fileName,
                connectorCompanyFileId: this.selectedFile?.connectorCompanyFileId
            } as settings.utilities.ImportFileInfo;
            this.modalAlertService.clearAlerts();
            this.$uibModalInstance.close(returnObj);
        }

        public cancel(): void {
            this.modalAlertService.clearAlerts();
            this.$uibModalInstance.dismiss();
        }

        public openCImpLayoutModifyModal(): void {
            const fileType = this.fileTypes.find(ft => ft.cImpLayoutId === this.selectedFile.cImpLayoutId);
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
                        layoutId: this.selectedFile.cImpLayoutId,
                        actionType: this.selectedActionType,
                        fileType: fileType,
                    }
                }
            });
            modalInstance.result.then((result) => {
                this.modalAlertService.clearAlerts();
                if (result) {                    
                    var prevLayoutIndex =
                        this.fileTypes.findIndex(ft => ft.cImpLayoutId === this.selectedFile.cImpLayoutId);
                    if (prevLayoutIndex > -1) {
                        this.fileTypes[this.fileTypes.findIndex(ft => ft.cImpLayoutId ===
                                this.selectedFile.cImpLayoutId)].cImpLayoutId =
                            result.createdIds[0];
                        this.selectedFile =
                            this.fileTypes[this.fileTypes.findIndex(ft => ft.cImpLayoutId === result.createdIds[0])];
                        this.modalAlertService.addNewAlert({ type: "success", message: "Layout Modified Successfully." });
                    }
                }
                return;
            });
        }

        public deleteLayout(): void {
            var deleteCImpLayoutPromise = this.statusGateway.deleteCustomImportLayout(this.selectedFile.cImpLayoutId);
            deleteCImpLayoutPromise.then((result) => {
                if (result && result.successful) {
                    this.uiAlertsService.success("Layout Deleted Successfully");
                    this.modalAlertService.clearAlerts();
                    this.$uibModalInstance.dismiss();
                }
                else {
                    this.modalAlertService.clearAlerts();
                    this.showAlerts(result.errors);
                    this.$uibModalInstance.dismiss();
                }
            });
        }

        public selectedFileChange(): void {
            this.selectedActionType = null;
            const { configs } = this.selectedFile;
            const validateForErrorsOnlyConfig = configs.find(c => c.configCode === settings.utilities.FileTypeConfigCode.ValidateForErrorsOnlyAction);
            this.isValidateForErrorsOnlyDisabled = !validateForErrorsOnlyConfig || !validateForErrorsOnlyConfig.enabled;
            const importIfNoErrorsConfig = configs.find(c => c.configCode === settings.utilities.FileTypeConfigCode.ImportIfNoErrorsAction);
            this.isImportIfNoErrorsDisabled = !importIfNoErrorsConfig || !importIfNoErrorsConfig.enabled;
            const importSkippingErrorsConfig = configs.find(c => c.configCode === settings.utilities.FileTypeConfigCode.ImportSkippingErrorsAction);
            this.isImportSkippingErrorDisabled = !importSkippingErrorsConfig || !importSkippingErrorsConfig.enabled;
        }

        //#endregion

        //#region Methods: Private
        private showAlerts(errors: string[]): void {
            errors.forEach(error => {
                this.uiAlertsService.createErrorAlert(error)
            });
        }

        private init(): void {
            var fileTypesPromise = this.statusGateway.getCustomImportLayouts();
            fileTypesPromise.then((result) => {
                this.fileTypes = result.value;
                this.selectedFile = this.fileTypes[0];
                this.selectedFileChange();
                this.initialized = true;
                this.protocol = this.$location.protocol();
                this.host = this.$location.host();
                this.cImpLayoutEditModalTemplate = this.protocol + "://" + this.host + "/em/Areas/Administration/Angular/Status/admin.status.modal.modifycimplayout.html";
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