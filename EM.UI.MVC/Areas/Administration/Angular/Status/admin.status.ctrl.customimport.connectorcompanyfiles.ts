namespace admin.status {
    class CustomImportConnectorCompanyFileController {
        initialized: boolean = false;
        fileTypes: settings.utilities.CustomImportLayoutDescriptor[] = [];
        selectedFile: settings.utilities.CustomImportLayoutDescriptor = null;

        public static $inject: string[] = [
            "statusGateway",
            "$uibModalInstance",
            "uiAlertsService"
        ];

        constructor(
            private readonly statusGateway,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly uiAlertsService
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
            this.statusGateway.updateConnectorCompanyFileName(this.selectedFile.connectorCompanyFileId, this.selectedFile.templateFileName)
                .then((result: ISaveResult) => {
                    
                    this.$uibModalInstance.close(result);
                })
                .catch(function (error) {
                    this.uiAlertsService.createErrorAlert(error);
                })
                .finally(function () {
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