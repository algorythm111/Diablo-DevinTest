namespace admin.grants {
    class AdminGrantTransferHeaderController {
        currentState: any = null;
        isNextButtonEnabled: boolean = false; 

        public static $inject = [
            '$state', 'grantService', '$scope'
        ];

        constructor(
            private $state,
            private grantService: GrantService,
            private $scope: ng.IScope
        ) {
            this.init();
        }

        private init() {
            this.currentState = this.$state;
            

            // Watch for changes in selected rows
            this.$scope.$watch(() => this.grantService.preselectedTransfees.rows, (newSelected) => {
                this.isNextButtonEnabled = newSelected.length > 0; 
                console.log(newSelected);
                console.log(this.grantService.preselectedTransfees.rows);
            }, true); 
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
