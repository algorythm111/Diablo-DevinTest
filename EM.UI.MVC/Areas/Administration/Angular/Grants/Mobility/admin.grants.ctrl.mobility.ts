(() => {

    const tempData: MobilityTaxItem[] = [
        { fromDate: new Date(2020, 0, 1), manualMobilityPercentage: 33.33, taxGroup: {id: 2, value: 'Tax Group 2', description: '' }, toDate: new Date(2022, 0, 1) },
        { fromDate: new Date(2023, 0, 1), manualMobilityPercentage: 66.44, taxGroup: {id: 3, value: 'Tax Group 3', description: '' }, toDate: new Date(2024, 0, 1) }
    ];
    
    const checkEnd = (term: any, value: any, _: any, __: any): boolean => {
        term = term.replace(/\\/g, "");
        const now = moment(value);
        if (!value) { return false; }
        return !(term && moment(term).isBefore(now, "day"));
    };

    const checkStart = (term: any, value: any, _: any, __: any): boolean => {
        term = term.replace(/\\/g, "");
        const now = moment(value);
        if (!value) { return false; }
        return !(term && moment(term).isAfter(now, "day"));
    };
    
    class GrantsMobilityController implements ng.IController {
        static $inject: string[] = [
            '$localStorage',
            'grantService',
            'validationService'
        ];
        
        public mobilityTaxationForm: MobilityTaxationForm;
        public readonly gridOptions: uic.UiGridOptions;
        public mobilitySetting: MobilitySetting;
        public newTaxItem: MobilityTaxItem = {};
        public selectedTaxItems: MobilityTaxItem[] = [];

        private readonly safeForReadOnly: boolean;
        
        constructor($localStorage: LocalStorageService,
                    /** grantService must be public **/
                    public readonly grantService: GrantService,
                    private readonly validationService: ValidationService) {
            this.gridOptions = this.createGridOptions();
            this.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
            
            // ng-init directive is used elsewhere in admin/grants; $onInit won't be called by the runtime as a result
            this.$onInit();
        }
        
        public get disableDeleteButton(): boolean {
            return this.selectedTaxItems.length === 0;
        }
        
        public $onInit = (): void  => {
            console.log('GrantsMobilityController.$onInit');
        };

        public onAddNewTaxItemClick = (): void => {
            if (this.mobilityTaxationForm.$invalid) {
                this.validationService.setFormDirty(this.mobilityTaxationForm);
                return;
            }
            
            (this.gridOptions.data as any[]).push(this.newTaxItem);
            this.newTaxItem = null;
            this.mobilityTaxationForm.$setPristine();
        };

        public onDeleteSelectedItemsClick = (): void => {
            console.log('onDeleteSelectedItemsClick', this.selectedTaxItems);
        };
        
        private createGridOptions = (): uic.UiGridOptions => {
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
            const editableCellTemplate =
                      '<div class="ui-grid-cell-contents ui-grid-cellNav" ng-mouseenter="hover = true" ng-mouseleave="hover = false" title="TOOLTIP">' +
                      '{{ COL_FIELD CUSTOM_FILTERS }}' +
                      '<a class="btn btn-small" ng-mouseenter="hover" ng-style="hover ? { display: \'inline\' } : { display: \'none\' }">Edit</a>' +
                      '</div>';
            // const editableCellTemplate: string = this.safeForReadOnly 
            //     ? '<div class="ui-grid-cell-contents ui-grid-cellNav" ng-mouseenter="hover = true" ng-mouseleave="hover = false" title="TOOLTIP">' +
            //       '{{ COL_FIELD CUSTOM_FILTERS }}' +
            //       '<a class="btn btn-small" ng-mouseenter="hover" ng-style="hover ? { display: \'inline\' } : { display: \'none\' }">Edit</a>' +
            //       '</div>'
            //     : 'ui-grid/uiGridCell';
            
            return {
                columnDefs: [
                    {
                        cellTemplate: editableCellTemplate,
                        displayName: 'Tax Group',
                        editableCellTemplate:
                            '<form name="editTaxGroupForm">' +
                            '<input autocomplete="one-time-code" class="form-control" id="editTaxGroup" maxlength="100" name="taxGroup" ' +
                                   'ng-model="MODEL_COL_FIELD" placeholder="Start typing..." type="text" typeahead-min-length="0" ' +
                                   'typeahead-select-on-exact="true" typeahead-wait-ms="250" ' +
                                   'uib-typeahead="taxGroup.value as (taxGroup.value | sanitizeString) for taxGroup in ctrl.grantService.getTaxGroups($viewValue)" />' +
                            '</form>',
                        enableCellEdit: this.safeForReadOnly,
                        enableColumnMenu: false,
                        field: 'taxGroup.value',
                        minWidth: 150,
                        name: 'taxGroup'
                    },
                    {
                        cellClass: 'grid-align-center',
                        displayName: 'Calculated Mobility',
                        enableCellEdit: false,
                        enableColumnMenu: false,
                        field: 'calculatedMobilityPercentage',
                        minWidth: 150,
                        name: 'calculatedMobilityPercentage',
                        type: 'number'
                    },
                    {
                        cellClass: 'grid-align-center',
                        cellTemplate: editableCellTemplate,
                        displayName: 'Manual Mobility',
                        editableCellTemplate:
                            '<form name="editMobilityForm">' +
                            '<input type="number" id="editManualMobility" max="99.99" min="0.01" step="0.01" ng-model="MODEL_COL_FIELD" />' +
                            '</form>',
                        enableCellEdit: this.safeForReadOnly,
                        enableColumnMenu: false,
                        field: 'manualMobilityPercentage',
                        minWidth: 150,
                        name: 'manualMobilityPercentage',
                        type: 'number'
                    },
                    {
                        cellClass: 'grid-align-center',
                        cellFilter: 'date:"MM/dd/yyyy"',
                        cellTemplate: editableCellTemplate,
                        displayName: 'From Date',
                        editableCellTemplate: editDatePickerCellTemplate,
                        enableCellEdit: this.safeForReadOnly,
                        enableColumnMenu: false,
                        field: 'fromDate',
                        filterCellFiltered: true,
                        filterHeaderTemplate: dateHeaderTemplate,
                        filters: [{ condition: checkStart }, { condition: checkEnd }],
                        minWidth: 150,
                        name: 'fromDate',
                        type: 'date'
                    },
                    {
                        cellClass: 'grid-align-center',
                        cellFilter: 'date:"MM/dd/yyyy"',
                        cellTemplate: editableCellTemplate,
                        displayName: 'To Date',
                        editableCellTemplate: editDatePickerCellTemplate,
                        enableCellEdit: this.safeForReadOnly,
                        enableColumnMenu: false,
                        field: 'toDate',
                        filterCellFiltered: true,
                        filterHeaderTemplate: dateHeaderTemplate,
                        filters: [{ condition: checkStart }, { condition: checkEnd }],
                        minWidth: 150,
                        name: 'toDate',
                        type: 'date'
                    }
                ],
                data: [...tempData],
                enableColumnMenus: false,
                enableFiltering: true,
                enableRowSelection: true,
                enableSelectAll: true,
                onRegisterApi: this.onRegisterGridApi,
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
        };

        private onGridRowsRendered = (): void => {
            console.log('GrantsMobilityController.onGridRowsRendered');
        };
        
        private onRegisterGridApi = (api: uic.UiGridApi) => {
            console.log('GrantsMobilityController.onRegisterGridApi');
            this.gridApi = api;
            
            api.edit.on.afterCellEdit(api.grid.appScope, (row: uic.UiGridRow, columnDef: uic.UiGridColumnDef, newValue: any, oldValue: any): void => {
                this.saveInlineEditChanges(row, oldValue, newValue, columnDef);
            });
            
            api.selection.on.rowSelectionChanged(api.grid.appScope, () => {
                this.selectedTaxItems = [...api.selection.getSelectedRows()];
            });
            
            api.selection.on.rowSelectionChangedBatch(api.grid.appScope, () => {
                this.selectedTaxItems = [...api.selection.getSelectedRows()];
            });
            
            api.core.on.rowsRendered(api.grid.appScope, this.onGridRowsRendered);
        };
        
        private saveInlineEditChanges = (row: uic.UiGridRow, oldValue: any, newValue: any, columnDef: uic.UiGridColumnDef): void => {
            console.log('GrantsMobilityController.saveInlineEditChanges', row, oldValue, newValue, columnDef);
        };
    }
    
    angular.module('admin.grants').controller('adminGrantsMobilityController', GrantsMobilityController);
})();
