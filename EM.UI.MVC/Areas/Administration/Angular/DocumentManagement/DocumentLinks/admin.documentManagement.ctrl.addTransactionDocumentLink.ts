namespace admin.documentManagement {
    class DocumentManagementAddTransactionDocumentLinkController implements ng.IController {
        selectedRows: admin.Transactions.ITransactionEvent[] = [];

        static readonly $inject = [
            "$uibModalInstance",
            "maxCount",
        ];

        constructor(
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalServiceInstance,
            public readonly maxCount: number
        ) { }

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