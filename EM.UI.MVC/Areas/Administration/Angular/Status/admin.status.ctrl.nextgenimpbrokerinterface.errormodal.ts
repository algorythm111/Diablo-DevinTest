namespace admin.status {

    class StatusNextGenImpBrokerErrModalController {

        initialized = false;
        transferId = null;
        connectorFileId = null;
        data = [];
        columns = [];
        isDownloadImpRecBtnDisabled = false;
        fileType: string;

        // Injection notation needed for proper minification
        public static $inject: string[] = [
            'statusGateway',
            '$uibModalInstance',
            'gatewaySvc',
            'brokerlog',
            'downloadFileSvc',
            'modalAlertService'
        ];

        constructor(
            private readonly statusGateway,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly gatewaySvc: GatewayService,
            private readonly brokerlog,
            private readonly downloadFileSvc: util.interfaces.IDownloadService,
            private readonly modalAlertService
        ) {
            this.init();
        }

        //#region Methods: Public
        public ok() {
            this.$uibModalInstance.close(null);
        }

        public getExportData () {
            var exportData = [];
            this.data.forEach((item) => {
                var exportItem = {
                    fileRecNum: item.fileRecNum,
                    key: item.errorKey,
                    field: item.fieldName,
                    message: item.message
                }
                exportData.push(exportItem);
            });
            return exportData;
        }

        public getExportHeader() {
            var header = ["RowNumber", this.getHeaderName(this.fileType), "Field", "Message"];
            return header;
        }

        public downloadFile () {
            this.isDownloadImpRecBtnDisabled = true;
            var promise = this.statusGateway.downloadFile(this.transferId);
            promise.then((data) => {
                var headers = data.headers;
                var fileName = headers["content-disposition"].split("=").splice(-1)[0];
                var contentType = headers["content-type"];

                this.downloadFileSvc.downloadFile(data.data, fileName, contentType);
            }).catch(() => {
                this.modalAlertService.clearAlerts();
                var alert = { type: "danger", message: "Unable to download the file." };
                this.modalAlertService.addNewAlert(alert);
            }).finally(() => {
                this.isDownloadImpRecBtnDisabled = false;
            });
        };
        //#endregion

        //#region Methods: Private
        private init() {
            this.modalAlertService.clearAlerts();
            this.transferId = this.brokerlog.id;
            this.connectorFileId = this.brokerlog.connectorFileId;
            this.columns.push({ id: -1, value: 'Row number' });
            this.columns.push({ id: -1, value: this.getHeaderName(this.brokerlog.fileType) });
            this.columns.push({ id: -1, value: 'Field' });
            this.columns.push({ id: -1, value: 'Message' });
            this.isDownloadImpRecBtnDisabled = false;
            this.fileType = this.brokerlog.fileType;

            var dataPromise = this.statusGateway.getTransferErrors(this.transferId, this.connectorFileId);
            dataPromise.then((result) => {
                var transferErrors = this.gatewaySvc.propToArray(result.data);
                transferErrors.forEach((item) => this.data.push(item.value));
                this.data = this.data.sort((a, b) => a.fileRecNum - b.fileRecNum);
                this.initialized = true;
            });
        }

        private getHeaderName(fileType: string): string {
            switch (fileType) {
                case 'Broker Transaction':
                case 'Grant Acceptance Info':
                    return 'Grant Number';
                case 'Participant Information Data - OS':
                case 'Disposition':
                    return 'Participant Id';
                default:
                    return 'Unique Id';
            }
        }
        //#endregion
    }

    (function () {
        angular.module('admin.status')
            .controller('StatusNextGenImpBrokerErrModalController', StatusNextGenImpBrokerErrModalController);
    })();
}
