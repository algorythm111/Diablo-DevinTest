(() => {
    /**
     * TODO 
     */
    const checkEnd = (term: any, value: any, _: any, __: any): boolean => {
        debugger;
        term = term.replace(/\\/g, "");
        const now = moment(value);
        if (!value) { return false; }
        return !(term && moment(term).isBefore(now, "day"));
    };

    /**
     * TODO 
     */
    const checkStart = (term: any, value: any, _: any, __: any): boolean => {
        debugger;
        term = term.replace(/\\/g, "");
        const now = moment(value);
        if (!value) { return false; }
        return !(term && moment(term).isAfter(now, "day"));
    };
    
    class GrantsMobilityController implements ng.IController {
        static $inject: string[] = [
            '$scope',
            '$localStorage',
            'grantService',
            'validationService'
        ];
        
        public gridOptions: uic.UiGridOptions;
        public readonly mobilitySettingOptions = [
            { id: 1, value: 'Use Vest Dates' },
            { id: 2, value: 'Use Grant Life' }
        ];
        public newTaxItem: { fromDate?: Date, manualMobilityPercentage?: number, taxGroup?: LookupValue, toDate?: Date } = {};
        public newTaxItemForm: MobilityTaxationForm;
        public selectedTaxItems: MobilityTaxItem[] = [];
        
        private gridApi: uic.UiGridApi;
        private readonly safeForReadOnly: boolean;
        
        constructor($scope: ng.IScope,
                    $localStorage: LocalStorageService,
                    /** grantService must be public **/
                    public readonly grantService: GrantService,
                    private readonly validationService: ValidationService) {
            this.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
            this.gridOptions = this.createGridOptions();

            $scope.$watch(() => this.grantService.isInitialized.initialized, 
                this.onGrantServiceInitializedChange.bind(this));

            // ng-init directive is used elsewhere in admin/grants;
            // $onInit won't be called by the runtime as a result
            this.$onInit();
        }

        public get disableDeleteButton(): boolean {
            return this.selectedTaxItems.length === 0;
        }
        
        public $onInit(): void {
            this.gridOptions.data = angular.isArray(this.grantService.grant.mobilityTaxItems)
                ? this.grantService.grant.mobilityTaxItems
                : [];
        }

        public onAddNewTaxItemClick(): void {
            if (!this.validateDate(this.newTaxItem.fromDate,this.newTaxItem.toDate)) {
                // TODO how to do UI validation here...
                this.validationService.setFormDirty(this.newTaxItemForm);
                return;
            }
            if (this.newTaxItemForm.$invalid) {
                this.validationService.setFormDirty(this.newTaxItemForm);
                return;
            }

            const newTaxItem: MobilityTaxItem = {
                calculatedMobility: this.calculateMobilityPercentage(),
                fromDate: this.newTaxItemForm.fromDate.$modelValue,
                grantId: this.grantService.isAward ? null : this.grantService.grant.id,
                manualMobility: this.newTaxItemForm.manualMobilityPercentage.$modelValue,
                rsAwardId: this.grantService.isAward ? this.grantService.grant.id : null,
                taxGroupLookupId: this.newTaxItemForm.taxGroup.$modelValue.id,
                taxGroupName: this.newTaxItemForm.taxGroup.$modelValue.value,
                toDate: this.newTaxItemForm.toDate.$modelValue
            };

            this.newTaxItem.fromDate = null;
            this.newTaxItem.manualMobilityPercentage = null;
            this.newTaxItem.taxGroup = null;
            this.newTaxItem.toDate = null;
            
            (this.gridOptions.data as MobilityTaxItem[]).push(newTaxItem);
            this.newTaxItemForm.$setPristine();
        }

        public onDeleteSelectedItemsClick(): void {
            this.gridOptions.data = (this.gridOptions.data as MobilityTaxItem[])
                .filter(taxItem => this.selectedTaxItems
                    .every(selectedTaxItem => taxItem !== selectedTaxItem));
            this.selectedTaxItems = [];
            this.grantService.grant.mobilityTaxItems = [...this.gridOptions.data];
        }

        /**
         * Calculates a mobility tax rate for the specified tax item.
         * @param taxItem The tax item to calculate the mobility tax rate for.
         * @returns The calculated mobility tax rate.
         */
        private calculateMobilityPercentage(taxItem?: MobilityTaxItem): number {
            // TODO This method was intended to re/calculate the mobility percentage each time there's an inline-edit, add, etc.
            if (taxItem?.manualMobility === 0) { return 100; }
            const max = 99.99 * Math.random();
            const min = 0.99;
            return Math.random() * (max - min) + min;
        }
        
        private createGridOptions(): uic.UiGridOptions {
            // NOTE: ui-grid and/or angularjs doesn't like template strings on separate lines (extra '\n' chars)
            const dateHeaderTemplate = 
                '<div class="ui-grid-filter-container">' +
                '<input class="ui-grid-filter-input ui-grid-input-45" ng-model="col.filters[0].term" placeholder="From" type="text" />' +
                '<input class="ui-grid-filter-input ui-grid-input-50" ng-model="col.filters[1].term" placeholder="To" type="text" />' + 
                '</div>';
            const editDatePickerCellTemplate = 
                '<form name="editDateForm">' +
                '<date-picker-inline-edit input-id="editToFromDate" date-model="MODEL_COL_FIELD"></date-picker-inline-edit>' + 
                '</form>';
             const editableCellTemplate = this.safeForReadOnly 
                 ? '<div class="ui-grid-cell-contents ui-grid-cellNav" ng-mouseenter="hover = true" ng-mouseleave="hover = false" title="TOOLTIP">' +
                   '{{ COL_FIELD CUSTOM_FILTERS }}' +
                   '<a class="btn btn-small" ng-mouseenter="hover" ng-style="hover ? { display: \'inline\' } : { display: \'none\' }">Edit</a>' +
                   '</div>'
                 : 'ui-grid/uiGridCell';
            
            return {
                columnDefs: [
                    {
                        field: 'id',
                        name: 'id',
                        visible: false
                    },
                    {
                        displayName: 'Tax Group',
                        enableCellEdit: false,
                        enableColumnMenu: false,
                        field: 'taxGroupName',
                        minWidth: 150,
                        name: 'taxGroup',
                        type: 'string'
                    },
                    {
                        cellClass: 'grid-align-center text-subdued',
                        displayName: 'Calculated Mobility Percentage',
                        enableCellEdit: false,
                        enableColumnMenu: false,
                        field: 'calculatedMobility',
                        minWidth: 240,
                        name: 'calculatedMobilityPercentage',
                        type: 'number'
                    },
                    {
                        cellClass: 'grid-align-left',
                        cellTemplate: editableCellTemplate,
                        displayName: 'Manual Mobility Percentage',
                        enableCellEdit: this.safeForReadOnly,
                        enableColumnMenu: false,
                        field: 'manualMobility',
                        minWidth: 180,
                        name: 'manualMobilityPercentage',
                        type: 'number'
                    },
                    {
                        cellClass: 'grid-align-left',
                        cellFilter: 'date:"MM/dd/yyyy"',
                        cellTemplate: editableCellTemplate,
                        displayName: 'Effective Begin Date',
                        editableCellTemplate: editDatePickerCellTemplate,
                        enableCellEdit: this.safeForReadOnly,
                        enableColumnMenu: false,
                        field: 'fromDate',
                        filterCellFiltered: true,
                        filterHeaderTemplate: dateHeaderTemplate,
                        filters: [{ condition: checkStart }, { condition: checkEnd }],
                        minWidth: 200,
                        name: 'fromDate',
                        type: 'date'
                    },
                    {
                        cellClass: 'grid-align-left',
                        cellFilter: 'date:"MM/dd/yyyy"',
                        cellTemplate: editableCellTemplate,
                        displayName: 'Effective End Date',
                        editableCellTemplate: editDatePickerCellTemplate,
                        enableCellEdit: this.safeForReadOnly,
                        enableColumnMenu: false,
                        field: 'toDate',
                        filterCellFiltered: true,
                        filterHeaderTemplate: dateHeaderTemplate,
                        filters: [{ condition: checkStart }, { condition: checkEnd }],
                        minWidth: 200,
                        name: 'toDate',
                        type: 'date'
                    },
                    {
                        field: 'grantId',
                        name: 'grantId',
                        visible: false
                    },
                    {
                        field: 'rsAwardId',
                        name: 'rsAwardId',
                        visible: false
                    }
                ],
                data: [],
                enableColumnMenus: false,
                enableFiltering: true,
                enableRowSelection: true,
                enableSelectAll: true,
                onRegisterApi: this.onRegisterGridApi.bind(this),
                rowHeight: 40,
                rowTemplate:
                    '<div class="ui-grid-cell" ' +
                         'ng-class="{ \'ui-grid-row-header-cell\': col.isRowHeader }" ' +
                         'ng-click="grid.appScope.onClick(row, $event)" ' +
                         'ng-repeat="(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name" ' +
                         'ui-grid-cell>' +
                    '</div>',
                selectionRowHeaderWidth: 80
            };
        }

        /**
         * Called when the grant service's isInitialized.initialized value changes.
         * @param newValue The new value of the service's 'initialized' property.
         * @param oldValue The old value of the service's 'initialized' property.
         * 
         * If we start off on the Mobility tab, or switch to it before the main API requests
         * resolve, the mobility grid's data will not show up. This function applies the mobility
         * tax items to the grid's data array and then calls the ui-grid's refresh function.
         */
        private onGrantServiceInitializedChange(newValue: boolean, oldValue: boolean): void {
            if (newValue === oldValue || !newValue) { return; }
            this.gridOptions.data = angular.isArray(this.grantService.grant.mobilityTaxItems)
                ? this.grantService.grant.mobilityTaxItems
                : [];
            this.gridApi.core.refresh(true);
        }

        /**
         * Handles the uiGrid rows rendered event.
         */
        private onGridRowsRendered(): void { }

        /**
         * Handles the uiGrid register grid API event. Used to add our own event handlers.
         * @param api The wrapped uiGrid's gridApi instance.
         */
        private onRegisterGridApi(api: uic.UiGridApi): void {
            this.gridApi = api;

            api.edit.on.afterCellEdit(api.grid.appScope, this.saveInlineEditChanges.bind(this));
            api.selection.on.rowSelectionChanged(api.grid.appScope, this.onRowSelectionChanged.bind(this));
            api.selection.on.rowSelectionChangedBatch(api.grid.appScope, this.onRowSelectionChanged.bind(this));
            api.core.on.rowsRendered(api.grid.appScope, this.onGridRowsRendered.bind(this));
        }

        /**
         * Handles the uiGrid row selection changed and row selection changed batch events.
         */
        private onRowSelectionChanged(): void {
            this.selectedTaxItems = [...this.gridApi.selection.getSelectedRows()];
        }

        /**
         * Handles the after cell edit event.
         * @param row The row that had a value edited.
         * @param columnDef The column definition of the field that was edited.
         * @param newValue The new value of the cell that was edited.
         * @param oldValue The old value of the cell that was edited.
         */
        private saveInlineEditChanges(row: uic.UiGridRow & MobilityTaxItem, columnDef: uic.UiGridColumnDef, newValue: any, oldValue: any): void {
            if (newValue === oldValue) { return; }

            const taxItem = this.grantService.grant.mobilityTaxItems.find(mti => mti === row);
            taxItem.calculatedMobility = this.calculateMobilityPercentage();

            if (columnDef.field === nameof<MobilityTaxItem>("fromDate") || columnDef.field === nameof<MobilityTaxItem>("toDate")) {
                // TODO figure out validation of all dates on edit; how to highlight the problem; how to revert
                if (!this.validateDate(taxItem.fromDate, taxItem.toDate)) {
                    (taxItem[columnDef.field] as Date) = new Date(oldValue);
                }
            }
        }

        private validateDate(newFromDate: Date, newToDate: Date): boolean {
            if (moment(newFromDate).isSameOrAfter(newToDate) || moment(newToDate).isSameOrBefore(newFromDate)) {
                return false;
            }

            for (let index = 0; index < this.gridOptions.data.length; index++) {
                const currentItem = (this.gridOptions.data as MobilityTaxItem [])[index];
                if (moment(newFromDate).isSameOrAfter(currentItem.fromDate) && moment(newFromDate).isSameOrBefore(currentItem.toDate)) {
                    return false;
                }
            }

            return true;
        }
    }
    
    angular.module('admin.grants').controller('adminGrantsMobilityController', GrantsMobilityController);
})();
