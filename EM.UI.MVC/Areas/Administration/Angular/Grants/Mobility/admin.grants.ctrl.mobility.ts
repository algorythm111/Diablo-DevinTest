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
            '$localStorage',
            'grantService',
            'validationService',
            'grantValidationService',
            'uiAlertsService'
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
            private readonly validationService: ValidationService,
            private readonly grantValidationService: GrantValidationService,
            private readonly alertService: uic.UiAlertsService) {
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

        public get disableDeleteButton(): boolean {
            return this.selectedTaxItems.length === 0;
        }

        private get gridData(): MobilityTaxItem[] {
            return this.gridOptions.data as MobilityTaxItem[];
        }

        public $onInit(): void {
            this.gridOptions.data = angular.isArray(this.grantService.grant.mobilityTaxItems)
                ? this.grantService.grant.mobilityTaxItems
                : [];

           // this.reLoadDefaultValues();
        }
        public onMobilitySettingChange(selectedSetting: number): void {
            // Step 1: Extract data
         
            this.reLoadDefaultValues();
        }

        private reLoadDefaultValues() {
            const data = this.gridOptions.data;
            this.gridOptions.data = [];

            // Step 2: Use a Set to track unique keys, and an array to store unique records
            const uniqueRecords: any[] = [];
            const seenKeys = new Set<string>();

            // Step 3: Loop through data and construct a unique key from the 4 columns
            for (const record of data) {
                const key = `${record.taxGroupName}|${record.manualMobility}|${record.fromDate}|${record.toDate}|${record.taxGroupLookupId}`;

                if (!seenKeys.has(key)) {
                    seenKeys.add(key);
                    uniqueRecords.push(record);
                }
            }
            var vestingSchedulesLength =  this.grantService.schedule.vestingSchedules.length;
            // Step 4: Loop through the unique records
            for (const unique of uniqueRecords) {

                const fromDate = new Date(unique.fromDate);
                const toDate = new Date(unique.toDate);
                const grantDate = new Date(this.grantService.grant.grantDate);
                const vestingLastDate = new Date(this.grantService.grantLastVestDate);
                var vestingStartDate = new Date(this.grantService.schedule.vestingSchedules[vestingSchedulesLength - 1].vestingStart);
                var startDate = new Date(fromDate > grantDate && fromDate < vestingLastDate ? unique.fromDate : this.grantService.grant.grantDate);
                var endDate = new Date(toDate > vestingLastDate ? vestingLastDate : unique.toDate);
                var id = unique.Id;

                if (fromDate > vestingLastDate) {
                    continue;
                }
                const lastSchedule = this.grantService.schedule.vestingSchedules.at(-1);

                const segments = lastSchedule?.vestingSegments
                    ?.slice()
                    .sort((a, b) => new Date(a.vestDate).getTime() - new Date(b.vestDate).getTime()) || [];

                let numerator1 = 0;
                for (let i = 0; i < segments.length; i++) {
                    const currentVestDate = new Date(new Date(segments[i].vestDate).setDate(new Date(segments[i].vestDate).getDate() - 1));
                    const prevVestDate = i === 0 ? grantDate : new Date(segments[i - 1].vestDate);

                    const segmentStart = prevVestDate;
                    const segmentEnd = currentVestDate;

                    // Denominator: Total days in the vesting period
                   

                    const overlapStart1 = this.grantService.grant.mobilitySetting == 1 ? segmentStart : grantDate;

                    // Numerator: Overlapping days with (startDate, endDate)
                    const overlapStart = startDate >= overlapStart1 ? startDate : segmentStart;
                    const overlapEnd = endDate < segmentEnd ? endDate : segmentEnd;

                    const numerator = overlapEnd >= overlapStart ? this.getDaysBetweenDates(overlapStart, overlapEnd) : 0;
                   

                    if (numerator1 == numerator && this.grantService.grant.mobilitySetting == 2) {
                        continue;
                    }
                        numerator1 = numerator;
                    const denominator = this.getDaysBetweenDates(this.grantService.grant.mobilitySetting == 1 ? prevVestDate : grantDate, segmentEnd);
                    const calculatedMobility = this.calculateMobilityPercentage(numerator, denominator);
                    if (calculatedMobility > 0) {

                        const newTaxItem: MobilityTaxItem = {
                            id: id,
                            segmentNumber: segments[i].segmentNumber,
                            calculatedMobility: calculatedMobility,
                            fromDate: unique.fromDate,
                            grantId: this.grantService.isAward ? null : this.grantService.grant.id,
                            manualMobility: unique.manualMobilityPercentage,
                            rsAwardId: this.grantService.isAward ? this.grantService.grant.id : null,
                            taxGroupLookupId: unique.taxGroupLookupId,
                            taxGroupName: unique.taxGroupName,
                            toDate: unique.toDate,
                            vestDate: `${this.formatDateToMMDDYYYY(segmentStart)} to ${this.formatDateToMMDDYYYY(segmentEnd)}`,
                            numerator: numerator,
                            denominator: denominator,
                            mobilitySettingType: this.grantService.grant.mobilitySetting
                        };

                        this.newTaxItem.fromDate = null;
                        this.newTaxItem.manualMobilityPercentage = null;
                        this.newTaxItem.taxGroup = null;
                        this.newTaxItem.toDate = null;

                        this.gridData.push(newTaxItem);
                    }
                }
            }
            this.grantService.grant.mobilityTaxItems = this.gridOptions.data;
        }
        private formatDateToMMDDYYYY(date: Date): string {
            const mm = String(date.getMonth() + 1).padStart(2, '0'); // Months are 0-based
            const dd = String(date.getDate()).padStart(2, '0');
            const yyyy = date.getFullYear();
            return `${mm}/${dd}/${yyyy}`;
        }
         

        public onAddNewTaxItemClick(): void {
            this.alertService.clearAlerts();

            if (!this.validateDate(this.newTaxItem.fromDate, this.newTaxItem.toDate)) {
                this.alertService.addDanger('The effective dates entered overlap with one or more tax item\'s effective dates already on the list.');
                this.validationService.setFormDirty(this.newTaxItemForm);
                return;
            }

            if (this.newTaxItemForm.$invalid) {
                this.validationService.setFormDirty(this.newTaxItemForm);
                return;
            }
            var vestingSchedulesLength = this.grantService.schedule.vestingSchedules.length;

            const fromDate = new Date(this.newTaxItemForm.fromDate.$modelValue);
            const toDate = new Date(this.newTaxItemForm.toDate.$modelValue);
            const grantDate = new Date(this.grantService.grant.grantDate);
            const vestingLastDate = new Date(this.grantService.grantLastVestDate);
            var vestingStartDate = new Date(this.grantService.schedule.vestingSchedules[vestingSchedulesLength - 1].vestingStart);
            var startDate = new Date(fromDate > grantDate && fromDate < vestingLastDate ? this.newTaxItemForm.fromDate.$modelValue : this.grantService.grant.grantDate);
            var endDate = new Date( toDate > vestingLastDate ? vestingLastDate : this.newTaxItemForm.toDate.$modelValue);
            if (fromDate > vestingLastDate) {
                return;
            }
            //const segments = this.grantService.schedule.vestingSchedules
            //    .flatMap(schedule => schedule.vestingSegments)
            //    .sort((a, b) => new Date(a.vestDate).getTime() - new Date(b.vestDate).getTime());

            const lastSchedule = this.grantService.schedule.vestingSchedules.at(-1);

            const segments = lastSchedule?.vestingSegments
                ?.slice()
                .sort((a, b) => new Date(a.vestDate).getTime() - new Date(b.vestDate).getTime()) || [];
            let numerator1 = 0;
            for (let i = 0; i < segments.length; i++) {
                 
                const currentVestDate = new Date(new Date(segments[i].vestDate).setDate(new Date(segments[i].vestDate).getDate() - 1));
                const prevVestDate = i === 0 ? grantDate : new Date(segments[i - 1].vestDate);

                const segmentStart =  prevVestDate;
                const segmentEnd = currentVestDate;

                // Denominator: Total days in the vesting period
                const denominator = this.getDaysBetweenDates(this.grantService.grant.mobilitySetting == 1 ? prevVestDate : grantDate, segmentEnd);

                const overlapStart1 = this.grantService.grant.mobilitySetting == 1 ? segmentStart : grantDate;

                // Numerator: Overlapping days with (startDate, endDate)
                const overlapStart = startDate >= overlapStart1 ? startDate : segmentStart;
                const overlapEnd = endDate < segmentEnd ? endDate : segmentEnd;

                const numerator = overlapEnd >= overlapStart ? this.getDaysBetweenDates(overlapStart, overlapEnd)  : 0;
                const calculatedMobility = this.calculateMobilityPercentage(numerator, denominator);

                if (numerator1 == numerator && this.grantService.grant.mobilitySetting == 2) {
                    continue;
                }
                numerator1 = numerator;
                 
                if (calculatedMobility > 0) {

                    const newTaxItem: MobilityTaxItem = {
                        segmentNumber: segments[i].segmentNumber,
                        calculatedMobility: calculatedMobility,
                        fromDate: this.newTaxItemForm.fromDate.$modelValue,
                        grantId: this.grantService.isAward ? null : this.grantService.grant.id,
                        manualMobility: this.newTaxItemForm.manualMobilityPercentage.$modelValue,
                        rsAwardId: this.grantService.isAward ? this.grantService.grant.id : null,
                        taxGroupLookupId: this.newTaxItemForm.taxGroup.$modelValue.id,
                        taxGroupName: this.newTaxItemForm.taxGroup.$modelValue.value,
                        toDate: this.newTaxItemForm.toDate.$modelValue,
                        vestDate: `${this.formatDateToMMDDYYYY(segmentStart)} to ${this.formatDateToMMDDYYYY(segmentEnd)}`,
                        numerator: numerator,
                        denominator: denominator,
                        mobilitySettingType : this.grantService.grant.mobilitySetting
                    };

                    this.newTaxItem.fromDate = null;
                    this.newTaxItem.manualMobilityPercentage = null;
                    this.newTaxItem.taxGroup = null;
                    this.newTaxItem.toDate = null;
                    
                    this.gridData.push(newTaxItem);
                }
            }
            this.newTaxItemForm.$setPristine();
             
           
            this.grantService.grant.mobilityTaxItems = this.gridData;
        }

      

        public onDeleteSelectedItemsClick(): void {
            this.selectedTaxItems.forEach((sti: MobilityTaxItem) => {
                const index = this.gridData.indexOf(sti);
                this.gridData.splice(index, 1);
            });
            this.selectedTaxItems = [];

            this.grantService.grant.mobilityTaxItems = this.gridData;
        }

        private getVestingSegmentForDate(givenDate: Date, mobilitySetting: number): any | undefined {

            //const vestingSegments = this.grantService.schedule.vestingSchedules
            //    .flatMap(schedule => schedule.vestingSegments)
            //    .sort((a, b) => new Date(a.vestDate).getTime() - new Date(b.vestDate).getTime());

            const lastSchedule = this.grantService.schedule.vestingSchedules.at(-1);

            const vestingSegments = lastSchedule?.vestingSegments
                ?.slice()
                .sort((a, b) => new Date(a.vestDate).getTime() - new Date(b.vestDate).getTime()) || [];

            const last = new Date(vestingSegments[vestingSegments.length - 1].vestDate);
            if (vestingSegments.length == 1) {
                return this.getDaysBetweenDates(givenDate, last);
            }
            else {
                for (let i = 0; i < vestingSegments.length - 1; i++) {
                    const start = new Date(vestingSegments[i].vestDate);
                    const end = new Date(vestingSegments[i + 1].vestDate);

                    if (givenDate >= start && givenDate < end) {
                        const fromDate = mobilitySetting === 1
                            ? start
                            : mobilitySetting === 2
                                ? new Date(this.grantService.grant.grantDate)
                                : null;

                        return fromDate ? this.getDaysBetweenDates(fromDate, end) : null;
                    }
                }

                // Optionally handle if the givenDate is on or after the last segment's vestDate

                const first = (vestingSegments.length == 1) ? last : mobilitySetting == 2 ? new Date(this.grantService.grant.grantDate) : new Date(vestingSegments[vestingSegments.length - 2].vestDate);

                if (givenDate >= last) {
                    return this.getDaysBetweenDates(first, last);
                }
            }

            return undefined;
        }


        private getDaysBetweenDates(startDate: Date, endDate: Date): number {

            const oneDayMs = 1000 * 60 * 60 * 24;
            const start = new Date(startDate).setHours(0, 0, 0, 0);
            const end = new Date(endDate).setHours(0, 0, 0, 0);
            const diffMs = end - start;
            const totalDays = Math.round(diffMs / oneDayMs);

            // Count leap days (Feb 29)
            let leapDays = 0;
            const startYear = new Date(startDate).getFullYear();
            const endYear = new Date(endDate).getFullYear();

            for (let year = startYear; year <= endYear; year++) {
                if (this.isLeapYear(year)) {
                    const leapDay = new Date(year, 1, 29); // Feb 29
                    if (leapDay >= startDate && leapDay <= endDate) {
                        leapDays++;
                    }
                }
            }

            return totalDays + 1;
        }

        private isLeapYear(year: number): boolean {
            return (year % 4 === 0 && year % 100 !== 0) || (year % 400 === 0);
        }


        /**
         * Calculates a mobility tax rate for the specified tax item.
         * @param taxItem The tax item to calculate the mobility tax rate for.
         * @returns The calculated mobility tax rate.
         */

        private calculateMobilityPercentage(numerator: number, denominator: number): number {
            if (denominator === 0) return 0;
            return Math.min((numerator / denominator) * 100, 100);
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
                        cellFilter: 'date:"MM/dd/yyyy"',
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
                        cellFilter: 'date:"MM/dd/yyyy"',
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
                        cellFilter: 'date:"MM/dd/yyyy"',
                        cellTemplate: 'ui-grid/uiGridCell',
                        displayName: 'Vest Date',
                        editableCellTemplate: 'ui-grid/uiGridCell',
                        enableCellEdit:false,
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
            this.gridOptions.data = angular.isArray(this.grantService.grant.mobilityTaxItems)
                ? this.grantService.grant.mobilityTaxItems
                : [];
            this.gridApi.core.refresh(true);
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
    }

    angular.module('admin.grants').controller('adminGrantsMobilityController', GrantsMobilityController);
})();
