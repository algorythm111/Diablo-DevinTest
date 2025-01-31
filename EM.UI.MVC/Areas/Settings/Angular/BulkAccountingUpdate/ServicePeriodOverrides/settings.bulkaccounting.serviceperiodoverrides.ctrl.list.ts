namespace settings.bulkAccountingUpdate {
    class ServicePeriodOverrideController {

        public static readonly $inject = ["bulkAccountingService", "$sessionStorage"];

        private refreshAfterDelDirFn: Function | null;
        private readonly storage: ngStorage.StorageService;

        pageName = "Service Period Overrides";
        datasourcepromise: any;
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Update',
                action: () => null,
                safeForReadOnly: true,
                disabled: true
            },
            {
                displayName: 'Add New Override',
                action: () => null,
                safeForReadOnly: true,
                disabled: true
            },
            {
                displayName: 'Delete',
                action: () => null,
                safeForReadOnly: true,
                disabled: true
            },
        ];

        columnDefs: uic.UiGridColumnDef[] = [
            { field: 'overrideId', displayName: 'OVERRIDE ID', visible: false, removeFromAvailable: true },
            { field: 'displayName', displayName: 'NAME', visible: true, maskColumns: 'f_FIRST NAME|f_LAST NAME|f_OWNER NAME|f|MIDDLE NAME' },
            { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, maskColumns: 'f_PARTICIPANT ID' },
            { field: 'grantNumber', displayName: 'GRANT NUMBER', visible: true },
            { field: 'asOfDate', displayName: 'AS OF DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'beginDate', displayName: 'SERVICE PERIOD BEGIN DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'endDate', displayName: 'SERVICE PERIOD END DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'unamortizedExpense', displayName: 'RECOGNIZE UNAMORTIZED EXPENSE STRAIGHTLINE FROM AS OF DATE', visible: true, cellFilter: "friendlyNullableBoolFilter", filter: { type: 'select' }, filterCellFiltered: true },
        ];

        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService
        ) {
            this.datasourcepromise = this.bulkAccountingService.getServicePeriodOverrides($sessionStorage.grantIds);
        }


        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("servicePeriodOverrideController", ServicePeriodOverrideController);
}