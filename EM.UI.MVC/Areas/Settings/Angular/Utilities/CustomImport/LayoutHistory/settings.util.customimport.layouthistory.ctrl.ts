namespace settings.utilities {
    class SettingsUtilitiesCustomImportLayoutHistoryController implements ng.IController {
        data: CustomImportLayoutHistory[] = [];
        cImpLayoutName: string;
        isLoading: boolean = false;

        public static $inject: string[] = [
            '$uibModalInstance',
            '$scope',
            'cImpLayoutLog',
            'customImportGateway',
            'modalAlertService'
        ];

        constructor(
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly $scope: ng.IScope,
            private readonly cImpLayoutLog: CustomImportLayoutLog,
            private readonly customImportGateway: ISettingsUtilitiesCustomImportGateway,
            private readonly modalAlertService: any,
        ) {
            this.init();
        }

        private async init(): Promise<void> {
            this.modalAlertService.clearAlerts();
            this.isLoading = true;
            this.cImpLayoutName = this.cImpLayoutLog.cImpLayoutName;
            this.customImportGateway.getCustomImportLayoutHistory(this.cImpLayoutLog.connectorCompanyFileId)
                .then(result => {
                    this.data = result.data;
                }).catch(e => {
                    if(e.data)
                        this.modalAlertService.createErrorAlert(e.data);
                    else
                        this.modalAlertService.createErrorAlert("Error while getting Custom Import Layout History.");
                }).finally(async () => {
                    this.isLoading = false;
                    await this.$scope.$applyAsync();
                });
        }

        public close(): void {
            this.$uibModalInstance.close(null);
        }
    }

    (function () {
        angular.module('settings.util')
            .controller('SettingsUtilitiesCustomImportLayoutHistoryController', SettingsUtilitiesCustomImportLayoutHistoryController);
    })();
}