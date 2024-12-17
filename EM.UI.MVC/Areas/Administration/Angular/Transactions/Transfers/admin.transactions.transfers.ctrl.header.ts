namespace admin.grants {
    class AdminTransactionTransferHeaderController {
        currentState: any = null;
        transactionId: Number;

        public static $inject = [
            '$state', '$scope', 'uiAlertsService'
        ];

        constructor(
            private $state,
            private $scope,
            private uiAlertsService,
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
