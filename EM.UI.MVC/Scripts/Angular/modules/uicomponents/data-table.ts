/* eslint-disable @typescript-eslint/indent */
module Uic {
    import IController = ng.IController;
    import IDirective = ng.IDirective;
    import ILocationService = ng.ILocationService;
    import IModalService = ng.ui.bootstrap.IModalService;
    import IQService = ng.IQService;
    import IRootElementService = ng.IRootElementService;
    import IScope = ng.IScope;
    import ITimeoutService = ng.ITimeoutService;
    import IUiGridConstants = uiGrid.IUiGridConstants;

    export interface IDataTableScope extends IScope {
        gridApi: uiGrid.IGridApiOf<any>;

        actionlist: any[];
        enableserverfiltering: boolean;
        appscopeprovider: any;
        callingDataPager: any;
        columndefs: any;
        datapager: any;
        datasourcepromise: any;
        datatransformer: any;
        detailrelativeurl: any;
        disableColumnChooser: boolean;
        disableFilterPicker: boolean;
        enableCheckboxRemoved: boolean;
        enabledatepicker: boolean;
        enableServerFiltering: boolean;
        excludeexport: boolean;
        forceserverfilter: boolean;
        hideActionButtons: boolean;
        hideHeader: boolean;
        name: string;
        onclickcolfunc: any;
        onclickfunc: any;
        onfilterchangedfunc: any;
        pagesource: any;
        preventRowClick: boolean;
        preventRowSelection: boolean;
        refreshAfterDelFn: any;
        rowSelectionLimit: any;
        selectedrows: any;
        serverSideFilterOptions: any;
        spinnerstatus: any;
        staticData: any;
        totalAvailableRows: number;
        useGridAlert: boolean;
    }

    export class DataTable implements IController {
        public static $inject = [
            "$scope",
            "$element",
            "$localStorage",
            "$location",
            "$q",
            "$sessionStorage",
            "$timeout",
            "$uibModal",
            "uiGridConstants"
        ];

        //#region public fields

        public actions: any[] = [];
        public excludeExport: boolean = false;

        public hideActionButtons: boolean = false;
        public selectedRows: any[] = [];

        //#endregion

        //#region private fields
        private dataExportFormat: string = "csv";
        private dataExportColumns: string = "";
        private dataExportRows: string = "";

        private gridApi: uiGrid.IGridApiOf<any>;

        //#endregion

        constructor(
            private readonly $scope: IDataTableScope,
            private readonly $element: IRootElementService,
            private readonly $localStorage: LocalStorageService,
            private readonly $location: ILocationService,
            private readonly $q: IQService,
            private readonly $sessionStorage: any,
            private readonly $timeout: ITimeoutService,
            private readonly $uibModal: IModalService,
            private readonly uiGridConstants: IUiGridConstants) { }

        public $onInit(): void {
            this.actions = this.completeActionList(this.$scope.actionlist);
            this.excludeExport = this.$scope.excludeexport;

            this.gridApi = this.$scope.gridApi;
            this.hideActionButtons = this.$scope.hideActionButtons;

            this.selectedRows = this.$scope.selectedrows;
        }

        //#region private methods

        private completeActionList(actionList: any[]): any {
            if (!this.hideActionButtons && angular.isDefined(actionList)) {
                if (!this.excludeExport && !actionList.some(x => x.displayName === 'EXPORT ALL')) {
                    actionList.push({
                        action: this.exportAllFunction,
                        disabled: true,
                        displayName: "EXPORT ALL"
                    });
                }

                // torch the "export" action and re-hydrate it based on our selection state
                var exportIndex1 = _.findLastIndex(actionList, { displayName: "EXPORT SELECTED" });
                if (exportIndex1 > -1) {
                    actionList.splice(exportIndex1, 1);
                }

                let disabled;
                let dataExportRows;

                if (this.selectedRows.length > 0) {
                    disabled = false;
                    dataExportRows = "selected";
                } else {
                    disabled = true;
                    dataExportRows = "visible";
                }

                if (this.excludeExport) { return actionList; }

                actionList.push({
                    action: this.exportFunction,
                    dataExportColumns: "all",
                    dataExportFormat: "csv",
                    dataExportRows: dataExportRows,
                    disabled: disabled,
                    displayName: "EXPORT SELECTED"
                });

                return actionList;
            };
        }

        private exportAllFunction() {
            this.$uibModal.open({
                backdrop: 'static',
                controller: 'listpageExportController',
                controllerAs: 'ctrl',
                keyboard: false,
                scope: this.$scope,
                size: 'md',
                templateUrl: `${Uic.modulePath}/listpage.export.template.html`
            });
        }

