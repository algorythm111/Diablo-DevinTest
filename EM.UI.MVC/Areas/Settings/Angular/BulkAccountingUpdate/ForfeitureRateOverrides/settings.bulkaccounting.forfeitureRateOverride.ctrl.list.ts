namespace settings.bulkAccountingUpdate {
    class ForfeitureRateOverrideController {

        public static readonly $inject = ["bulkAccountingService", "$scope", "$localStorage","$sessionStorage"];

        private callingDataSourcePromiseFunction: Function | null;
        private readonly storage: ngStorage.StorageService;
        private readonly selectedRows: any;
        private datasourcepromise: any;
        private isPerformanceHybridEnabled: boolean = this.$localStorage.userProfileLocal.enabledHybridModel;

        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $scope: ng.IScope,
            private readonly $localStorage: LocalStorageService,
            private readonly $sessionStorage: ngStorage.StorageService
        ) {
            this.watchActionList();
            this.datasourcepromise = this.bulkAccountingService.getForfeitureRateOverride(this.$sessionStorage.grantIds);
        }

        public setCallingDataSourcePromiseFunction(directiveFn: Function) {
            this.callingDataSourcePromiseFunction = directiveFn;
        }

        pageName = "Forfeiture Rate Override";

        columnDefs: uic.UiGridColumnDef[] = [
            {
                field: 'displayName',
                displayName: 'NAME',
                visible: true,
                maskColumns: 'f_FIRST NAME|f_LAST NAME|f_OWNER NAME|f_MIDDLE NAME'
            },
            {
                field: 'equityHolderCode',
                displayName: 'PARTICIPANT ID',
                visible: true,
                maskColumns: 'f_PARTICIPANT ID'
            },
            {
                field: 'grantNumber',
                displayName: 'GRANT NUMBER',
                visible: true
            },
            {
                field: 'AwardType',
                displayName: 'AWARD TYPE',
                visible: true
            },
            {
                field: "asOfDate",
                displayName: "AS OF DATE",
                enableColumnMenu: false,
                cellFilter: "companyDate",
                filterCellFiltered: true,
                cellClass: 'grid-align-center',
                enableCellEdit: false,
                type: "date",
                visible: true
            },
            {
                field: "forfeiturePercentage",
                displayName: "FORFEITURE PERCENTAGE %",
                enableColumnMenu: false,
                enableCellEdit: false,
                type: "number",
                visible: true
            },
            {
                field: "trancheDate",
                displayName: "VESTING DATE",
                enableColumnMenu: false,
                cellFilter: "companyDate",
                filterCellFiltered: true,
                cellClass: 'grid-align-center',
                enableCellEdit: false,
                type: "date",
                visible:this.isPerformanceHybridEnabled 
            },
            {
                field: "metricNumber",
                displayName: "METRIC NUMBER",
                enableColumnMenu: false,
                enableCellEdit: false,
                filterCellFiltered: true,
                type: "number",
                visible:this.isPerformanceHybridEnabled
            },
            {
                field: "forfeitureRateId",
                displayName: "FORFEITURE RATE ID",
                visible: false,
                removeFromAvailable: true
            },
        ];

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
            }
        ];

        private watchActionList() {
            this.$scope.$watch(
                () => this.selectedRows,
                (newVal) => {
                    this.actionList.forEach((item) => {
                        if (item.displayName === "UPDATE" || item.displayName === "ADD NEW OVERRIDE" || item.displayName === "DELETE") {
                            item.disabled = !newVal || newVal.length === 0;
                        }
                    });
                },
                true
            );
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("forfeitureRateOverrideController", ForfeitureRateOverrideController);
}