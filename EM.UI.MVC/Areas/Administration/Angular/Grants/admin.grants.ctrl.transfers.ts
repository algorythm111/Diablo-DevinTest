namespace admin.grants { 
    class AdminGrantsTransfersController {
        public readonly safeForReadOnly = this.$localStorage.userProfileLocal.securityLevel >= 2;
        public readonly gridOptions = {} as uiGrid.IGridOptions;

        public isInitialized = false;
        public selectedTransfers = [];

        static readonly $inject = [
            "grantService",
            "$scope",
            "$window",
            "$q",
            "uiAlertsService",
            "$confirm",
            "$localStorage",
            "uiMessageProvider"
        ];

        constructor(
            private readonly grantService: GrantService,
            private readonly $scope,
            private readonly $window,
            private readonly $q,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $confirm,
            private readonly $localStorage,
            private readonly uiMessageProvider,
        ) {
            this.setupDateForTransfers();

            $scope.$on("grantDataReady", () => {
                this.setupDateForTransfers();
            });
            this.isInitialized = true;
        }

        private readonly getColumnDefs = () => [
            {
                field: "transactionId",
                displayName: "Transaction Id",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 150,
            },
            {
                field: "transferId",
                displayName: "Transfer Id",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 150,
            },
            {
                field: "transferFromName",
                displayName: "Transfer From Name",
                enableColumnMenu: false,
                filterCellFiltered: true,
                enableCellEdit: false,
                width: 250,
            },
            {
                field: "transferFromParticipantId",
                displayName: "Transfer From Participant Id",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 250,
            },
            {
                field: "transferFromGrantNumber",
                displayName: "Transfer From Grant Number",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 250,
            },
            {
                field: "transferFromShares",
                displayName: "Transfer From Shares",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "number",
                cellClass: 'grid-align-number-right',
                width: 200,
                filterCellFiltered: true,
                cellFilter: 'companyShare'
            },
            {
                field: "transferFromDividends",
                displayName: "Transfer From Dividends",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "number",
                cellClass: 'grid-align-number-right',
                width: 200,
                filterCellFiltered: true,
                cellFilter: 'companyShare'
            },
            {
                field: "transferToName",
                displayName: "Transfer To Name",
                enableColumnMenu: false,
                filterCellFiltered: true,
                enableCellEdit: false,
                width: 250,
            },
            {
                field: "transferToParticipantId",
                displayName: "Transfer To Participant Id",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 250,
            },
            {
                field: "transferToGrantNumber",
                displayName: "Transfer To Grant Number",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 250,
            },
            {
                field: "transferToShares",
                displayName: "Transfer To Shares",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "number",
                cellClass: 'grid-align-number-right',
                width: 200,
                filterCellFiltered: true,
                cellFilter: 'companyShare'
            },
            {
                field: "transferToDividends",
                displayName: "Transfer To Dividends",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "number",
                cellClass: 'grid-align-number-right',
                width: 200,
                filterCellFiltered: true,
                cellFilter: 'companyShare'
            },
        ];

        onClickToDetail = (rowEntity) => {
            let url = "/em/Administration/Transactions/Transfer#/Transfers/" +
                rowEntity.transactionId;
            this.$window.open(url, '_self');
        };

        // TODO: delete transfer functionalitydeletetransfergrant
        deleteTransfer = () => {
            console.log('Test');
            this.uiAlertsService.clearAlerts();
            let confirmMessage = 'Deleting Transfer Grant(s). Continue?';

            this.$confirm({ text: confirmMessage }, { size: 'sm' }).then(() => {
                this.isInitialized = false;
                this.uiAlertsService.addInfo("Deleting...");

                let deletePromises = [];
                this.selectedTransfers.forEach((transferGrant) => {
                    deletePromises.push(this.grantService.deleteTransferGrant(transferGrant.transactionId));
                });

                this.$q.all(deletePromises).then((results) => {
                    let deleteNum = 0;
                    results.forEach((result) => {
                        if (result.successful) deleteNum++;
                    });
                    if (deleteNum === this.selectedTransfers.length) {
                        this.uiAlertsService.success('Deleted all selected transfer grant(s).');
                    } else {
                        this.uiAlertsService.warning('Unable to delete all selected transfer grant(s).');
                    }
                    this.selectedTransfers = [];
                    this.isInitialized = true;
                    this.grantService.isInitialized.initialized = false;
                    this.$scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                }, (err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                }).finally(() => {
                    this.isInitialized = true;
                });
            });
        };

        setupDateForTransfers = () => {
            this.gridOptions.columnDefs = this.getColumnDefs();
            this.gridOptions.data = this.grantService.grant.transfers;
        };
    }

    (function () {
        angular.module('admin.grants')
            .controller('adminGrantsTransfersController', AdminGrantsTransfersController);

    })();

}