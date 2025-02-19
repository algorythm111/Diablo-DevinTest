namespace settings.bulkAccountingUpdate {
    class CancellationExpenseTreatmentController {

        public static readonly $inject = ["bulkAccountingService", "$sessionStorage", "$scope", "$localStorage", "$uibModal", "uiAlertsService"];

        private callingDataSourcePromiseFunction: Function | null;
        private readonly storage: ngStorage.StorageService;
        private readonly selectedRows: any;
        private datasourcepromise: any;

        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly $scope: ng.IScope,
            private readonly $localStorage: LocalStorageService,
            private readonly $uibModal: ng.ui.bootstrap.IModalService,
            private readonly uiAlertService: uic.UiAlertsService,
        ) {
            this.watchActionList();
            this.datasourcepromise = this.bulkAccountingService.getCancellationExpenseTreatment(this.$sessionStorage.grantIds);
          }

        public setCallingDataSourcePromiseFunction(directiveFn: Function) {
            this.callingDataSourcePromiseFunction = directiveFn;
        }

        pageName = "Cancellation Expense Treatment";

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
                field: "vestDate", displayName: "Vest Date", enableColumnMenu: false, cellFilter: "companyDate", filterCellFiltered: true, cellClass: 'grid-align-center', type: "date", visible: true
            },
            {
                field: "transanctionNumber", displayName: "Transaction Number", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', visible: true
            },
            {
                field: "clientSequenceNumber", displayName: "Client Seq. Number", enableColumnMenu: false, cellClass: 'grid-align-number-right', visible: true
            },
            {
                field: "cancellationDate", displayName: "Cancellation Date", enableColumnMenu: false, cellFilter: "companyDate", filterCellFiltered: true, cellClass: 'grid-align-center', type: "date", visible: true
            },
            {
                field: "sharesCancelled", displayName: "Shares Cancelled", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', visible: true, cellFilter: this.formatShareNumber
            },
            {
                field: "deSharesCancelled", displayName: "DE Shares Cancelled", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', visible: true, cellFilter: this.formatShareNumber
            },
            {
                field: "cancellationReason", displayName: "Reason", enableColumnMenu: false, visible: true
            },
            {
                field: "expenseTreatment", displayName: "Expense Treatment", enableColumnMenu: false, visible: true
            },
            {
                field: "effectiveDate", displayName: "Effective Date", enableColumnMenu: false, cellFilter: "companyDate", filterCellFiltered: true, cellClass: 'grid-align-center', type: "date"
            },
            {
                field: "cancellationId", displayName: "cancellationId", visible:false, removeFromAvailable:true
            },
        ];
        
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Update',
                action: () => this.openModal(),
                safeForReadOnly: true,
                disabled: true
            }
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
        private openModal(): void {
            this.$uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/BulkAccountingUpdate/CancellationExpenseTreatment/settings.bulkaccounting.cancellationexpensetreatmentPopUp.html",
                controller: "CancellationExpenseTreatmentUpdateController",
                controllerAs: "ctrl",
                size: 'md',
                resolve: {
                    selectedGrants: () => this.selectedRows.map(s => ({
                        cancellationId: s.cancellationId
                    }))
                }
            }).result.then((updatedData) => {
                if (updatedData) {
                    this.datasourcepromise = this.bulkAccountingService.getCancellationExpenseTreatment(this.$sessionStorage.grantIds);
                    this.datasourcepromise.then((result) => {
                        this.callingDataSourcePromiseFunction(this.bulkAccountingService.getCancellationExpenseTreatment(this.$sessionStorage.grantIds));
                        this.uiAlertService.clearAlerts();
                    });
                }
            }).finally(() => {
            });
        }

        private get formatShareNumber(): string {
            return 'formatNumberLocale:' + this.$localStorage.userProfileLocal.sharePrecision;
        }

    }

    angular.module("settings.bulkAccountingUpdate")
        .controller("cancellationExpenseTreatmentController", CancellationExpenseTreatmentController);
}