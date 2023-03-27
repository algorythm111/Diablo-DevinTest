namespace admin.documentManagement {
    class DocumentManagementAddTransactionDocumentLinkController implements ng.IController {
        selectedRows: admin.Transactions.ITransactionEvent[] = [];
        excludedIds: Array<number>;

        static readonly $inject = [
            "$uibModalInstance",
            "maxCount",
            "packageLinks",
        ];

        constructor(
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalServiceInstance,
            public readonly maxCount: number,
            private readonly packageLinks: Array<any>,
        ) {
            this.excludedIds = this.packageLinks.map(x => x.entityId);
        }

        public closeModal(): void {
            this.$uibModalInstance.close();
        }

        public addTransactions(): void {
            this.$uibModalInstance.close(this.selectedRows);
        }
    }

    (function () {
        angular.module('admin.documentManagement')
            .controller("adminDocMgmtAddTransactionLinkController", DocumentManagementAddTransactionDocumentLinkController);
    })();
}