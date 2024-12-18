(() => {
    class UtilTaxItemsListController {
        public pageName = "Tax Items";
        public selectedTaxItems = [];
        public spinner = { active: true };
        public datasourcepromise = this.taxItemsSvc.getTaxItems();
        public refreshAfterDelDirFn;

        public actionList = [
            {
                displayName: "Create New",
                action: () => this.addNew(),
                safeForReadOnly: false,
            },
            {
                displayName: "Transactions",
                action: () => this.goToTransactions(),
            },
            {
                displayName: "Delete Selected",
                action: () => this.deleteSelected(),
                disabled: () => !this.selectedTaxItems?.length,
                safeForReadOnly: false,
            },
        ] as uic.types.ICallbackAction[];

        public columnDefs = [
            { field: 'name', displayName: 'Tax Item Name', visible: true },
            { field: 'code', displayName: 'Tax Item Code', visible: true },
            { field: 'country', displayName: 'Country', visible: true },
            { field: 'stateOrProvince', displayName: 'State/Province', visible: true },
            { field: 'district', displayName: 'District/Region', visible: true },
            { field: 'city', displayName: 'City', visible: true },
            { field: 'applyTo', displayName: 'Apply To', visible: true },
            {
                field: 'taxItemEffectiveDate',
                displayName: 'Effective Date',
                visible: true,
                cellFilter: "companyDate",
                filterCellFiltered: true,
                type: 'date',
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center',
            },
            {
                field: 'mostRecentRateOrAmount',
                displayName: 'Rate/Amount',
                visible: true,
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center',
            },
            {
                field: 'withholdingSalaryLimit',
                displayName: 'Withholding Limit',
                visible: true,
                type: 'number',
                cellClass: 'grid-align-number-right',
                cellFilter: 'customCurrency',
            },
            {
                field: 'taxGroups',
                displayName: 'Tax Groups',
                visible: false,
                cellFilter: "join:', ':'value'",
                cellTooltip: true,
                filterCellFiltered: true,
            },
        ] as uiGrid.IColumnDef[];

        static readonly $inject = [
            "utilitiesMainSvc",
            "taxItemsSvc",
            "$state",
            "uiAlertsService",
            "$confirm",
            "$q",
            "$scope",
        ];

        constructor(
            private readonly utilitiesMainService,
            private readonly taxItemsSvc: TaxItemsSvc,
            private readonly $state: ng.ui.IStateService,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly $confirm: IConfirmFactory,
            private readonly $q: ng.IQService,
            private readonly $scope: ng.IScope,
        ) {
            this.uiAlertsService.clearAlerts();
            this.utilitiesMainService.isInitialized.intialized = true;
        }

        viewDetail = (rowEntity) => {
            this.$state.go("TaxItems.Details", { id: rowEntity.id });
        }

        addNew = () => {
            this.$state.go("TaxItems.Details");
        }

        goToTransactions = () => {
            this.$state.go("TaxItems.Transactions");
        }

        deleteSelected = () => {
            const confirmMessage = "Deleting the Tax Item cannot be reversed.\n* Deleting this tax item will delete this tax from\n   all existing taxable event transactions.\nContinue?";
            this.$confirm({ text: confirmMessage },
                {
                    size: 'sm', template: '<div class="modal-header"><h3 class="modal-title">{{data.title}}</h3></div>' +
                        '<div class="modal-body" style="white-space: pre-wrap;">{{data.text}}</div>' +
                        '<div class="modal-footer">' +
                        '<button class="btn btn-primary" ng-click="ok()">{{data.ok}}</button>' +
                        '<button class="btn btn-secondary" ng-click="cancel()">{{data.cancel}}</button>' +
                        '</div>'
                }).then(() => {
                    this.uiAlertsService.info(`Deleting ${this.selectedTaxItems.length} tax item(s)\u2026`);
                    this.spinner.active = true;
                    const promises = this.selectedTaxItems.map(x => this.taxItemsSvc.deleteTaxItem(x.id));
                    this.$q.all(promises).then((results) => {
                        const successfulCount = results.filter(r => r.successful).length;

                        if (successfulCount === this.selectedTaxItems.length) {
                            this.uiAlertsService.success(`Deleted ${successfulCount} tax item(s).`);
                        }
                        else {
                            this.uiAlertsService.warning('Unable to delete all tax items(s).');
                        }
                        this.refreshAfterDelDirFn();
                    }, (err) => {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
                    }, _ => { this.spinner.active = false; });
                });
        }

        public setRefreshAfterDelFn = (directiveFn) => {
            this.refreshAfterDelDirFn = directiveFn;
        };
    }

    angular.module('settings.util').controller('utilTaxItemsListController', UtilTaxItemsListController);

})();