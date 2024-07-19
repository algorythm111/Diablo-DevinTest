namespace admin.status {

    class StatusNextGenExpBrokerErrModalController {

        initialized = false;
        transferId = null;
        connectorFileId = null;
        data = [];
        columns = [];

        // Injection notation needed for proper minification
        public static $inject: string[] = [
            'statusGateway',
            '$uibModalInstance',
            'gatewaySvc',
            'brokerlog'
        ];

        constructor(
            private readonly statusGateway,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly gatewaySvc: GatewayService,
            private readonly brokerlog
        ) {
            this.init();
        }

        //#region Methods: Public
        public ok() {
            this.$uibModalInstance.close(null);
        }

        public getExportData() {
            var exportData = [];
            this.data.forEach((item) => {
                var exportItem = {
                    field: item.field,
                    type: item.errorType,
                    key: item.errorKey,
                    message: item.message,
                    recordType: item.recordType
                }
                exportData.push(exportItem);
            });
            return exportData;
        }

        public getExportHeader() {
            var header = ["Field", "Type", "Key", "Message", "Record Type"];
            return header;
        }
        //#endregion

        //#region Methods: Private
        private init() {
            this.transferId = this.brokerlog.id;
            this.connectorFileId = this.brokerlog.connectorFileId;
            this.columns.push({ id: -1, value: 'Field' });
            this.columns.push({ id: -1, value: 'Type' });
            this.columns.push({ id: -1, value: 'Key' });
            this.columns.push({ id: -1, value: 'Message' });
            this.columns.push({ id: -1, value: 'Record Type' });

            var dataPromise = this.statusGateway.getTransferErrors(this.transferId, this.connectorFileId);
            dataPromise.then((result) => {
                var transferErrors = this.gatewaySvc.propToArray(result.data);
                transferErrors.forEach((item) => this.data.push(item.value));
                this.initialized = true;
            });
        }
        //#endregion
    }

    (function () {
        angular.module('admin.status')
            .controller('StatusNextGenExpBrokerErrModalController', StatusNextGenExpBrokerErrModalController);
    })();
}