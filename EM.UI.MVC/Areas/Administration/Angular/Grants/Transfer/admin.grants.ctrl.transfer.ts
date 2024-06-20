namespace admin.grants {
    class AdminGrantTransferHeaderController {


        currentState: any = null;

        public static $inject = [
            '$state'
        ];

        constructor(
            private $state
        ) {
            this.init();
        }

        private init() {
            this.currentState = this.$state;
        }


        public nextStep = () => {
            if (this.currentState.includes('Transferees')) {
                this.$state.go('TransferDetails');
            } else if (this.currentState.includes('TransferDetails')) {
                this.$state.go('ConfirmTransfer');
            }
        }


        public previousStep = () => {
            if (this.currentState.includes('ConfirmTransfer')) {
                this.$state.go('TransferDetails');
            } else if (this.currentState.includes('TransferDetails')) {
                this.$state.go('Transferees');
            }
        }
    }

    (function () {
        angular.module('admin.grants')
            .controller('adminGrantTransferHeaderController', AdminGrantTransferHeaderController);
    })();
}