        private exportFunction() {
            if (this.dataExportFormat === 'csv') {
                this.$scope.gridApi.exporter.csvExport(this.dataExportRows, this.dataExportColumns); //, this.dataExportFormat);
            } else if (this.dataExportFormat === 'pdf') {
                this.$scope.gridApi.exporter.pdfExport(this.dataExportRows, this.dataExportColumns); //, this.dataExportFormat);
            };
        }

        //#endregion
    }

    export const dataTableDirective = ($localStorage: LocalStorageService,
        $location: ILocationService,
        $q: IQService,
        $sessionStorage: any,
        $timeout: ITimeoutService,
        $uibModal: IModalService,
        uiGridConstants: IUiGridConstants): IDirective<IDataTableScope> => {

        const dataTableController = DataTable;

        const directive: IDirective<IDataTableScope> = {
            bindToController: true,
            controller: [
                "$scope",
                "$element",
                "$localStorage",
                "$location",
                "$q",
                "$sessionStorage",
                "$timeout",
                "$uibModal",
                "uiGridConstants",
                dataTableController
            ],
            controllerAs: "vm",
            restrict: "EA",
            scope: {
                actionlist: "=actionlist", // array of actions that can be done on this page. Key = display name, Value = function to fire
                appscopeprovider: "=?appscopeprovider", // optional link to an external scope
                callingDataPager: "&?callingdatapager", // optional, use it to call data pager as if refreshing the data without page reload
                columndefs: "=columndefs", // list of columns to initially be displayed in the grid
                datapager: "&?datapager", // function to get a page of data. IF USED WITH STATICDATA, MUST BE VERY CAREFUL.
                datasourcepromise: "=?datasourcepromise", // array of data that will be displayed in the grid. for static display. DO NOT USE WITH DATA PAGER.
                datatransformer: "&?datatransformer", // once grid resolves the data promise, this can optionally transform the data
                detailrelativeurl: "=detailrelativeurl", // grid will use this as a base url for detail pages
                disableColumnChooser: "@disablecolumnchooser", // object containing things that should be local to the ui-grid scope
                disableFilterPicker: "=?disablefilterpicker", // Optional. When true, hides the Filter Picker dropdown
                enableCheckboxRemoved: "=?enablecheckboxremoved", // optional, if enabled, checkboxes on the rows will be removed by having an additional properity isCheckboxRemoved in row.entity, isCheckboxRemoved has to be added manually
                enabledatepicker: "=?enabledatepicker", // optional date picker enabled
                enableServerFiltering: "@?enableserverfiltering", // if true, allow server side filtering/sorting if over a certain record level
                excludeexport: "@?excludeexport", // optional for excluding the export button
                forceserverfilter: "@?forceserverfilter",  // force grid to use data from data pager and use filters from server.
                hideActionButtons: "@?hideactionbuttons", // optional boolean value showing the action drop down
                hideHeader: "@?hideheader", // hide header row
                name: "@name",// name of the list page that appears in the upper left
                onclickcolfunc: "&?onclickcolfunc", // cell specific function on click. the row and column field will be passed in as a parameter.
                onclickfunc: "&?onclickfunc", // function to call on row click. the row will be passed in as a parameter. disabled detailrelativeurl if used
                onfilterchangedfunc: "&?onfilterchangedfunc", // function to call on grid filter changed
                pagesource: "=pagesource", // used to know where this directive is hosted off. TODO - don't do this and find a better way
                preventRowClick: "@?preventrowclick", // prevents the onclick on the entire row
                preventRowSelection: "@preventrowselection", // hides the selection boxes
                refreshAfterDelFn: "&?refreshafterdelfn", //optional, use it to call the refresh grid function after a delete action, or use $state.reload()
                rowSelectionLimit: "=?rowselectionlimit", // limit the number of rows that can be selected at a time to 1... it could be expanded later if we want to limit it to more than 1
                selectedrows: "=?selectedrows", // optional selected rows
                serverSideFilterOptions: "=?serverfilterpromise", // mapping of column defs to fixed values to appear in a select filter type
                spinnerstatus: "=?spinnerstatus", // optional spinner status boolean value
                staticData: "=?staticdata", // optional static data. IF USED WITH DATAPAGER, MUST BE VERY CAREFUL. No recommend to use static data if data source promise can be used!!
                totalAvailableRows: "=?totalavailablerows", // optional, number of available rows from the server, particularly used with dataPager + staticData or staticData alone
                useGridAlert: "@?usegridalert" //optional, use it to prevent two alerts when two
            },
            templateUrl: `${Uic.modulePath}/datatable.template.html`
        };

        return directive;
    };

    dataTableDirective.$inject = [
        "$localStorage",
        "$location",
        "$q",
        "$sessionStorage",
        "$timeout",
        "$uibModal",
        "uiGridConstants"
    ];
}

(() => {
    Uic.uicModule.directive("dataTable", Uic.dataTableDirective);
})();
