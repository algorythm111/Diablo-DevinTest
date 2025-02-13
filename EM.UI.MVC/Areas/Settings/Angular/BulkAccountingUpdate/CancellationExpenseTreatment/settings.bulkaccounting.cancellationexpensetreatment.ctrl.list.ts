namespace settings.bulkAccountingUpdate {
    class CancellationExpenseTreatmentController {

        public static readonly $inject = ["bulkAccountingService", "$sessionStorage", "$scope", "$uibModal", "uiAlertsService"];

        private callingDataSourcePromiseFunction: Function | null;
        private readonly storage: ngStorage.StorageService;
        private selectedRows: any;
        private datasourcepromise: any;

        constructor(
            private readonly bulkAccountingService: BulkAccountingService,
            private readonly $sessionStorage: ngStorage.StorageService,
            private readonly $scope: ng.IScope,
            private readonly $uibModal: ng.ui.bootstrap.IModalService,
            private readonly uiAlertService: uic.UiAlertsService,
        ) {
            this.datasourcepromise = this.bulkAccountingService.getCancellationExpenseTreatment($sessionStorage.grantIds);
            this.watchActionList();
        }

        public setCallingDataSourcePromiseFunction(directiveFn: Function) {
            this.callingDataSourcePromiseFunction = directiveFn;
        }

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

        private openModal(action: string): void {
            this.$uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/BulkAccountingUpdate/CancellationExpenseTreatment/settings.bulkaccounting.cancellationexpensetreatmentPopUp.html",
                controller: "CancellationExpenseTreatmentUpdateController",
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
                    this.datasourcepromise = this.bulkAccountingService.getCancellationExpenseTreatment(this.storage.grantIds);
                    this.datasourcepromise.then((result) => {
                        this.callingDataSourcePromiseFunction(this.bulkAccountingService.getCancellationExpenseTreatment(this.storage.grantIds));
                        this.uiAlertService.clearAlerts();
                    });
                }
            }).finally(() => {
            });
        }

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