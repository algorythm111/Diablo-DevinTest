namespace settings.utilities {
    class TransactionAttributeListController {
        public static readonly $inject = ["utilitiesMainSvc", "transactionAttributeSvc", "$state", "uiAlertsService"];
        datasourcepromise: any;
        pageName = "Transaction Attributes";
        selectedTransactionAttributes: ITransactionAttributeGet[] = [];
        columnDefs: uiGrid.IColumnDef[] = [
            { field: 'name', displayName: 'NAME', visible: true },
            { field: 'description', displayName: 'DESCRIPTION', visible: true },
            { field: 'disable', displayName: 'DISABLE', visible: true, cellFilter: "friendlyBoolFilter", filter: { type: 'select' }, filterCellFiltered: true },
            { field: 'lastModDateTime', displayName: 'Last Modified', cellFilter: "companyDate", type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', visible: false },
        ];

        viewDetail = (rowEntity) => {
            this.$state.go("TransactionAttribute.Details", { id: rowEntity.id });
        };

        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: "Save",
                action: () => this.saveReordering(),
                safeForReadOnly: false,
                disabled: true
            },
            {
                displayName: "Create New",
                action: () => this.addNew(),
                safeForReadOnly: false
            }
        ];
        refreshAfterDelDirFn: Function;
        constructor(private utilitiesMainSvc: MainUtilitiesService, private transactionAttributeSvc: TransactionAttributeService, private $state: ng.ui.IStateService, private uiAlertsService: uic.UiAlertsService) {
            this.datasourcepromise = this.transactionAttributeSvc.getTransactionAttributes();
            this.datasourcepromise.finally(() => {
                this.utilitiesMainSvc.isInitialized.intialized = true;
            });
        }
        addNew = () => {
            this.$state.go("TransactionAttribute.Details");
        }

        saveReordering = () => {
            this.datasourcepromise.then((transactionAttributesData) => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();
                const transactionAttributeData = transactionAttributesData.data.filter(ta => ta.isDirty).map(ta => {
                    return {
                        id: ta.id,
                        displayOrder: ta.displayOrder
                    }
                });
                this.transactionAttributeSvc.updateTransactionAttributeOrder(transactionAttributeData).then((result) => {
                    if (result.successful) {
                        transactionAttributesData.data.map(ta => ta.isDirty = false);
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();
                        let saveButton = _.find(this.actionList, { displayName: "SAVE" });
                        if (angular.isDefined(saveButton)) {
                            saveButton.disabled = true;
                        }
                    }
                }).catch((error) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(error);
                });
            });
        }

        public setRefreshAfterDelFn(directiveFn: Function) {
            this.refreshAfterDelDirFn = directiveFn;
        }
    }

    angular.module("settings.util")
        .controller("utilTransactionAttributeListController", TransactionAttributeListController);
}