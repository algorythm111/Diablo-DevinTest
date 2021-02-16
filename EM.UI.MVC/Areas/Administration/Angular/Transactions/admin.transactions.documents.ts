namespace admin.transactions {
    class AdminTransactionsDocumentsController implements ng.IController {

        public static readonly $inject = ["transactionSvc"];

        constructor(private transactionSvc: TransactionService) {
            if (!this.transactionSvc.isInitialized.initialized) {
                this.transactionSvc.initializeExercise();
            }
        }
    }

    (function () {
        angular.module("admin.transactions")
            .controller("adminTransactionsDocumentsController", AdminTransactionsDocumentsController);
    })();
}
