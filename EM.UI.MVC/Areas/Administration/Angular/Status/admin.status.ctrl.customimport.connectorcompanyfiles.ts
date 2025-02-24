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
            this.initialized = false;
            var savePromise = this.statusGateway.updateConnectorCompanyFileName(this.selectedFile.connectorCompanyFileId, this.selectedFile.templateFileName);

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
    }
    (function () {
        angular.module('admin.status')
            .controller('CustomImportConnectorCompanyFileController', CustomImportConnectorCompanyFileController);
    })();
}