(() => {

    const tempData: MobilityTaxItem[] = [
        {
            fromDate: new Date(2022, 0, 1),
            manualMobilityPercentage: 33.33,
            taxGroup: {
                description: '',
                id: 4982715,
                value: 'High Rollers'
            },
            toDate: new Date(2022, 11, 31)
        },
        {
            fromDate: new Date(2023, 0, 1),
            manualMobilityPercentage: 66.44,
            taxGroup: {
                id: 4982710,
                value: 'TG1',
                description: ''
            },
            toDate: new Date(2023, 11, 31)
        }
    ];


    
    const checkEnd = (term: any, value: any, _: any, __: any): boolean => {
        debugger;
        term = term.replace(/\\/g, "");
        const now = moment(value);
        if (!value) { return false; }
        return !(term && moment(term).isBefore(now, "day"));
    };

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
        public mobilityTaxationForm: MobilityTaxationForm;
        public newTaxItem: MobilityTaxItem = {};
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
            console.log('GrantsMobilityController.$onInit');
            this.gridOptions.data = angular.isArray(this.grantService.grant.mobilityTaxItems)
                ? this.grantService.grant.mobilityTaxItems
                : [];
        }

        public onAddNewTaxItemClick(): void {
            if (this.mobilityTaxationForm.$invalid) {
                this.validationService.setFormDirty(this.mobilityTaxationForm);
                return;
            }
            
            (this.gridOptions.data as any[]).push(this.newTaxItem);
            this.newTaxItem = null;
            this.mobilityTaxationForm.$setPristine();
        }

        public onDeleteSelectedItemsClick(): void {
            console.log('onDeleteSelectedItemsClick', this.selectedTaxItems);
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
                '<date-picker-inline-edit input-id="editFromDate" date-model="MODEL_COL_FIELD"></date-picker-inline-edit>' + 
                '</form>';
             const editableCellTemplate: string = this.safeForReadOnly 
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
                        sort: { direction: 'asc' },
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
                        editableCellTemplate:
                            '<form name="editMobilityForm">' +
                            '<input type="number" id="editManualMobility" max="99.99" min="0.01" step="0.01" ng-model="MODEL_COL_FIELD" />' +
                            '</form>',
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

        private onGridRowsRendered(): void {
            console.log('GrantsMobilityController.onGridRowsRendered');
        }

        private onRegisterGridApi(api: uic.UiGridApi): void {
            this.gridApi = api;

            api.edit.on.afterCellEdit(api.grid.appScope, this.saveInlineEditChanges.bind(this));
            api.selection.on.rowSelectionChanged(api.grid.appScope, this.onRowSelectionChanged.bind(this));
            api.selection.on.rowSelectionChangedBatch(api.grid.appScope, this.onRowSelectionChanged.bind(this));
            api.core.on.rowsRendered(api.grid.appScope, this.onGridRowsRendered.bind(this));
        }

        private onRowSelectionChanged(): void {
            console.log('GrantsMobilityController.onRowSelectionChanged');
            this.selectedTaxItems = [...this.gridApi.selection.getSelectedRows()];
        }

        private saveInlineEditChanges(row: uic.UiGridRow, oldValue: any, newValue: any, columnDef: uic.UiGridColumnDef): void {
            console.log('GrantsMobilityController.saveInlineEditChanges', row, oldValue, newValue, columnDef);
        }
    }
    
    angular.module('admin.grants').controller('adminGrantsMobilityController', GrantsMobilityController);
})();
