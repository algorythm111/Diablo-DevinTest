namespace settings.bulkAccountingUpdate {
    class ExpenseOverrideController {

        public static readonly $inject = [
            "bulkAccountingService",
            "$sessionStorage",
            "uiGridConstants",
            "$scope",
            "$uibModal",
            "uiAlertsService",
            "$confirm"
        ];

        private readonly spinnerStatus: { active: boolean };
        private callingDataSourcePromiseFunction: Function | null;
        private readonly selectedRows: any;
        private readonly storage: ngStorage.StorageService;
        datasourcepromise: any;
        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly uiGridConstants: uiGrid.IUiGridConstants,
            private readonly $scope: ng.IScope,
            private readonly $uibModal: ng.ui.bootstrap.IModalService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $confirm: IConfirmFactory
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
            { field: 'asOfDate', displayName: 'AS OF DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', sort: { direction: this.uiGridConstants.DESC } },
            { field: 'expenseToDate', displayName: 'EXPENSE TO DATE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.currency)', filterCellFiltered: true },
            { field: 'commonEquivalentExpenseToDate', displayName: 'CE EXPENSE TO DATE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.currency)', filterCellFiltered: true },
            { field: 'vestedExpense', displayName: 'VESTED EXPENSE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency | suffix:(row.entity.currency)', filterCellFiltered: true },
            { field: 'currency', displayName: 'CURRENCY', visible: false, removeFromAvailable: true },
            { field: 'grantId', displayName: 'GRANT ID', visible: false, removeFromAvailable: true }

        ];

        private watchActionList() {
            this.$scope.$watch(
                () => this.selectedRows,
                (newVal) => {
                    this.actionList.forEach((item) => {
                        if (item.displayName === "UPDATE" || item.displayName === "ADD NEW OVERRIDE") {
                            item.disabled = !newVal || newVal.length === 0;
                        }
                        if (item.displayName === "DELETE") {
                            item.disabled = !newVal.some(row => row.asOfDate);
                        }
                    });
                },
                true
            );
        }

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
                action: () => this.deleteExpenseOverride(),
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

        public setCallingDataSourcePromiseFunction(directiveFn: Function) {
            this.callingDataSourcePromiseFunction = directiveFn;
        }

        private deleteExpenseOverride(): void {
            const expenseOverridesToDelete = this.selectedRows.filter(expenseOverriderow => expenseOverriderow.asOfDate).map(expenseOverriderow => (
                {
                    grantId: expenseOverriderow.grantId,
                    grantType: expenseOverriderow.grantType,
                    asOfDate: expenseOverriderow.asOfDate
                }));
            const confirmationText = `Do you want to proceed with Delete?
            Click Ok to proceed or cancel to return.`;

            this.$confirm({text: confirmationText, title: `Confirm Delete`}, { size: 'sm' }).then(() => {
                const deleteExpenseOverridePromise = this.bulkAccountingService.deleteExpenseOverrides(expenseOverridesToDelete);
                deleteExpenseOverridePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.success("Expense Overrides deleted successfully");
                        this.callingDataSourcePromiseFunction(this.bulkAccountingService.getExpenseOverrides(this.storage.grantIds));
                    }
                }).catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });;
            });
        }

        private openModal(action: string): void
        {
            this.$uibModal.open({
                controller: "expenseOverrideUpdateController",
                controllerAs: "ctrl",
                size: "md",
                templateUrl: "/em/Areas/Settings/Angular/BulkAccountingUpdate/ExpenseOverrides/settings.bulkaccounting.tmpl.ExpenseOverridePopup.html",
                resolve: {
                    action: () => action,
                    selectedRows: () => this.selectedRows.map(expenseOverrideRow => (
                        {
                            grantId: expenseOverrideRow.grantId,
                            grantType: expenseOverrideRow.grantType,
                            asOfDate: expenseOverrideRow.asOfDate,
                            expenseToDate: expenseOverrideRow.expenseToDate,
                            commonEquivalentExpenseToDate: expenseOverrideRow.commonEquivalentExpenseToDate,
                            vestedExpense: expenseOverrideRow.vestedExpense
                        }))
                }
            }).result.then((result) => {
                if (result === 'added' || result === 'updated') {
                    this.callingDataSourcePromiseFunction(this.bulkAccountingService.getExpenseOverrides(this.storage.grantIds));
                    this.uiAlertsService.success(`Expense Overrides ${result} successfully`);
                }
                else if (result === 'error') {
                    this.uiAlertsService.addDanger("Expense override not updated");
                }
                else {
                    for (let warn of result.split('|')) {
                        this.uiAlertsService.addWarning(warn);
                    }
                }
            });
        }
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("expenseOverrideController", ExpenseOverrideController);
}