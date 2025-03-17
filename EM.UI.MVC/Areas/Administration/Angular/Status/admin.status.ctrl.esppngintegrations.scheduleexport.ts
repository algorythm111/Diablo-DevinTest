namespace admin.status {
    class AdminStatusEsppNGIntegrationsScheduleExportModalController implements ng.IController {

        asOfDate: Date;
        exportType: string;
        isLoading: boolean;
        purchaseDate: Date;
        ticker: string;
        connectorCompanyFiles: ConnectorCompanyFile[];
        selectedFileType: ConnectorCompanyFile;
        tickers: string[];
        includeCorrection: boolean;

        public static readonly $inject = [
            'statusGateway',
            '$q',
            '$scope',
            '$uibModalInstance',
            'profile',
            'uiAlertsService',
        ];

        constructor(
            private statusGateway: any,
            private $q: IQService,
            private $scope: ng.IScope,
            private $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private profile: any,
            private uiAlertsService: uic.UiAlertsService
        ) {
            this.isLoading = true;
            this.selectedFileType;
            this.asOfDate = new Date(this.profile.exportNextAsOfDate);
            this.exportType = '';
            this.purchaseDate = null;
            this.ticker = '';
            this.includeCorrection = false;
            this.connectorCompanyFiles = [];
            this.init().then().finally(async () => {
                this.isLoading = false;
                await this.$scope.$applyAsync();
            });
        }

        private async init(): Promise<void> {
            try {
                const getConnectorCompanyFilesPromise = this.statusGateway.getEsppNGConnectorCompanyFiles(this.profile.connectorId);
                const tickersPromise = this.statusGateway.getTickers();
                const [getConnectorCompanyFilesResult, tickers] = await this.$q.all([getConnectorCompanyFilesPromise, tickersPromise]);
                this.connectorCompanyFiles = getConnectorCompanyFilesResult.data;
                this.tickers = ['', ...tickers.data];
                this.selectedFileType = this.connectorCompanyFiles[0];
                this.includeCorrection = false;
            } catch (e) {
                this.uiAlertsService.createErrorAlert(e);
                this.$uibModalInstance.dismiss();
            }
        }

        // Public Methods

        public ok(): void {
            let returnObj = {
                exportType: this.exportType,
                asOfDate: this.asOfDate,
                purchaseDate: this.purchaseDate,
                ticker: this.ticker,
                selectedFileType: this.selectedFileType,
                includeCorrection: this.includeCorrection
            };

            this.$uibModalInstance.close(returnObj);
        }

        public cancel(): void {
            this.$uibModalInstance.dismiss();
        }

        // End Public Methods
    }
    (function () {
        'use strict';
        angular.module("admin.status").controller("adminStatusEsppNGIntegrationsScheduleExportModalController", AdminStatusEsppNGIntegrationsScheduleExportModalController);
    })();
}