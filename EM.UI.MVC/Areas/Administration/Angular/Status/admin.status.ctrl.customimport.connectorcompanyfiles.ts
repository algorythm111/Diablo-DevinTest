namespace admin.status {
    class CustomImportConnectorCompanyFileController {
        initialized: boolean = false;
        fileTypes: settings.utilities.CustomImportLayoutDescriptor[] = [];
        selectedFile: settings.utilities.CustomImportLayoutDescriptor = null;

        public static $inject: string[] = [
            "statusGateway",
            "$uibModalInstance",
            "modalAlertService",
            "uiAlertsService"
        ];

        constructor(
            private readonly statusGateway,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly modalAlertService,
            private readonly uiAlertsService: uic.UiAlertsService
        ) {
            this.init();
        }

        private init(): void {
            var fileTypesPromise = this.statusGateway.getCustomImportLayouts();
            fileTypesPromise.then((result) => {
                this.fileTypes = result.value;
                this.selectedFile = this.fileTypes[0];
                this.initialized = true;
            });
        }

        public ok(): void {
            if (!this.validateFileNameTemplate()) {
                this.modalAlertService.createErrorAlert("File Name Template must include a name and an extension.");
                return;
            }

            this.initialized = false;
            var savePromise = this.statusGateway.updateConnectorCompanyFileName(this.selectedFile.connectorCompanyFileId, this.selectedFile.fileNameTemplate);

            savePromise.then((result: ISaveResult) => {
                if (result.successful) {
                    this.uiAlertsService.addNewAlert({ type: "success", message: "Template name has been saved successfully" });
                    this.$uibModalInstance.close();
                }
            }).catch(error => {
                this.modalAlertService.createErrorAlert(error.data.errors[0]);
            }).finally(() => {
                this.initialized = true;
            });
        }

        public cancel(): void {
            this.$uibModalInstance.dismiss();
        }

        private validateFileNameTemplate(): boolean {
            const regex = /^[^\\\/:*?"<>|]+\.[^\\\/:*?"<>|]+$/;
            const templateWithoutPlaceholders = this.selectedFile.fileNameTemplate.replace(/%[^%]+%/g, 'placeholder');
            return regex.test(templateWithoutPlaceholders);
        }
    }
    (function () {
        angular.module('admin.status')
            .controller('CustomImportConnectorCompanyFileController', CustomImportConnectorCompanyFileController);
    })();
}