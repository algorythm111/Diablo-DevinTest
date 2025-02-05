namespace settings.bulkAccountingUpdate {
    class ServicePeriodOverrideController {

        public static readonly $inject = ["bulkAccountingService", "$sessionStorage", "$uibModal", "uiAlertsService"];

        private callingDataSourcePromiseFunction: Function | null;
        private readonly storage: ngStorage.StorageService;
        private selectedRows: any;

        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly $uibModal: ng.ui.bootstrap.IModalService,
            private readonly uiAlertService: uic.UiAlertsService
        ) {
            this.datasourcepromise = this.bulkAccountingService.getServicePeriodOverrides($sessionStorage.grantIds);
        }

        public setCallingDataSourcePromiseFunction(directiveFn: Function) {
            this.callingDataSourcePromiseFunction = directiveFn;
        }

        pageName = "Service Period Overrides";
        datasourcepromise: any;
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Update',
                action: () => this.updateAction('Update'),
                safeForReadOnly: true,
                disabled: false
            },
            {
                displayName: 'Add New Override',
                action: () => this.updateAction('New'),
                safeForReadOnly: true,
                disabled: false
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
            { field: 'awardId', displayName: '', visible: false, removeFromAvailable: true },
            { field: 'optionId', displayName: '', visible: false, removeFromAvailable: true },
            { field: 'displayName', displayName: 'NAME', visible: true, maskColumns: 'f_FIRST NAME|f_LAST NAME|f_OWNER NAME|f_MIDDLE NAME' },
            { field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, maskColumns: 'f_PARTICIPANT ID' },
            { field: 'grantNumber', displayName: 'GRANT NUMBER', visible: true },
            { field: 'asOfDate', displayName: 'AS OF DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'beginDate', displayName: 'SERVICE PERIOD BEGIN DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'endDate', displayName: 'SERVICE PERIOD END DATE', visible: true, cellFilter: "companyDate", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'unamortizedExpense', displayName: 'RECOGNIZE UNAMORTIZED EXPENSE STRAIGHTLINE FROM AS OF DATE', visible: true, cellFilter: "yesNo", filter: { type: 'select' }, filterCellFiltered: true },
        ];

        private updateAction(action: string): void {
            this.$uibModal.open({
                controller: "servicePeriodOverrideUpdateController",
                controllerAs: "ctrl",
                templateUrl: "/em/Areas/Settings/Angular/BulkAccountingUpdate/ServicePeriodOverrides/settings.bulkaccounting.tmpl.serviceperiodoverridePopup.html",
                size: 'md',
                resolve: {
                    action: () => action,
                    selectedRows: () => this.selectedRows.map(g => ({ awardId: g.awardId, optionId: g.optionId }))
                }
            }).result.then((result) => {
                this.uiAlertService.clearAlerts();
                if (result == 'saved') {
                    this.callingDataSourcePromiseFunction(this.bulkAccountingService.getServicePeriodOverrides(this.$sessionStorage.grantIds));
                    this.uiAlertService.addSuccess("Bulk Update Successful.")
                } else if (result == 'error') {
                    this.uiAlertService.addDanger("Data not updated");
                }
                else {
                    for (let warn of result.split('|')) {
                        this.uiAlertService.addWarning(warn);
                    }
                }
            });
        }
        
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("servicePeriodOverrideController", ServicePeriodOverrideController);
}