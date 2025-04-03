namespace settings.bulkAccountingUpdate {
    class ServicePeriodOverrideController {

        public static readonly $inject = ["bulkAccountingService", "$sessionStorage", "$uibModal", "uiAlertsService", "$scope", "$confirm"];

        private callingDataSourcePromiseFunction: Function | null;
        private readonly storage: ngStorage.StorageService;
        private readonly selectedRows: any;
        private readonly isPerformanceHybridModelEnabled: boolean = false;
        private columnDefs: uic.UiGridColumnDef[] = [];

        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly $uibModal: ng.ui.bootstrap.IModalService,
            private readonly uiAlertService: uic.UiAlertsService,
            private readonly $scope: ng.IScope,
            private readonly $confirm: IConfirmFactory

        ) {
            this.datasourcepromise = this.bulkAccountingService.getServicePeriodOverrides($sessionStorage.grantIds);
            this.watchActionList();
            this.isPerformanceHybridModelEnabled = this.bulkAccountingService.isPerformanceHybridEnabled;
            this.initializeColumnDefs();
        }

        public setCallingDataSourcePromiseFunction(directiveFn: Function) {
            this.callingDataSourcePromiseFunction = directiveFn;
        }

        private watchActionList() {
            this.$scope.$watch(
                () => this.selectedRows,
                (newVal) => {
                    this.actionList.forEach((item) => {
                        if (item.displayName.toUpperCase() === "UPDATE" || item.displayName.toUpperCase() === "ADD NEW OVERRIDE") {
                            item.disabled = !newVal || newVal.length === 0;
                        }
                        if (item.displayName.toUpperCase() === "DELETE") {
                            item.disabled = !newVal.some(row => row.overrideId);
                        }
                    });
                },
                true
            );
        }

        pageName = "Service Period Overrides";
        datasourcepromise: any;
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Update',
                action: () => this.updateAction('Update'),
                safeForReadOnly: true,
                disabled: true
            },
            {
                displayName: 'Add New Override',
                action: () => this.updateAction('New'),
                safeForReadOnly: true,
                disabled: true
            },
            {
                displayName: 'Delete',
                action: () => this.deleteServicePeriodOverride(),
                safeForReadOnly: true,
                disabled: true
            },
        ];

        private initializeColumnDefs(): void {
            this.columnDefs = [
                { field: 'displayName', displayName: 'NAME', visible: true, maskColumns: 'f_FIRST NAME|f_LAST NAME|f_OWNER NAME|f_MIDDLE NAME' },
                { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, maskColumns: 'f_PARTICIPANT ID' },
                { field: 'grantNumber', displayName: 'GRANT NUMBER', visible: true },
                { field: 'asOfDate', displayName: 'AS OF DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'beginDate', displayName: 'SERVICE PERIOD BEGIN DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'endDate', displayName: 'SERVICE PERIOD END DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
                { field: 'vestingDate', displayName: 'VESTING DATE', enableColumnMenu: false, cellFilter: "companyDate", filterCellFiltered: true, cellClass: 'grid-align-center', type: "date", visible: this.isPerformanceHybridModelEnabled, removeFromAvailable: !this.isPerformanceHybridModelEnabled },
                { field: 'performanceCycle', displayName: 'Performance Cycle', enableColumnMenu: false, enableCellEdit: false, filter: { type: 'select' }, minWidth: 180, visible: this.isPerformanceHybridModelEnabled, removeFromAvailable: !this.isPerformanceHybridModelEnabled },
                { field: 'metric', displayName: 'Metric', enableColumnMenu: false, enableCellEdit: false, filter: { type: 'select' }, minWidth: 180, visible: this.isPerformanceHybridModelEnabled, removeFromAvailable: !this.isPerformanceHybridModelEnabled },
                { field: 'unamortizedExpense', displayName: 'RECOGNIZE UNAMORTIZED EXPENSE STRAIGHTLINE FROM AS OF DATE', visible: !this.isPerformanceHybridModelEnabled, cellFilter: "yesNo", filter: { type: 'select' }, filterCellFiltered: true, removeFromAvailable: this.isPerformanceHybridModelEnabled },
                { field: 'overrideId', displayName: 'OVERRIDE ID', visible: false, removeFromAvailable: true },
                { field: 'awardId', displayName: 'AWARD ID', visible: false, removeFromAvailable: true },
                { field: 'optionId', displayName: 'OPTION ID', visible: false, removeFromAvailable: true },
            ];
        }

        private updateAction(action: string): void {
            this.$uibModal.open({
                controller: "servicePeriodOverrideUpdateController",
                controllerAs: "ctrl",
                size: "md",
                templateUrl: "/em/Areas/Settings/Angular/BulkAccountingUpdate/ServicePeriodOverrides/settings.bulkaccounting.tmpl.serviceperiodoverridePopup.html",
                resolve: {
                    action: () => action,
                    selectedRows: () => this.selectedRows.map(g => (
                        {
                            awardId: g.awardId,
                            optionId: g.optionId,
                            asOfDate: g.asOfDate,
                            beginDate: g.beginDate,
                            endDate: g.endDate,
                            unamortizedExpense: g.unamortizedExpense,
                            vestingDate: g.vestingDate,
                            overrideId: g.overrideId
                        }
                    ))
                }
            }).result.then((result) => {
                this.uiAlertService.clearAlerts();
                if (result == 'saved') {
                    this.callingDataSourcePromiseFunction(this.bulkAccountingService.getServicePeriodOverrides(this.$sessionStorage.grantIds));
                    this.uiAlertService.success("Bulk Update Successful.")
                } else {
                    for (let warn of result.split('|')) {
                        this.uiAlertService.addWarning(warn);
                    }
                }
            });
        }

        private deleteServicePeriodOverride(): void {
            const overrideIdsToDelete = this.selectedRows.filter(row => row.overrideId).map(row => row.overrideId);

            this.$confirm({ text: "Do you want to proceed with Delete?", title: `Confirm Delete` }, { size: 'sm' }).then(() => {
                const deleteServicePeriodOverridesPromise = this.bulkAccountingService.deleteServicePeriodOverridesPromise(overrideIdsToDelete);
                deleteServicePeriodOverridesPromise.then((deleteServicePeriodResult) => {
                    if (deleteServicePeriodResult.successful) {
                        this.uiAlertService.success("Service Period Overrides deleted successfully");
                        this.callingDataSourcePromiseFunction(this.bulkAccountingService.getServicePeriodOverrides(this.$sessionStorage.grantIds));
                    }
                }).catch((deleteServicePeriodError) => {
                    this.uiAlertService.danger(deleteServicePeriodError);
                });
            });
        }
        
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("servicePeriodOverrideController", ServicePeriodOverrideController);
}