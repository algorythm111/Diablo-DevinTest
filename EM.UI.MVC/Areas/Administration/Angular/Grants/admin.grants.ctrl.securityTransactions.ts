(() => {

    class AdminGrantsSecurityTransactionsController {

        public isInitialized = false;
        public readonly gridOptions = { columnDefs: [], data: [] };

        static readonly $inject = [
            "grantService",
            "$scope"
        ];

        constructor(
            private readonly grantService: GrantService,
            private readonly $scope,
        ) {
            this.setupDataForSecurity();

            this.$scope.$on("grantDataReady", () => {
                this.setupDataForSecurity();
            });
            this.isInitialized = true;
        }

        private setupDataForSecurity() {
            this.gridOptions.columnDefs = this.getColumnDefs();
            if (this.grantService.grant.securityTransactions) {
                this.gridOptions.data = this.grantService.grant.securityTransactions;
            }
        }

        private getColumnDefs() {
            return [
                {
                    field: "issueDate",
                    displayName: "Issue Date",
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    cellClass: 'grid-align-center',
                    filterCellFiltered: true,
                    enableCellEdit: false,
                    type: "date",
                    minWidth: 150,
                },
                {
                    field: "issueType",
                    displayName: "Type",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "text",
                    minWidth: 150,
                },
                {
                    field: "certificateNumber",
                    displayName: "Certificate Number",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    minWidth: 200,
                },
                {
                    field: "sharesIssued",
                    displayName: "Shares Issued",
                    enableColumnMenu: false,
                    cellClass: 'grid-align-number-right',
                    filterCellFiltered: true,
                    enableCellEdit: false,
                    type: "number",
                    minWidth: 150,
                    cellFilter: 'companyShare',
                },
                {
                    field: "issueStatus",
                    displayName: "Status",
                    enableColumnMenu: false,
                    filterCellFiltered: true,
                    enableCellEdit: false,
                    type: "text",
                    minWidth: 150,
                },
                {
                    field: "sharePrice",
                    displayName: "Share Price",
                    enableColumnMenu: false,
                    filterCellFiltered: true,
                    enableCellEdit: false,
                    type: "number",
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 150,
                },
            ] as uiGrid.IColumnDef[];
        }
    }

    angular.module('admin.grants').controller('adminGrantsSecurityTransactionsController', AdminGrantsSecurityTransactionsController);

})();