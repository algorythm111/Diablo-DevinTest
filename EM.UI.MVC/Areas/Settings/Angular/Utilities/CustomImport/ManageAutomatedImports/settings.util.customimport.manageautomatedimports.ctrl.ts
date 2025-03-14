namespace settings.utilities {
    class CustomImportManageAutomatedImportsController implements ng.IController {
        initialized: boolean = false;
        fileTypes: CustomImportLayoutDescriptor[] = [];
        selectedFile: CustomImportLayoutDescriptor = null;

        public static $inject: string[] = [
            'customImportGateway',
            '$uibModalInstance',
            'modalAlertService',
            'uiAlertsService',
            '$scope',
        ];

        constructor(
            private readonly customImportGateway: ISettingsUtilitiesCustomImportGateway,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly modalAlertService: any,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $scope: ng.IScope,
        ) {
            this.init();
        }

        private async init(): Promise<void> {
            try {
                this.initialized = false;
                this.fileTypes = (await this.customImportGateway.getCustomImportLayouts()).value;
                this.selectedFile = this.fileTypes[0];
            } catch (e) {
                this.modalAlertService.createErrorAlert(e);
            } finally {
                this.initialized = true;
                await this.$scope.$applyAsync();
            }
        }

        public ok(): void {
            if (!this.validateFileNameTemplate()) {
                this.modalAlertService.createErrorAlert('File Name Template must include a name and an extension.');
                return;
            }

            this.initialized = false;
            var savePromise = this.customImportGateway.updateConnectorCompanyFileName(this.selectedFile.connectorCompanyFileId, this.selectedFile.fileNameTemplate);

            savePromise.then((result: ISaveResult) => {
                if (result.successful) {
                    this.uiAlertsService.addNewAlert({ type: 'success', message: 'Template name has been saved successfully' });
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
        angular.module('settings.util')
            .controller('CustomImportManageAutomatedImportsController', CustomImportManageAutomatedImportsController);
    })();
}