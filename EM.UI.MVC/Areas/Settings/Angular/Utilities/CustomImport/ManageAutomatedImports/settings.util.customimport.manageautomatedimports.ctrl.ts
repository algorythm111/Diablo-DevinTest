namespace settings.utilities {
    class CustomImportManageAutomatedImportsController implements ng.IController {
        initialized: boolean = false;
        fileTypes: CustomImportLayoutDescriptor[] = [];
        selectedFile: CustomImportLayoutDescriptor = null;

        public static $inject: string[] = [
            'customImportGateway',
            '$uibModalInstance',
            'modalAlertService',
            '$scope',
        ];

        constructor(
            private readonly customImportGateway: ISettingsUtilitiesCustomImportGateway,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly modalAlertService: any,
            private readonly $scope: ng.IScope,
        ) {
            this.init();
        }

        private async init(): Promise<void> {
            try {
                this.modalAlertService.clearAlerts();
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

        public async ok(): Promise<void> {

            try {
                this.initialized = false;

                if (this.selectedFile.fileNameTemplate) {
                    if (!this.validateFileNameTemplate()) {
                        this.modalAlertService.createErrorAlert('File Name Template must include a name and an extension.');
                        return;
                    }
                }

                const saveResult = await this.customImportGateway.updateConnectorCompanyFileName(this.selectedFile.connectorCompanyFileId, this.selectedFile.fileNameTemplate);
                if (saveResult.successful) {
                    this.$uibModalInstance.close(saveResult);
                } else {
                    this.modalAlertService.createErrorAlert(saveResult);
                }
            } catch (e) {
                this.modalAlertService.createErrorAlert(e.data.errors[0]);
            } finally {
                this.initialized = true;
                await this.$scope.$applyAsync();
            }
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