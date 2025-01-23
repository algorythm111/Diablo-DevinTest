namespace settings.bulkAccountingUpdate {
    class ExpenseOverrideController {

        public static readonly $inject = [
            "bulkAccountingService",
            "$sessionStorage",
            "uiGridConstants"
        ];

        private readonly spinnerStatus: { active: boolean };
        private refreshAfterDelDirFn: Function | null;
        private callingDataPagerDirFn: Function | null;
        private readonly storage: ngStorage.StorageService;
        datasourcepromise: any;
        columnDefs: uiGrid.IColumnDef[];
        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly uiGridConstants: uiGrid.IUiGridConstants
        ) {
            this.refreshAfterDelDirFn = null;
            this.callingDataPagerDirFn = null;
            this.storage = $sessionStorage;
            this.columnDefs = this.getColumnDefs();
            this.initializeWindowUnload();
            this.datasourcepromise = this.bulkAccountingService.getExpenseOverrides(this.storage.grantIds);
        }
        pageName = "Expense Overrides";


        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Update',
                action: () => null,
                safeForReadOnly: true
            },
            {
                displayName: 'Add New Override',
                action: () => null,
                safeForReadOnly: true
            },
            {
                displayName: 'Delete',
                action: () => null,
                safeForReadOnly: true
            },
        ];

        private initializeWindowUnload(): void {
            window.onbeforeunload = () => {
                if (this.$sessionStorage.hasOwnProperty("grantIds")) {
                    this.$sessionStorage["grantIds"] = null;
                }
            }
        }

        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }

        public setCallingDataPagerFn = (directiveFn: Function) => {
            this.callingDataPagerDirFn = directiveFn;
        };

        getColumnDefs(): uic.UiGridColumnDef[] {
            return [
                { field: 'displayName', displayName: 'NAME', visible: true, maskColumns: 'f_FIRST NAME|f_LAST NAME|f_OWNER NAME|f|MIDDLE NAME' },
                { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, maskColumns: 'f_PARTICIPANT ID' },
                { field: 'grantNumber', displayName: 'GRANT NUMBER', visible: true },
                { field: 'grantId', displayName: 'GRANT ID', visible: false, removeFromAvailable: true },
                { field: 'asOfDate', displayName: 'AS OF DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', sort: { direction: this.uiGridConstants.DESC } },
                { field: 'expenseToDate', displayName: 'EXPENSE TO DATE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.currency)', filterCellFiltered: true },
                { field: 'commonEquivalentExpenseToDate', displayName: 'CE EXPENSE TO DATE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.currency)', filterCellFiltered: true },
                { field: 'vestedExpense', displayName: 'VESTED EXPENSE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.currency)', filterCellFiltered: true },
                { field: 'currency', displayName: 'CURRENCY', visible: false, removeFromAvailable: true },

            ];
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("expenseOverrideController", ExpenseOverrideController);
}