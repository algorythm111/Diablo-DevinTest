namespace admin.analytics {

  class ScenarioAdjustmentSubList {
  
    //#region Inputs
    options: any;
    selectedrows: any;
    selectionRowHeaderWidth?: number = 80;
    enableRowSelection?: boolean = true;
    enableSelectAll?: boolean = true
    selectedRows: any[];
    higherFixedHeight?: any;
    saveChanges: Function;
    onClickFunc: Function;
    onfilterchangedfunc: Function;
    useExtraLargeHeight?: number;
    filteredRows?: any;
    dirFunctionExporter: any
    //#endregion

    gridOptions: any;
    grid: any;

    get filterSelected() {
      return (term, value, row, column) =>term == value;
    }

    get checkStart() {
      return (term, value, row, column) => {
        term = term.replace(/\\/g, "");
        var now = moment(value);
        if (!value) {
          return false;
        }
        if (term) {
          if (moment(term).isAfter(now, 'day')) return false;
        }
        return true;
      }
  }

  get checkEnd() {
    return (term, value, row, column) => {
    term = term.replace(/\\/g, "");
      var now = moment(value);
      if (!value) {
        return false;
      }
      if (term) {
        if (moment(term).isBefore(now, 'day')) return false;;
      }
      return true;
    }
  }

    constructor(private $scope, private uiGridConstants, ) {
      this.init();
    }

    init() {
      this.selectedrows = this.selectedrows || [];
      this.gridOptions = this.options || {};

      this.gridOptions.selectionRowHeaderWidth = this.selectionRowHeaderWidth;
      if (angular.isUndefined(this.selectionRowHeaderWidth)) {
        this.gridOptions.selectionRowHeaderWidth = 80;
      }

      this.gridOptions.enableRowSelection = this.enableRowSelection;
      if (angular.isUndefined(this.enableRowSelection)) {
        this.gridOptions.enableRowSelection = true;
      }

      this.gridOptions.enableSelectAll = this.enableSelectAll;
      if (angular.isUndefined(this.enableSelectAll)) {
        this.gridOptions.enableSelectAll = true;
      }

      if (angular.isUndefined(this.higherFixedHeight)) {
        this.higherFixedHeight = false;
      }

      this.gridOptions.rowHeight = 40;
      this.gridOptions.enableFiltering = false;

      this.$scope.onClick = (row) => this.onClick1(row);

      // setting up grid api
      this.gridOptions.onRegisterApi = gridApi => this.onRegisterApi(gridApi);

      if (this.dirFunctionExporter) {
        // add your functions here

      }

      this.initTemplates();

      // wire up the link to the detail page
      this.$scope.onClick = (row, $event) => this.onClick2(row, $event); 
    }

    initTemplates() {
      if (this.onClickFunc) {
        this.gridOptions.rowTemplate = `
          <div ng-click=\"grid.appScope.onClick(row, $event)\"
          ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\"
          class=\"ui-grid-cell\"
          ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader }\"
          ui-grid-cell >
          </div>
        `;
      }

      if (this.gridOptions.allowRowClick) {
        this.gridOptions.rowTemplate = `
          <div ng-click=\"grid.appScope.onClick(row, $event)\" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\"
            class=\"ui-grid-cell\"
            ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved }\"
            ui-grid-cell >
          </div>"
        `;
      }

      if (this.gridOptions.allowCheckboxRemoval) {
        this.gridOptions.rowTemplate = `
          <div ng-click=\"grid.appScope.onClick(row, $event)\" ng-repeat=\"(colRenderIndex, col) in colContainer.renderedColumns track by col.colDef.name\"
            class=\"ui-grid-cell\"
            ng-class=\"{ 'ui-grid-row-header-cell': col.isRowHeader, 'ui-grid-remove-row-checkbox': row.entity.isCheckboxRemoved }\"
            ui-grid-cell >
          </div>
        `;
      }

      this.gridOptions.columnDefs.forEach(function (columnDef) {
        if (!columnDef.minWidth) {
          columnDef.minWidth = 200;
        }
        columnDef.maxWidth = 10000;
        columnDef.enableCellEdit = columnDef.enableCellEdit && this.safeForReadOnly;
        if (!columnDef.cellTemplate && columnDef.enableCellEdit) {
          columnDef
            .cellTemplate = `
              <div class=\"ui-grid-cell-contents ui-grid-cellNav \"ng-mouseenter=\"hover = true\" ng-mouseleave=\"hover = false\" title=\"TOOLTIP\"> {{COL_FIELD CUSTOM_FILTERS}}
              <a class=\"btn btn-small\"  \"ng-mouseenter=\"hover = true\"  ng-style=\"hover ? {display: 'inline', color: '#e34700'} : {display: 'none'}\">
              Edit"
              </a>"
              </div>
          `;
        }
        if (columnDef.filter && columnDef.filter.type === 'select') {
          columnDef.filter = {
            type: this.uiGridConstants.filter.SELECT,
            condition: this.filterSelected
          }
        }// if the column def is a date, add the specific date style filters
        if (angular.isDefined(columnDef.type)) {
          if (columnDef.type === 'date') {
            columnDef.filterHeaderTemplate = `
              <div class="ui-grid-filter-container"><input style="display:inline; width:45%" placeholder="From"
               class="ui-grid-filter-input" type="text" ng-model="col.filters[0].term"/>
                <input style="display:inline; width:50%" placeholder="To" class="ui-grid-filter-input"
                 type="text" ng-model="col.filters[1].term"/>
              </div>
            `,
            columnDef.filters = [{ condition: this.checkStart }, { condition: this.checkEnd }];
          }
        }
      });
    }

    onClick1(row) {
      if (angular.isDefined(this.onClickFunc)) {
        const pathArray = window.location.pathname.split('/');
        pathArray.pop();
        const grantType = pathArray.pop();
        row.entity.grantType = grantType;
        this.onClickFunc()(row.entity);
      }
    }

    onClick2(row, $event) {
      if (angular.isDefined(this.onClickFunc)) {
        this.onClickFunc()(row.entity);
      }
    }

    onRegisterApi(gridApi) {
      this.grid = gridApi.grid;
      this.$scope.gridApi = gridApi;

      this.$scope.gridApi.selection.on.rowSelectionChanged(this.$scope,
        () => this.selectedRows = this.$scope.gridApi.selection.getSelectedRows()
      );

      this.$scope.gridApi.selection.on.rowSelectionChangedBatch(this.$scope,
        () => this.selectedRows = this.$scope.gridApi.selection.getSelectedRows()
      );

      this.$scope.gridApi.edit.on.afterCellEdit(this.$scope,
        (rowEntity, colDef, newValue, oldValue) => this.saveChanges
         ? this.saveChanges(rowEntity, oldValue, colDef)
         : null
        );

      this.$scope.gridApi.core.on.rowsRendered(this.$scope, () => this.onRowsRendered());

      this.$scope.gridApi.core.on.filterChanged(this.$scope, () => {
        if (angular.isDefined(this.onfilterchangedfunc)) {
          this.onfilterchangedfunc();
        }
      });

    }

    onRowsRendered() {

      // load the possible values for select filters
      const grid = this.grid;
      const gridCols = grid.columns;

      for (let i = 1; i < gridCols.length; i++) {
        const column = gridCols[i];
        if (column.filters[0].type === 'select') {
          const columnData = [];
          grid.rows.forEach((row, index) => {
            const cellValue = grid.getCellDisplayValue(row, column);
            if (columnData.indexOf(cellValue) < 0) {
              columnData.push(grid.getCellDisplayValue(row, column));
            }
          });
          let selectOptions = [];
          columnData.forEach((value, index) => {
            if (value) {
              selectOptions.push({
                value: value,
                label: value
              });
            }
          });

          if (column.filter.selectOptions) {
            if (column.filter.selectOptions.length > 0) {
              selectOptions = column.filter.selectOptions;
            }
          }

          column.filter.selectOptions = selectOptions.sort((a, b) => {
            if (a.label > b.label) {
              return 1;
            } else if (a.label < b.label) {
              return -1;
            }
            return 0;
          });
        }
      }

      this.filteredRows = this.$scope.gridApi.core.getVisibleRows(this.$scope.gridApi.grid).length;

    }

  }

  (function () {
    angular.module('admin.analytics').directive('scenarioAdjustmentSubList', dirFn);
    dirFn.$inject = ['uiGridConstants', '$timeout'];

    function dirFn(uiGridConstants, $timeout) {

      return {
        restrict: 'EA',
        link: function (scope, element, attrs) {
          if (attrs.customclass) { // so far just support one class
            element.addClass(attrs.customclass);
          }
        },
        scope: {
          options: '=options',
          selectionRowHeaderWidth: '@?selectionrowheaderwidth', // optional, default 80
          enableRowSelection: '@?enablerowselection', // optional, default true
          enableSelectAll: '@?enableselectall', // optional, default true
          selectedRows: '=selectedrows', // for delete selected
          higherFixedHeight: '=?higherfixedheight', // optional, higher fixed height
          saveChanges: '=?savechanges', // optional, using it to call save in-cell editing function
          onClickFunc: '&?onclickfunc', // function to call on row click. the row will be passed in as a parameter
          onfilterchangedfunc: '&?onfilterchangedfunc', // function to call on grid filter changed
          useExtraLargeHeight: '@?useextralargeheight', // optional, extra large height, which is greater than higherFixedHeight. This is a workaround since class="{{expression}}" binding is not working
          filteredRows: '=?filteredrows', //optional, used to pass back the filtered rows number
          dirFunctionExporter: '=?dirfunctionexporter'
        },
        controller: ['$scope', 'uiGridConstants', ScenarioAdjustmentSubList],
        controllerAs: 'vm',
        bindToController: true,
        template: `
          <div ui-grid="vm.gridOptions"
            ui-grid-selection
            ui-grid-edit
            ui-grid-validate>
          </div>
        `
      } as any
    }
  })();

}
