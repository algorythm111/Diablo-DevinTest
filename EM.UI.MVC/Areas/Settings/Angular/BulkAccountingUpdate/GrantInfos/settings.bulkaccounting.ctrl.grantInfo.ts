namespace settings.bulkAccountingUpdate {
    class GrantInfoController {
        public static readonly $inject = [
            "bulkAccountingService",
            "$sessionStorage",
            "$uibModal",
            "uiAlertsService",
            "$scope",
            "$localStorage"
        ];

        private callingDataSourcePromiseFunction: Function | null;
        selectedRows: any;
        isLoading: boolean;
        datasourcepromise: any;
        private readonly isPerformanceHybridEnabled: boolean = false;
        public columnDefs: uic.UiGridColumnDef[];

        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly $uibModal: ng.ui.bootstrap.IModalService,
            private readonly uiAlertService: uic.UiAlertsService,
            private readonly $scope: ng.IScope,
            private readonly $localStorage: LocalStorageService
        ) {
            this.watchActionList();
            this.datasourcepromise = this.bulkAccountingService.getGrantInfo(this.$sessionStorage.grantIds);
            this.isPerformanceHybridEnabled = this.bulkAccountingService.isPerformanceHybridEnabled;
            this.columnDefs = this.getColumnDefs();
        }

        public setCallingDataSourcePromiseFunction(directiveFn: Function) {
            this.callingDataSourcePromiseFunction = directiveFn;
        }

        pageName = "Grant Information";
        private getColumnDefs(): uic.UiGridColumnDef[] {
            return [
                { field: 'displayName', displayName: 'NAME', visible: true, maskColumns: 'f_FIRST NAME|f_LAST NAME|f_OWNER NAME|f|MIDDLE NAME' },
                { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, maskColumns: 'f_PARTICIPANT ID' },
                { field: 'grantNumber', displayName: 'GRANT NUMBER', visible: true },
                { field: 'accountingMethod', displayName: 'ACCOUNTING METHOD', visible: true, filter: { type: 'select' }, filterCellFiltered: true },
                { field: 'expenseStartType', displayName: 'AMORTIZATION EXPENSE FROM', visible: true, filter: { type: 'select' }, filterCellFiltered: true },
                { field: 'accountingCreateDate', displayName: 'ACCOUNTING CREATE DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'reEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'amortizationMethod', displayName: 'AMORTIZATION METHOD', visible: true, filter: { type: 'select' }, filterCellFiltered: true },
                { field: 'forfeitureMethod', displayName: 'FORFEITURE METHOD', visible: this.isPerformanceHybridEnabled, filter: { type: 'select' }, filterCellFiltered: true }
            ];
        }

        /** Action List with Update Modal */
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Update',
                action: () => this.openModal("Update"),
                safeForReadOnly: true,
                disabled: true
            },
        ];

        private watchActionList() {
            this.$scope.$watch(
                () => this.selectedRows,
                (newVal) => {
                    this.actionList.forEach((item) => {
                        if (item.displayName === "UPDATE") {
                            item.disabled = !newVal || newVal.length === 0;
                        }
                    });
                },
                true
            );
        }

        /** Function to Open the Update Modal */
        private openModal(action: string): void {
            this.$uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/BulkAccountingUpdate/GrantInfos/settings.bulkaccounting.ctrl.grantInfoUpdate.html",
                controller: "GrantModalController",
                controllerAs: "ctrl",
                size: 'md',
                resolve: {
                    action: () => action,
                    selectedGrants: () => this.selectedRows.map(s => ({
                        awardId: s.awardId,
                        optionId: s.optionId
                    }))
                }
            }).result.then((updatedData) => {
                if (updatedData) {
                    this.callingDataSourcePromiseFunction(this.bulkAccountingService.getGrantInfo(this.$sessionStorage.grantIds));
                    this.uiAlertService.success("Grant Info Updated Successfully.");
                }
            }).finally(() => {
            });
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("grantInfoController", GrantInfoController);
}
