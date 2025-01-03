namespace admin.transactions {
    class AdminTransactionsTransfersListController {
        public readonly safeForReadOnly = this.$localStorage.userProfileLocal.securityLevel >= 2;
        public isInitialized = false;
        public pageName = "Transfer Grants";
        public selectedTransfers = [];
        public spinnerStatus = { active: false };

        static readonly $inject = [
            "transactionSvc",
            "$scope",
            "$stateParams",
            "$q",
            "uiAlertsService",
            "$state",
            "$localStorage",
            "uiMessageProvider",
            "deleteService",
            "$window",
            "$confirm"
        ];

        constructor(
            private readonly transactionService: TransactionService,
            private readonly $scope: ng.IScope,
            private readonly $stateParams,
            private readonly $q,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $state: ng.ui.IStateService,
            private readonly $localStorage,
            private readonly uiMessageProvider,
            private readonly deleteService,
            private readonly $window,
            private readonly $confirm
        ) {
            $scope.$watch(() => {
                return this.selectedTransfers;
            },
            () => {
                this.actionList[0].disabled = this.selectedTransfers.length === 0;
            });
        }

        public columnDefs = [
            {
                field: "transactionId",
                displayName: "Transaction Id",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 150,
                visible: true
            },
            {
                field: "transferId",
                displayName: "Transfer Id",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 150,
                visible: true
            },
            {
                field: "transferFromName",
                displayName: "Transfer From Name",
                enableColumnMenu: false,
                filterCellFiltered: true,
                enableCellEdit: false,
                width: 250,
                visible: true,
                maskColumns: 'f_FIRST NAME|f_LAST NAME'
            },
            {
                field: "transferFromParticipantId",
                displayName: "Transfer From Participant Id",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 250,
                visible: true,
                maskColumns: 'f_PARTICIPANT ID'
            },
            {
                field: "transferFromGrantNumber",
                displayName: "Transfer From Grant Number",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 230,
                visible: true
            },
            {
                field: "transferFromShares",
                displayName: "Transfer From Shares",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "number",
                width: 200,
                cellClass: 'grid-align-number-right',
                visible: true,
                filterCellFiltered: true,
                cellFilter: 'companyShare'
            },
            {
                field: "transferFromDividends",
                displayName: "Transfer From Dividends",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "number",
                width: 200,
                cellClass: 'grid-align-number-right',
                visible: true,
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
                visible: true,
                maskColumns: 'f_FIRST NAME|f_LAST NAME'
            },
            {
                field: "transferToParticipantId",
                displayName: "Transfer To Participant Id",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 250,
                visible: true,
                maskColumns: 'f_PARTICIPANT ID'
            },
            {
                field: "transferToGrantNumber",
                displayName: "Transfer To Grant Number",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 230,
                visible: true
            },
            {
                field: "transferToShares",
                displayName: "Transfer To Shares",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "number",
                width: 200,
                cellClass: 'grid-align-number-right',
                visible: true,
                filterCellFiltered: true,
                cellFilter: 'companyShare'
            },
            {
                field: "transferToDividends",
                displayName: "Transfer To Dividends",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "number",
                width: 200,
                cellClass: 'grid-align-number-right',
                visible: true,
                filterCellFiltered: true,
                cellFilter: 'companyShare'
            }
        ] as uiGrid.IColumnDef[];

        onClickToDetail = (rowEntity) => {
            let url = "/em/Administration/Transactions/Transfer#/Transfers/" +
                rowEntity.transactionId;
            this.$window.open(url, '_self');
        };

        deleteSelected = () => {
            this.uiAlertsService.clearAlerts();
            let confirmMessage = 'Deleting Transfer Grant(s). Continue?';

            this.$confirm({ text: confirmMessage }, { size: 'sm' }).then(() => {
                this.isInitialized = false;
                this.uiAlertsService.addInfo("Deleting...");

                let deletePromises = [];
                this.selectedTransfers.forEach((transferGrant) => {
                    deletePromises.push(this.transactionService.deleteTransferGrant(transferGrant.transactionId));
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
                    this.transactionService.isInitialized.initialized = false;
                    this.$scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                }, (err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                }).finally(() => {
                    this.isInitialized = true;
                });
            });
        };

        // Needs to be edited
        public actionList = [
            {
                displayName: "Delete Selected",
                action: this.deleteSelected,
                disabled: this.selectedTransfers.length === 0,
                safeForReadOnly: false
            }
        ] as uic.types.ICallbackAction[];

        dataPager = (pageSize: number, pageNum: number, _: Date, filters: uic.types.IFilters, sort: uic.types.ISort) => {
            return this.transactionService.getTransfersList(pageSize, pageNum, filters, sort);
        };

        
    }

    angular.module('admin.transactions')
        .controller('adminTransactionsTransfersListController', AdminTransactionsTransfersListController);

}