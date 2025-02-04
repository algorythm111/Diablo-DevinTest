namespace settings.bulkAccountingUpdate {
    class GrantInfoController {
        public static readonly $inject = [
            "bulkAccountingService",
            "$sessionStorage",
            "$scope",
            "uiGridConstants",
            "$uibModal",
        ];

        private readonly spinnerStatus: { active: boolean };
        private refreshAfterDelDirFn: Function | null;
        private callingDataPagerDirFn: Function | null;
        private readonly storage: ngStorage.StorageService;
        private selectedRows: any;
        datasourcepromise: any;

        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: any,
            private readonly $scope: ng.IScope,
            private readonly uiGridConstants: uiGrid.IUiGridConstants,
            private readonly $uibModal: ng.ui.bootstrap.IModalService
        ) {
            this.watchActionList();
            this.storage = $sessionStorage;
            this.initializeWindowUnload();
            this.datasourcepromise = this.bulkAccountingService.getGrantInfo(this.storage.grantIds);
        }

        pageName = "Grant Information";
        columnDefs: uic.UiGridColumnDef[] = [
            { field: 'displayName', displayName: 'NAME', visible: true, maskColumns: 'f_FIRST NAME|f_LAST NAME|f_OWNER NAME|f|MIDDLE NAME' },
            { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, maskColumns: 'f_PARTICIPANT ID' },
            { field: 'grantNumber', displayName: 'GRANT NUMBER', visible: true },
            { field: 'accountingMethod', displayName: 'ACCOUNTING METHOD', visible: true, filter: { type: 'select' }, filterCellFiltered: true },
            { field: 'expenseStartType', displayName: 'AMORTIZATION EXPENSE FROM', visible: true, filter: { type: 'select' }, filterCellFiltered: true },
            { field: 'accountingCreateDate', displayName: 'ACCOUNTING CREATE DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'reEligibilityDate', displayName: 'RETIREMENT ELIGIBILITY DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'amortizationMethod', displayName: 'AMORTIZATION METHOD', visible: true, filter: { type: 'select' }, filterCellFiltered: true },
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

        /** Action List with Update Modal */
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Update',
                action: () => this.openUpdateModal(),
                safeForReadOnly: true,
                disabled: true
            },
        ];

        /** Function to Open the Update Modal */
        private openUpdateModal(): void {
            this.$uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/BulkAccountingUpdate/GrantInfos/settings.bulkaccounting.ctrl.grantInfoUpdate.html",
                controller: "GrantModalController",
                controllerAs: "ctrl",
            });
        }

        private initializeWindowUnload(): void {
            window.onbeforeunload = () => {
                if (this.$sessionStorage.hasOwnProperty("grantIds")) {
                    this.$sessionStorage["grantIds"] = null;
                }
            };
        }

        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }

        public setCallingDataPagerFn = (directiveFn: Function) => {
            this.callingDataPagerDirFn = directiveFn;
        };
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("grantInfoController", GrantInfoController);
}
