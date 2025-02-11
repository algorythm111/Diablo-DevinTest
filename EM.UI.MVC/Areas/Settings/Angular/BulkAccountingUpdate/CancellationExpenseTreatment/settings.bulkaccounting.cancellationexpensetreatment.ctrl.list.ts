namespace settings.bulkAccountingUpdate {
    class CancellationExpenseTreatmentController {

        public static readonly $inject = ["bulkAccountingService", "$sessionStorage","$scope"];

        private callingDataSourcePromiseFunction: Function | null;
        private readonly storage: ngStorage.StorageService;
        private readonly selectedRows: any;

        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly $scope: ng.IScope
        ) {
            this.datasourcepromise = this.bulkAccountingService.getCancellationExpenseTreatment($sessionStorage.grantIds);
            this.watchActionList();
        }

        public setCallingDataSourcePromiseFunction(directiveFn: Function) {
            this.callingDataSourcePromiseFunction = directiveFn;
        }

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

        pageName = "Cancellation Expense Treatment";
        datasourcepromise: any;
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Update',
                action: () => null,
                safeForReadOnly: true,
                disabled: true
            }
        ];

        columnDefs: uic.UiGridColumnDef[] = [
            {
                field: 'displayName', displayName: 'NAME', visible: true, maskColumns: 'f_FIRST NAME|f_LAST NAME|f_OWNER NAME|f_MIDDLE NAME'
            },
            {
                field: 'equityHolderCode', displayName: 'PARTICIPANT ID', visible: true, maskColumns: 'f_PARTICIPANT ID'
            },
            {
                field: 'grantNumber', displayName: 'GRANT NUMBER', visible: true
            },
            {
                field: "vestDateForCancelledShares", displayName: "Vest Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
            },
            {
                field: "transanctionNumber", displayName: "Transaction Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*'
            },
            {
                field: "clientSequenceNumber", displayName: "Client Seq. Number", enableColumnMenu: false, enableCellEdit: false, type: "text", cellClass: 'grid-align-number-right', width: '*'
            },
            {
                field: "displayCancellationDate", displayName: "Cancellation Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
            },
            {
                field: "sharesCancelled", displayName: "Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*', cellFilter: this.bulkAccountingService.formatShareNumber()
            },
            {
                field: "deUsCancelled", displayName: "DE Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', width: '*', cellFilter: this.bulkAccountingService.formatShareNumber()
            },
            {
                field: "cancellationReason", displayName: "Reason", enableColumnMenu: false, enableCellEdit: false, type: "text", width: '*'
            },
            {
                field: "expenseTreatment", displayName: "Expense Treatment", enableColumnMenu: false, enableCellEdit: false, type: "text", width: '*'
            },
            {
                field: "displayEffectiveDate", displayName: "Effective Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, cellClass: 'grid-align-center', type: "date", width: '*'
            }
        ];  
    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("cancellationExpenseTreatmentController", CancellationExpenseTreatmentController);
}