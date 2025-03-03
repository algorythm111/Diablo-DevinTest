namespace settings.bulkAccountingUpdate {
    class FairValueOverrideController {

        public static readonly $inject = ["bulkAccountingService", "$sessionStorage", "$localStorage", "$uibModal", "uiAlertsService", "$scope", "$confirm"];

        private readonly storage: ngStorage.StorageService;
        private isPerformanceHybridEnabled: boolean;
        public columnDefs: uic.UiGridColumnDef[];

        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly $localStorage: LocalStorageService

        ) {
            this.datasourcepromise = this.bulkAccountingService.getFairValueOverrides($sessionStorage.grantIds);
            this.isPerformanceHybridEnabled = $localStorage.userProfileLocal.enabledHybridModel;
            this.columnDefs = this.getColumnDefs();
        }

        pageName = "Fair Value Overrides";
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

        private getColumnDefs(): uic.UiGridColumnDef[] {
            return [
                { field: 'displayName', displayName: 'NAME', visible: true, maskColumns: 'f_FIRST NAME|f_LAST NAME|f_OWNER NAME|f_MIDDLE NAME' },
                { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, maskColumns: 'f_PARTICIPANT ID' },
                { field: 'grantNumber', displayName: 'GRANT NUMBER', visible: true },
                { field: 'asOfDate', displayName: 'AS OF DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'fairValue', displayName: 'FAIR VALUE', visible: true },
                { field: 'marketPrice', displayName: 'MARKET PRICE', visible: true },
                { field: 'purchasePrice', displayName: 'PURCHASE PRICE', visible: true },
                { field: 'vestDate', displayName: 'VESTING DATE', visible: this.isPerformanceHybridEnabled, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'metric', displayName: 'METRIC NUMBER', visible: this.isPerformanceHybridEnabled },
                { field: 'overrideId', displayName: 'OVERRIDE ID', visible: false, removeFromAvailable: true },
                { field: 'awardId', displayName: 'AWARD ID', visible: false, removeFromAvailable: true },
                { field: 'optionId', displayName: 'OPTION ID', visible: false, removeFromAvailable: true },
            ];
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("fairValueOverrideController", FairValueOverrideController);
}