namespace settings.bulkAccountingUpdate {
    class GrantInfoController {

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
            private readonly $sessionStorage: any,
            private readonly uiGridConstants: uiGrid.IUiGridConstants
        ) {
            this.refreshAfterDelDirFn = null;
            this.callingDataPagerDirFn = null;
            this.storage = $sessionStorage;
            this.columnDefs = this.getColumnDefs();
            this.initializeWindowUnload();
            this.datasourcepromise = this.bulkAccountingService.getGrantInfo(this.storage.grantIds);
        }
        pageName = "Grant Information";


        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Update',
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
                { field: 'accountingMethod', displayName: 'ACCOUNTING METHOD', visible: true, type: 'number', cellClass: 'grid-align-number-left', headerCellClass: 'grid-align-number-left-header' },
                { field: 'expenseStartType', displayName: 'AMORTIZATION EXPENSE FROM', visible: true, type: 'number', cellClass: 'grid-align-number-left', headerCellClass: 'grid-align-number-left-header' },
                { field: 'accountingCreateDate', displayName: 'ACCOUNTING CREATE DATE', visible: true, type: 'number', cellClass: 'grid-align-number-left', headerCellClass: 'grid-align-number-left-header' },
                { field: 'retEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', visible: true, type: 'number', cellClass: 'grid-align-number-left', headerCellClass: 'grid-align-number-left-header' },
                { field: 'amortizationMethod', displayName: 'AMORTIZATION METHOD', visible: true, type: 'number', cellClass: 'grid-align-number-left', headerCellClass: 'grid-align-number-left-header' },
            ];
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("grantInfoController", GrantInfoController);
}