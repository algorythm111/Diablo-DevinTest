(() => {
    class UtilTaxItemsListController {
        public selectedTaxItems = [];
        public spinner = { active: true };
        public datasourcepromise = this.taxItemsSvc.getTaxItems();
        public refreshAfterDelDirFn;

        public actionList = [
            {
                displayName: "Create New",
                action: () => this.$state.go("TaxItems.Details"),
                safeForReadOnly: false,
            },
            {
                displayName: "Transactions",
                action: () => this.$state.go("TaxItems.Transactions"),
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
        ] as uiGrid.IColumnDef[];

        public taxGroupColumn = {
            field: 'taxGroups',
            displayName: 'Tax Groups',
            visible: false,
            cellFilter: "pluck:'value' | join",
            cellTooltip: true,
            filterCellFiltered: true,
        };

        public defaultTaxResidualItem = {
            field: 'defaultTaxResidualItem',
            displayName: 'Default Tax Residual Item',
            visible: false,
            cellFilter: "pluck:'value' | join",
            cellTooltip: true,
            filterCellFiltered: true,
        };

        static readonly $inject = [
            "$confirm",
            "$q",
            "$state",
            "taxItemsSvc",
            "uiAlertsService",
            "utilitiesMainSvc",
            "$localStorage",
        ];

        constructor(
            private readonly $confirm: IConfirmFactory,
            private readonly $q: ng.IQService,
            private readonly $state: ng.ui.IStateService,
            private readonly taxItemsSvc: TaxItemsSvc,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly utilitiesMainSvc: settings.utilities.IMainUtilitiesService,
            private readonly $localStorage: LocalStorageService,
        ) {
            this.uiAlertsService.clearAlerts();
            this.utilitiesMainSvc.isInitialized.intialized = true;
            if (this.$localStorage.userProfileLocal.enabledTaxGroup) {
                this.columnDefs.push(this.taxGroupColumn);
                this.columnDefs.push(this.defaultTaxResidualItem);
            }
        }

        viewDetail = (rowEntity: TaxItem) => {
            this.$state.go("TaxItems.Details", { id: rowEntity.id });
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