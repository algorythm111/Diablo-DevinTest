namespace admin.grants {
    class AdminTransactionTransferHeaderController {
        currentState: any = null;
        transactionId: Number;
        public spinnerStatus = { active: false };

        public static $inject = [
            '$state', '$scope', 'uiAlertsService', '$confirm', 'transactionSvc', "$window"
        ];

        constructor(
            private $state,
            private $scope,
            private uiAlertsService,
            private $confirm,
            private readonly transactionService: TransactionService, 
            private $window
        ) {
            this.init();
        }

        private init() {
            this.uiAlertsService.clearAlerts();
            this.currentState = this.$state;
            var pathArray = window.location.hash.split('/');
            this.transactionId = Number(pathArray.pop());
        }

    }

    (function () {
        angular.module('admin.transactions')
            .controller('adminTransactionTransferHeaderController', AdminTransactionTransferHeaderController);
    })();
}
