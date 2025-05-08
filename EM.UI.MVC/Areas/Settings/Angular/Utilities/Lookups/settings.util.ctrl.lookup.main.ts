(() => {

    class SettingsLookupCategoryListController {
        categories = [];
        selectedCategoryIndex = -1;

        // column definitions to be passed into the list page directive
        gridOptions = {
            columnDefs: [
                { field: 'value', displayName: 'LOOKUP VALUE', visible: true, enableColumnMenu: false },
                { field: 'description', displayName: 'LOOKUP DESCRIPTION', visible: true, enableColumnMenu: false },
                { field: 'parentLookupValue.value', displayName: 'PARENT LOOKUP VALUE', visible: false, enableColumnMenu: false },
                { field: 'parentLookupValue.description', displayName: 'PARENT LOOKUP DESCRIPTION', visible: false, enableColumnMenu: false }
            ],          
            data: void 0,
        } as uiGrid.IGridOptions;

        //set up action lists
        actionList = [
            {
                displayName: "NEW LOOKUP",
                action: () => this.addNew(),
                safeForReadOnly: false,
            }, {
                displayName: "DELETE SELECTED",
                action: () => this.deleteSelected(),
                safeForReadOnly: false,
                disabled: () => !this.$scope.selectedValues?.rows?.length,
            }

            //TODO
            //commented as it is not decided whether to include it as of 11/01/2016 - vinay
            //the functionality still exists in the code. if the functionality is required
            //just uncomment this section
            //,
            //{
            //    displayName: "EXCHANGE RATES",
            //    action: this.exchangeRates
            //}
        ] as uic.types.ICallbackAction[];

        //Injection notation needed for proper minification
        static $inject = [
            "lookupSvc",
            "$state",
            "$q",
            "$scope",
            "$confirm",
            "uiAlertsService",
        ];

        constructor(
            private readonly lookupService: LookupSvc,
            private readonly $state: ng.ui.IStateService,
            private readonly $q: ng.IQService,
            private readonly $scope: { selectedValues: { rows: any; }; },
            private readonly $confirm: IConfirmFactory,
            private readonly uiAlertsService: uic.UiAlertsService,
        ) {
            this.$scope.selectedValues = { rows: [] };

            this.loadData();
        }

        private loadData = () => {
            this.lookupService.utilitiesMainService.isInitialized.intialized = false;
            var categoriesPromise = this.lookupService.getlookupCategories();
            this.$q.all([categoriesPromise]).then((results) => {
                this.categories = results[0].data;
            }).finally(() => {
                this.lookupService.utilitiesMainService.isInitialized.intialized = true;
            });
        };

        loadLookupValues = (id: number, index: number) => {
            this.selectedCategoryIndex = index;

            if (this.categories[index].lookupValues.length === 0) {
                this.lookupService.utilitiesMainService.isInitialized.intialized = false;
                this.lookupService.getlookupListByCategoryId(id).then((result: { data: any; }) => {
                    this.categories[index] = result.data;
                    this.gridOptions.data = this.categories[index].lookupValues;
                }).catch((err: string | ng.IHttpResponse<ISaveResult>) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                }).finally(() => {
                    this.lookupService.utilitiesMainService.isInitialized.intialized = true;
                });
            } else {
                this.gridOptions.data = this.categories[index].lookupValues;
                this.lookupService.utilitiesMainService.isInitialized.intialized = true;
            }
            this.showHideParentLookupCols(!!this.categories[index].parentLookupCategory);
        };

        private showHideParentLookupCols(visible: boolean) {
            ['parentLookupValue.value', 'parentLookupValue.description'].forEach(field => {
                const col = this.gridOptions.columnDefs.find(x => x.field === field);
                if (col) col.visible = visible;
            });
        }

        viewDetail = (rowEntity) => {
            this.$state.go("LookupTables.Details", { id: rowEntity.id });
        };

        addNew = () => {
            this.$state.go("LookupTables.Details");
        };

        exchangeRates = () => {
            this.$state.go("LookupTables.ExchangeRates");
        };

        deleteSelected = () => {
            if (!this.$scope.selectedValues?.rows?.length) return;
            this.uiAlertsService.clearAlerts();
            this.$confirm({
                text: 'Deleting the selected lookups cannot be reversed. Depending on the number of lookups it may take a long time to delete. Continue?'
            }, { size: 'sm' }).then(() => {
                const catId = this.categories[this.selectedCategoryIndex].id;
                const lookupIds = this.$scope.selectedValues.rows.map((lookup) => lookup.id) as number[];
                this.uiAlertsService.info('Deleting ' + this.$scope.selectedValues.rows.length + ' lookup(s)\u2026');
                this.lookupService.utilitiesMainService.isInitialized.intialized = false;
                this.lookupService.deleteLookupValues(catId, lookupIds)
                    .then((results: any[]) => {
                        this.uiAlertsService.success(`Deleted ${lookupIds.length} lookup(s).`);
                        this.$scope.selectedValues = { rows: [] };
                        if (catId === 38) {
                            this.lookupService.getlookupCategories().then(response => {
                                this.categories = response.data;
                                const oldIndex = this.selectedCategoryIndex;
                                this.selectedCategoryIndex = -1
                                const newIndex = this.categories.findIndex(c => c.id === 38);
                                if (newIndex !== -1) {
                                    this.selectedCategoryIndex = oldIndex;
                                }
                            });
                        }
                            this.categories[this.selectedCategoryIndex].lookupValues = [];
                            this.loadLookupValues(catId, this.selectedCategoryIndex);
                        
                        console.log("excecuted");
                    })
                    .catch((err) => {
                        this.lookupService.utilitiesMainService.isInitialized.intialized = true;
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createErrorAlert(err);
                    });
            });
        };
    }

    angular.module("settings.util").controller("settingsLookupCategoryListController", SettingsLookupCategoryListController);

})();
