namespace admin.documentManagement {
    class DocumentManagementAddTransactionDocumentLinkController implements ng.IController {
        selectedRows: admin.Transactions.ITransactionEvent[] = [];
        excludedIds: Array<number>;

        static readonly $inject = [
            "uiAlertsService",
            "$uibModalInstance",
            "maxCount",
            "packageLinks",
        ];

        constructor(
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalServiceInstance,
            public readonly maxCount: number,
            private readonly packageLinks: Array<any>,
        ) {
            this.excludedIds = this.packageLinks.map(x => x.entityId);
        }

        public closeModal(): void {
            this.uiAlertsService.clearAlerts();
            this.$uibModalInstance.close();
        }

        public addTransactions(): void {
            this.uiAlertsService.clearAlerts();
            this.$uibModalInstance.close(this.selectedRows);
        }
    }

    (function () {
        angular.module('admin.documentManagement')
            .controller("adminDocMgmtAddTransactionLinkController", DocumentManagementAddTransactionDocumentLinkController);
    })();
}