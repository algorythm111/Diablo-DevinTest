namespace settings.bulkAccountingUpdate {
    class ExpenseOverrideController {

        public static readonly $inject = [
            "bulkAccountingService",
            "$sessionStorage",
            "uiGridConstants",
            "$scope",
            "$uibModal"

        ];

        private readonly spinnerStatus: { active: boolean };
        private refreshAfterDelDirFn: Function | null;
        private callingDataPagerDirFn: Function | null;
        private selectedRows: any;
        private readonly storage: ngStorage.StorageService;
        datasourcepromise: any;
        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly uiGridConstants: uiGrid.IUiGridConstants,
            private readonly $scope: ng.IScope,
            private readonly $uibModal: ng.ui.bootstrap.IModalService

        ) {
            this.storage = $sessionStorage;
            this.initializeWindowUnload();
            this.datasourcepromise = this.bulkAccountingService.getExpenseOverrides(this.storage.grantIds);
            this.watchActionList();
        }
        pageName = "Expense Overrides";
        columnDefs: uic.UiGridColumnDef[] = [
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

        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Update',
                action: () => this.openUpdateModal(),
                safeForReadOnly: true,
                disabled: true
            },
            {
                displayName: 'Add New Override',
                action: () => this.openAddNewOverrideModal(),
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

        private initializeWindowUnload(): void {
            window.onbeforeunload = () => {
                if (this.$sessionStorage.hasOwnProperty("grantIds")) {
                    this.$sessionStorage["grantIds"] = null;
                }
            }
        }

        private openUpdateModal(): void {
            this.$uibModal.open({
                controller: "expenseOverrideUpdateController",
                controllerAs: "ctrl",
                templateUrl: "/em/Areas/Settings/Angular/BulkAccountingUpdate/ExpenseOverrides/settings.bulkaccounting.tmpl.ExpenseOverridePopup.html",
                resolve: {
                    action: () => 'Update',
                    selectedRows: () => this.storage.grantIds
                }
            });
        }

        private openAddNewOverrideModal(): void {
            this.$uibModal.open({
                controller: "expenseOverrideUpdateController",
                controllerAs: "ctrl",
                templateUrl: "/em/Areas/Settings/Angular/BulkAccountingUpdate/ExpenseOverrides/settings.bulkaccounting.tmpl.ExpenseOverridePopup.html",
                resolve: {
                    action: () => 'New',
                    selectedRows: () => this.storage.grantIds
                }
            });
        }



        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }

        public setCallingDataPagerFn = (directiveFn: Function) => {
            this.callingDataPagerDirFn = directiveFn;
        };

    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("expenseOverrideController", ExpenseOverrideController);
}