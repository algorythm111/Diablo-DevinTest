namespace settings.bulkAccountingUpdate {
    class FairValueOverrideController {

        public static readonly $inject = ["bulkAccountingService", "$sessionStorage", "$scope", "$uibModal", "uiAlertsService", "$confirm"];
        private isPerformanceHybridEnabled: boolean = false;
        private readonly selectedRows: any;
        public columnDefs: uic.UiGridColumnDef[];
        private callingDataSourcePromiseFunction: Function | null;
        private readonly storage: ngStorage.StorageService;
        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly $scope: ng.IScope,
            private readonly $uibModal: ng.ui.bootstrap.IModalService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $confirm: IConfirmFactory
        ) {
            this.isPerformanceHybridEnabled = this.bulkAccountingService.isPerformanceHybridEnabled;
            this.columnDefs = this.getColumnDefs();
            this.watchActionList();
            this.datasourcepromise = this.bulkAccountingService.getFairValueOverrides($sessionStorage.grantIds);
        }

        public setCallingDataSourcePromiseFunction(directiveFn: Function) {
            this.callingDataSourcePromiseFunction = directiveFn;
        }

        pageName = "Fair Value Overrides";
        datasourcepromise: any;
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Update',
                action: () => this.openModal("Update"),
                safeForReadOnly: true,
                disabled: true
            },
            {
                displayName: 'Add New Override',
                action: () => this.openModal("Add"),
                safeForReadOnly: true,
                disabled: true
            },
            {
                displayName: 'Delete',
                action: () => this.deleteFairValueOverride(),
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
                { field: 'vestDate', displayName: 'VESTING DATE', visible: this.isPerformanceHybridEnabled, removeFromAvailable: !this.isPerformanceHybridEnabled, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'metricNumber', displayName: 'METRIC NUMBER', visible: this.isPerformanceHybridEnabled, removeFromAvailable: !this.isPerformanceHybridEnabled },
            ];
        }

        private deleteFairValueOverride(): void {
            const overrideIdsToDelete = this.selectedRows
                .filter(row => row.overrideId)
                .map(row => ({
                    overrideId: row.overrideId,
                    grantType: row.optionId ? "O" : row.awardId ? "R" : null
                }));

            this.$confirm({ text: "Do you want to proceed with Delete?", title: `Confirm Delete` }, { size: 'sm' }).then(() => {
                const deleteFairValueOverrides = this.bulkAccountingService.deleteFairValueOverrides(overrideIdsToDelete);
                deleteFairValueOverrides.then((deleteFairValueResult) => {
                    if (deleteFairValueResult.successful) {
                        this.uiAlertsService.success("Fair Value Overrides deleted successfully");
                        this.callingDataSourcePromiseFunction(this.bulkAccountingService.getFairValueOverrides(this.$sessionStorage.grantIds));
                    }
                }).catch((deleteFairValueError) => {
                    this.uiAlertsService.danger(deleteFairValueError);
                });
            });
        }

        private watchActionList() {
            this.$scope.$watch(
                () => this.selectedRows,
                (newVal) => {
                    this.actionList.forEach((item) => {
                        if (item.displayName === "UPDATE" || item.displayName === "ADD NEW OVERRIDE") {
                            item.disabled = !newVal || newVal.length === 0;
                        }
                        if (item.displayName === "DELETE") {
                            item.disabled = !newVal.some(row => row.overrideId);
                        }
                    });
                },
                true
            );
        }

        private openModal(action: string): void {
            this.$uibModal.open({
                controller: "fairValueOverrideUpdateController",
                controllerAs: "ctrl",
                size: "md",
                templateUrl: "/em/Areas/Settings/Angular/BulkAccountingUpdate/FairValueOverrides/settings.bulkaccounting.tmpl.fairValueOverridePopup.html",
                resolve: {
                    action: () => action,
                    selectedRows: () => this.selectedRows.map(fairValueOverrideRow => (
                        {
                            awardId: fairValueOverrideRow.awardId,
                            optionId: fairValueOverrideRow.optionId,
                            asOfDate: fairValueOverrideRow.asOfDate,
                        }))
                }
            }).result.then((result) => {
                if (result == 'saved') {
                    this.callingDataSourcePromiseFunction(this.bulkAccountingService.getFairValueOverrides(this.$sessionStorage.grantIds));
                    this.uiAlertsService.success("Bulk Update Successful.")
                } else {
                    for (let warn of result.split('|')) {
                        this.uiAlertsService.addWarning(warn);
                    }
                }
            });
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("fairValueOverrideController", FairValueOverrideController);
}