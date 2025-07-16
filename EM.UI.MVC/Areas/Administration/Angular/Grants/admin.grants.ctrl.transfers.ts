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
                maskColumns: 'f_FIRST NAME|f_LAST NAME|f_OWNER NAME|f|MIDDLE NAME'
            },
            {
                field: "transferFromParticipantId",
                displayName: "Transfer From Participant Id",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 250,
                maskColumns: 'f_PARTICIPANT ID'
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
                maskColumns: 'f_FIRST NAME|f_LAST NAME|f_OWNER NAME|f|MIDDLE NAME'
            },
            {
                field: "transferToParticipantId",
                displayName: "Transfer To Participant Id",
                enableColumnMenu: false,
                enableCellEdit: false,
                width: 250,
                maskColumns: 'f_PARTICIPANT ID'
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

            if (this.grantService.grant.grantHasTerminationWithProration) {

                return;
            }
            let url = "/em/Administration/Transactions/Index#/Transfers/" +
                rowEntity.transactionId;
            this.$window.open(url, '_self');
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