(() => {
    /**
     * TODO 
     */
    const checkEnd = (term: any, value: any, _: any, __: any): boolean => {
        term = term.replace(/\\/g, "");
        const now = moment(value);
        if (!value) { return false; }
        return !(term && moment(term).isBefore(now, "day"));
    };

    /**
     * TODO 
     */
    const checkStart = (term: any, value: any, _: any, __: any): boolean => {
        term = term.replace(/\\/g, "");
        const now = moment(value);
        if (!value) { return false; }
        return !(term && moment(term).isAfter(now, "day"));
    };

    class GrantsMobilityController implements ng.IController {
        static $inject: string[] = [
            '$scope',
            '$timeout',
            '$localStorage',
            'grantService',
            'grantGateway',
            'validationService',
            'grantValidationService',
            'uiAlertsService'
        ];

        public isLoading = false;
        public gridOptions: uic.UiGridOptions;
        public readonly mobilitySettingOptions = [
            { id: 1, value: 'Use Vest Dates' },
            { id: 2, value: 'Use Grant Life' }
        ];
        public selectedTaxItems: MobilityTaxItem[] = [];

        private gridApi: uic.UiGridApi;
        private readonly safeForReadOnly: boolean;

        constructor($scope: ng.IScope,
            $localStorage: LocalStorageService,
            /** grantService must be public **/
            public readonly grantService: GrantService,
            private readonly grantGateway: GrantGateway,
            private readonly validationService: ValidationService,
            private readonly grantValidationService: GrantValidationService,
            private readonly alertService: uic.UiAlertsService,
            private readonly $timeout: ng.ITimeoutService) {
            this.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
            this.gridOptions = this.createGridOptions();

            $scope.$watch(() => this.grantService.isInitialized.initialized,
                this.onGrantServiceInitializedChange.bind(this));
            $scope.$watch(() => this.grantValidationService.validationContext.mobilityEffectiveDates,
                this.onEffectiveDatesValidityChanged.bind(this));
            // ng-init directive is used elsewhere in admin/grants;
            // $onInit won't be called by the runtime as a result

            this.$onInit();
        }

        private get gridData(): MobilityTaxItem[] {
            return this.gridOptions.data as MobilityTaxItem[];
        }

        public $onInit(): void {
            if (this.grantService.isInitialized.initialized) {
                this.loadMobilityTaxItems();
            }
        }
        public onMobilitySettingChange(selectedSetting: number): void {
            // Step 1: Extract data

            this.loadMobilityTaxItems();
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
                        minWidth: 100,
                        name: 'taxGroup',
                        type: 'string'
                    },
                    {
                        cellClass: 'grid-align-center text-subdued',
                        displayName: 'Calculated %',
                        enableCellEdit: false,
                        enableColumnMenu: false,
                        field: 'calculatedMobility',
                        minWidth: 100,
                        name: 'calculatedMobilityPercentage',
                        type: 'number'
                    },
                    {
                        cellClass: 'grid-align-left',
                        cellTemplate: editableCellTemplate,
                        displayName: 'Manual %',
                        enableCellEdit: this.safeForReadOnly,
                        enableColumnMenu: false,
                        field: 'manualMobility',
                        minWidth: 100,
                        name: 'manualMobilityPercentage',
                        type: 'number'
                    },
                    {
                        cellClass: 'grid-align-left',
                        cellFilter: 'companyDate',
                        cellTemplate: 'ui-grid/uiGridCell',
                        displayName: 'Effective Begin Date',
                        editableCellTemplate: 'ui-grid/uiGridCell',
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
                        cellClass: 'grid-align-left',
                        cellFilter: 'companyDate',
                        cellTemplate: 'ui-grid/uiGridCell',
                        displayName: 'Effective End Date',
                        editableCellTemplate: 'ui-grid/uiGridCell',
                        enableCellEdit: this.safeForReadOnly,
                        enableColumnMenu: false,
                        field: 'toDate',
                        filterCellFiltered: true,
                        filterHeaderTemplate: dateHeaderTemplate,
                        filters: [{ condition: checkStart }, { condition: checkEnd }],
                        minWidth: 150,
                        name: 'toDate',
                        type: 'date'
                    },
                    {
                        cellClass: 'grid-align-left',
                        cellFilter: 'companyDate',
                        cellTemplate: 'ui-grid/uiGridCell',
                        displayName: 'Vest Date',
                        editableCellTemplate: 'ui-grid/uiGridCell',
                        enableCellEdit: false,
                        // enableColumnMenu: false,
                        field: 'vestDate',
                        filterCellFiltered: true,
                        filterHeaderTemplate: dateHeaderTemplate,
                        filters: [{ condition: checkStart }, { condition: checkEnd }],
                        minWidth: 250,
                        name: 'vestDate',
                        type: 'date'
                    },
                    {
                        displayName: 'Segment #',
                        enableCellEdit: false,
                        enableColumnMenu: false,
                        field: 'segmentNumber',
                        minWidth: 25,
                        name: 'segmentNumber',
                        type: 'string'
                    },
                    {
                        displayName: 'Numerator',
                        enableCellEdit: false,
                        enableColumnMenu: false,
                        field: 'numerator',
                        minWidth: 25,
                        name: 'numerator',
                        type: 'number'
                    },
                    {
                        displayName: 'Denominator',
                        enableCellEdit: false,
                        enableColumnMenu: false,
                        field: 'denominator',
                        minWidth: 25,
                        name: 'denominator',
                        type: 'number'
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
                    },
                    {
                        field: 'taxGroupLookupId',
                        name: 'taxGroupLookupId',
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

        private onEffectiveDatesValidityChanged(newValue: boolean, oldValue: boolean): void {
            if (newValue === oldValue || newValue) {
                this.alertService.clearAlerts();
                return;
            }

            this.alertService.clearAlerts();
            this.alertService.addDanger('One or more of the mobility tax item effective dates in the list are overlapping. Please adjust before continuing.')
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

            this.loadMobilityTaxItems();
        }

        /**
         * Handles the uiGrid register grid API event. Used to add our own event handlers.
         * @param api The wrapped uiGrid's gridApi instance.
         */
        private onRegisterGridApi(api: uic.UiGridApi): void {
            this.gridApi = api;

            api.edit.on.afterCellEdit(api.grid.appScope, this.saveInlineEditChanges.bind(this));

            api.selection.on.rowSelectionChanged(api.grid.appScope, this.onRowSelectionChanged.bind(this));
            api.selection.on.rowSelectionChangedBatch(api.grid.appScope, this.onRowSelectionChanged.bind(this));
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
            taxItem.calculatedMobility = 100;// this.calculatedMobility;

            if (columnDef.field === nameof<MobilityTaxItem>("fromDate") || columnDef.field === nameof<MobilityTaxItem>("toDate")) {
                // TODO figure out validation of all dates on edit; how to highlight the problem; how to revert
                this.grantValidationService.validationContext.mobilityEffectiveDates = this.validateEffectiveDates();
            }
        }

        /**
         * Validates a new mobility tax item to/from dates before the new item is added to the grid.
         * @param newFromDate The new 'To' date to validate.
         * @param newToDate The new 'From' date to validate.
         * @returns true if the to/from dates are good without overlapping the to/from dates already in the grid; otherwise, false.
         */
        private validateDate(newFromDate: Date, newToDate: Date): boolean {
            if (moment(newFromDate).isSameOrAfter(newToDate) || moment(newToDate).isSameOrBefore(newFromDate)) {
                return false;
            }

            for (let index = 0; index < this.gridOptions.data.length; index++) {
                const currentItem = this.gridData[index];
                if (moment(newFromDate).isSameOrAfter(currentItem.fromDate) && moment(newFromDate).isSameOrBefore(currentItem.toDate)) {
                    return false;
                }
            }

            return true;
        }

        /**
         * Validates all effective dates in the grid to be sure there are no overlaps.
         * @returns true if the to/from dates are good without overlapping each other; otherwise, false.
         */
        private validateEffectiveDates(): boolean {
            let result = true;

            for (let index = 0; index < this.gridOptions.data.length; index++) {
                const currentItem = this.gridData[index];

                if (moment(currentItem.toDate).isSameOrBefore(currentItem.fromDate) || moment(currentItem.fromDate).isSameOrAfter(currentItem.toDate)) {
                    result = false;
                    break;
                }

                this.gridData.filter(mti => mti !== currentItem).forEach(i => {
                    // test for overlaps in to/from dates - gaps are OK
                    // there's an overlap if both 1 and 2 are true
                    // 1. the from date is before the current item's to/from date or after the current item's to/from date
                    // 2. the to date is before the current item's to/from date or after the current item's to/from date
                    result = (
                        (moment(currentItem.fromDate).isBefore(i.fromDate) && moment(currentItem.fromDate).isBefore(i.toDate) ||
                            (moment(currentItem.fromDate).isAfter(i.fromDate) && moment(currentItem.fromDate).isAfter(i.toDate))) &&
                        (moment(currentItem.toDate).isBefore(i.fromDate) && moment(currentItem.toDate).isBefore(i.toDate) ||
                            (moment(currentItem.toDate).isAfter(i.fromDate) && moment(currentItem.toDate).isAfter(i.toDate)))
                    );

                    if (!result) { return; }
                });

                if (!result) { break; }
            }

            return result;
        }

        private loadMobilityTaxItems(): void {

            if (!this.grantService.grant.mobilityEnabled) {
                this.$timeout(() => {
                    this.alertService.addWarning('Mobility is disabled for this grant.');
                });
                this.gridOptions.data = [];
                return;
            }

            this.isLoading = true;
            this.alertService.clearAlerts();

            const grantId = this.grantService.grant.id;
            const mobilitySetting = this.grantService.grant.mobilitySetting;
            const isOptionGrant = !this.grantService.isAward;

            this.getMobilityTaxItems(grantId, mobilitySetting, isOptionGrant)
                .then((response: any) => {
                    const apiData = response.data || response;
                    this.gridOptions.data = apiData;

                    this.grantService.grant.mobilityTaxItems = this.gridOptions.data as MobilityTaxItem[];
                    if (this.gridApi) {
                        this.gridApi.core.refresh();
                    }
                })
                .catch((error: any) => {
                    this.alertService.addDanger('Failed to load mobility taxation data.');
                    console.error('Error fetching mobility data:', error);
                })
                .finally(() => {
                    this.isLoading = false;
                });
        }

        private getMobilityTaxItems(grantId, mobilitySetting, isOptionGrant) {
            const promise = this.grantGateway.getMobilityTaxItems(grantId, mobilitySetting, isOptionGrant);
            return promise;
        }
    }

    angular.module('admin.grants').controller('adminGrantsMobilityController', GrantsMobilityController);
})();
