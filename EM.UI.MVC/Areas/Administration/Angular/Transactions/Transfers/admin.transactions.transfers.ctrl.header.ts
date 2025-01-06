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

        deleteTransferGrant = () => {
            this.uiAlertsService.clearAlerts();
            let confirmMessage = 'Deleting Transfer Grant. Continue?';

            this.$confirm({ text: confirmMessage }, { size: 'sm' }).then(() => {
                this.spinnerStatus.active = true;
                this.uiAlertsService.addInfo("Deleting...");

                let deletePromise = this.transactionService.deleteTransferGrant(this.transactionId.valueOf());

                deletePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.success('Deleted the transfer grant.');
                    } else {
                        this.uiAlertsService.warning('Unable to delete the transfer grant.');
                    }
                    window.location.href = './Index';
                }, (err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                    this.spinnerStatus.active = false;
                }).finally(() => {
                });
            });
        };

        public actionList = [
            {
                displayName: "Delete",
                action: this.deleteTransferGrant,
                safeForReadOnly: false
            }
        ];
    }

    (function () {
        angular.module('admin.transactions')
            .controller('adminTransactionTransferHeaderController', AdminTransactionTransferHeaderController);
    })();
}
