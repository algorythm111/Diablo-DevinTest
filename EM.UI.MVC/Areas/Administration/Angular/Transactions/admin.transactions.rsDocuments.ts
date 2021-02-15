namespace admin.transactions {
    class AdminTransactionsRSDocumentsController implements ng.IController {

        public static readonly $inject = ["transactionSvc"];

        constructor(private transactionSvc: TransactionService) {
            if (!this.transactionSvc.isInitialized.initialized) {
                this.transactionSvc.initializeRSEventDetail();
            }
        }
    }

    (function () {
        angular.module("admin.transactions")
            .controller("adminTransactionsRSDocumentsController", AdminTransactionsRSDocumentsController);
    })();
}
