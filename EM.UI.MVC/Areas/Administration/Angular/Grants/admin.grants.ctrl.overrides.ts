(() => {

    class AdminGrantsOverridesController {

        public safeForReadOnly = this.$localStorage.userProfileLocal.securityLevel >= 2;

        // accordion controls
        public toggleAllText = "Collapse All";
        public expSection = { open: true };
        public frSection = { open: true };
        public fvoSection = { open: true };
        public RSFVSection = { open: true };
        public spoSection = { open: true };
        public grantDetailSection = { open: true };
        public termOverrides = { open: true };

        public selectedExpenses = [];
        public selectedForfeitureRates = [];
        public selectedOptionFVOs = [];
        public selectedRSFairValues = [];
        public selectedServicePeriods = [];

        public selectExpenseAllocation = {            
            'G': "Graded",
            'S': "Straight-Line"
        };

        public selectStraightLineExpensingMethod = {
            'GREATER': "Greater of Pure or Modified Straight Line",
            'MSLISO422': "ISO/NQ Split Awards Use Modified Straight Line",
            'MSL': "All Awards Use Modified Straight Line"
        };

        public newExpenseOverride = this.getNewExpenseOverride();
        public newForfeitureRate = this.getNewForfeitureRate();
        public newOptionFVO = this.getNewOptionFVO();
        public newServicePeriod = this.getNewServicePeriod();
        public newFairValueForRS = this.getNewFairValueForRS();

        public expenseGridOptions = { columnDefs: [], data: [] };
        public forfeitureGridOptions = { columnDefs: [], data: [] };
        public optionFVOGridOptions = { columnDefs: [], data: [] };
        public servicePeriodOptions = { columnDefs: [], data: [] };
        public RSFairValueGridOptions = { columnDefs: [], data: [] };

        public spoFilteredPerformanceCycles: admin.grants.PerformanceCycle[] = [];
        public fvoFilteredPerformanceCycles: admin.grants.PerformanceCycle[] = [];
        public spoFilteredMetrics: admin.grants.PerformanceMetric[] = [];
        public fvoFilteredMetrics: admin.grants.PerformanceMetric[] = [];

        public frFilteredPerformanceCycles: admin.grants.PerformanceCycle[] = [];
        public frFilteredMetrics: admin.grants.PerformanceMetric[] = [];

        public fasOrIrsfExpenseRewrite = false;
        public isPerformanceHybridEnabled = false;
        public isPeriodEndCloseEnabled = false;

        public vestingDateLabel: string = "Tranche Date";
        static readonly $inject = [
            "grantService",
            "$scope",
            "uiAlertsService",
            "validationService",
            "uiGridConstants",
            "$localStorage",
        ];

        constructor(
            private readonly grantService: GrantService,
            private readonly $scope,
            private readonly uiAlertsService: uic.UiAlertsService,
            private readonly validationService: ValidationService,
            private readonly uiGridConstants: uiGrid.IUiGridConstants,
            private readonly $localStorage: LocalStorageService,
        ) {
            this.fasOrIrsfExpenseRewrite = $localStorage.userProfileLocal.fasOrIrsfExpenseRewrite;
            this.isPeriodEndCloseEnabled = $localStorage.userProfileLocal.enablePeriodEndClose;
            this.isPerformanceHybridEnabled = $localStorage.userProfileLocal.enabledHybridModel;
            this.vestingDateLabel = this.isPerformanceHybridEnabled ? "Vesting Date" : "Tranche Date";
            this.setupDataForOverrides();
            // when refresh the page on Overrides tab, need this to listen on when the data is ready.
            this.$scope.$on('grantDataReady', () => this.setupDataForOverrides());

            if (this.safeForReadOnly) {
                this.safeForReadOnly = !grantService.isTabReadOnly(AccessRestrictionGroupComponents.GrantOverride);
            }

        }

        public isHybridAward() {
            let isHybridAwardType = false;
            const awardType = this.grantService.grant.awardType;
            switch (awardType) {
                case admin.grants.AwardType.PSUB:
                case admin.grants.AwardType.PSSB:
                case admin.grants.AwardType.CPSUB:
                    isHybridAwardType = true;
                    break;

            }
            return this.isPerformanceHybridEnabled && (this.grantService.grant.isHybridModel ?? false) && isHybridAwardType;
        };

        public getComparableKey(overrideData) { 
            return {
                asOfDate: new Date(overrideData.asOfDate).getTime(),
                vestingDate: overrideData.vestingDate ? new Date(overrideData.vestingDate).getTime() : null,
                performanceCycleId: overrideData.performanceCycle?.id ?? null,
                performanceMetricId: overrideData.performanceMetric?.id ?? null,
            }
        }

        public getFVOComparableKey(overrideData) {
            return {
                asOfDate: new Date(overrideData.asOfDate).getTime(),
                trancheDate: overrideData.trancheDate ? new Date(overrideData.trancheDate).getTime() : null,
                performanceCycleId: overrideData.performanceCycle?.id ?? null,
                performanceMetricId: overrideData.performanceMetric?.id ?? null,
            }
        }

        public toggleAll() {
            this.toggleAllInternal(this.toggleAllText !== "Collapse All");
        }

        private toggleAllInternal(value: boolean) {
            this.toggleAllText = value ? "Collapse All" : "Expand All";

            this.expSection.open = value;
            this.frSection.open = value;
            this.fvoSection.open = value;
            this.spoSection.open = value;
            this.grantDetailSection.open = value;
            this.RSFVSection.open = value;
            this.termOverrides.open = value;
        }

        // expense delete functions
        public deleteExpenseOverride() {
            this.selectedExpenses.forEach((expense) => {
                this.expenseGridOptions.data.splice(this.expenseGridOptions.data.indexOf(expense), 1);
            });
            this.grantService.grant.expenseOverrides = this.expenseGridOptions.data;
            this.selectedExpenses = [];
        }

        public validatMetricKeyPress(event) {
            // Allow backspace (8), null (0), and enter (13) characters
            if (event.charCode === 8 || event.charCode === 0 || event.charCode === 13) {
                return true;
            }
            // Allow numeric characters (0-9)
            if (event.charCode >= 48 && event.charCode <= 57) {
                return true;
            }
            // Prevent any other keypress
            event.preventDefault();
        }

        // expense add functions
        public addExpenseOverride() {
            const activeForm = this.$scope.detailForm.overridesForm.addExpenseForm as IFormController;
            if (activeForm.$invalid) {
                this.setInactive(activeForm);
            }
            else {
                const newOverrideTime = this.newExpenseOverride.asOfDate.getTime();
                for (let i = 0, j = this.expenseGridOptions.data.length; i < j; i++) {
                    if (new Date(this.expenseGridOptions.data[i].asOfDate).getTime() === newOverrideTime) {
                        this.uiAlertsService.warning("An override already exists for that date. The existing record must be deleted to add a new record for that date.");
                        return;
                    }
                }
                this.expenseGridOptions.data.push(angular.copy(this.newExpenseOverride));
                this.grantService.grant.expenseOverrides = this.expenseGridOptions.data;

                // reset fields and form
                this.newExpenseOverride = this.getNewExpenseOverride();
                activeForm.$setPristine();
            }
        }

        // forfeiture rate add functions
        public addForfRateOverride() {
            const activeForm = this.$scope.detailForm.overridesForm.addForfeitureRateForm as IFormController;
            if (activeForm.$invalid) {
                this.setInactive(activeForm);
                return;
            }
            const newOverrideKey = this.getComparableKey(this.newForfeitureRate);
            for (let i = 0, j = this.forfeitureGridOptions.data.length; i < j; i++) {
                const existingOverrideKey = this.getComparableKey(this.forfeitureGridOptions.data[i]);

                if (
                    newOverrideKey.asOfDate === existingOverrideKey.asOfDate &&
                    newOverrideKey.vestingDate === existingOverrideKey.vestingDate &&
                    newOverrideKey.performanceCycleId === existingOverrideKey.performanceCycleId &&
                    newOverrideKey.performanceMetricId === existingOverrideKey.performanceMetricId
                ) {
                    this.uiAlertsService.warning("An override already exists for that date. The existing record must be deleted to add a new record for that date.");
                    return;
                }
            }

            this.forfeitureGridOptions.data.push(angular.copy(this.newForfeitureRate));
            this.grantService.grant.forfeitureRateOverrides = this.forfeitureGridOptions.data;

            // reset fields and form
            this.newForfeitureRate = this.getNewForfeitureRate();
            activeForm.$setPristine();
        }

        // forfeiture rate delete functions
        public deleteForfRate() {
            this.selectedForfeitureRates.forEach((forfeitureRate) => {
                this.forfeitureGridOptions.data.splice(this.forfeitureGridOptions.data.indexOf(forfeitureRate), 1);
            });
            this.grantService.grant.forfeitureRateOverrides = this.forfeitureGridOptions.data;
            this.selectedForfeitureRates = [];
        }

        // add new FVO for options
        public addNewOptionFVO() {
            const activeForm = this.$scope.detailForm.overridesForm.addOptionFVOForm as IFormController;
            if (activeForm.$invalid) {
                this.setInactive(activeForm);
            }
            else {
                const newOverrideTime = this.newOptionFVO.asOfDate.getTime();
                for (let i = 0, j = this.optionFVOGridOptions.data.length; i < j; i++) {
                    let trancheDateCheck = true;
                    if (this.newOptionFVO.trancheEndDate != null && this.optionFVOGridOptions.data[i].trancheEndDate != null) {
                        trancheDateCheck = new Date(this.optionFVOGridOptions.data[i].trancheEndDate).getTime() === this.newOptionFVO.trancheEndDate.getTime();
                    }
                    else if ((this.newOptionFVO.trancheEndDate != null && this.optionFVOGridOptions.data[i].trancheEndDate == null) || (this.newOptionFVO.trancheEndDate == null && this.optionFVOGridOptions.data[i].trancheEndDate != null)) {
                        trancheDateCheck = false;
                    }
                    if (this.fasOrIrsfExpenseRewrite == false && new Date(this.optionFVOGridOptions.data[i].asOfDate).getTime() === newOverrideTime && trancheDateCheck) {
                        this.uiAlertsService.warning("An override already exists for that date. The existing record must be deleted to add a new record for that date.");
                        return;
                    }
                    if (this.isDateAndAccountingStandardDuplicated(this.newOptionFVO, this.optionFVOGridOptions.data[i], trancheDateCheck)) {
                        this.uiAlertsService.warning("Only one Accounting standard allowed on any particular date and Vesting Date.");
                        return;
                    }
                }

                this.optionFVOGridOptions.data.push(angular.copy(this.newOptionFVO));
                this.grantService.grant.fairValueOverrides = this.optionFVOGridOptions.data;

                // reset fields and form
                this.newOptionFVO = this.getNewOptionFVO();
                activeForm.$setPristine();
            }
        }

        // delete FVO for options
        public deleteOptionFVO() {
            this.selectedOptionFVOs.forEach((fvo) => {
                this.optionFVOGridOptions.data.splice(this.optionFVOGridOptions.data.indexOf(fvo), 1);
            });
            this.grantService.grant.fairValueOverrides = this.optionFVOGridOptions.data;
            this.selectedOptionFVOs = [];
        }

        // add new FVO for RS
        public addAwardFairValueOverride() {
            const activeForm = this.$scope.detailForm.overridesForm.addRSFairValueForm as IFormController;
            if (activeForm.$invalid) {
                this.setInactive(activeForm);
            }
            else {
                const newOverrideTime = this.newFairValueForRS.asOfDate.getTime();
                const newOverrideKey = this.getFVOComparableKey(this.newFairValueForRS);

                for (let i = 0, j = this.RSFairValueGridOptions.data.length; i < j; i++) {
                    let trancheDateCheck = true;
                    if (this.newFairValueForRS.trancheDate != null && this.RSFairValueGridOptions.data[i].trancheDate != null) {
                        trancheDateCheck = new Date(this.RSFairValueGridOptions.data[i].trancheDate).getTime() === this.newFairValueForRS.trancheDate.getTime();
                    }
                    else if ((this.newFairValueForRS.trancheDate !== null && this.RSFairValueGridOptions.data[i].trancheDate == null) || (this.newFairValueForRS.trancheDate == null && this.RSFairValueGridOptions.data[i].trancheDate != null)) {
                        trancheDateCheck = false;
                    }
                    if (this.fasOrIrsfExpenseRewrite == false && new Date(this.RSFairValueGridOptions.data[i].asOfDate).getTime() === newOverrideTime && trancheDateCheck && !this.isHybridAward()) {
                        this.uiAlertsService.warning("An override already exists for that date. The existing record must be deleted to add a new record for that date.");
                        return;
                    }
                    if (this.isDateAndAccountingStandardDuplicated(this.newFairValueForRS, this.RSFairValueGridOptions.data[i], trancheDateCheck && !this.isHybridAward())) {
                        this.uiAlertsService.warning("Only one Accounting standard allowed on any particular date and Vesting Date.");
                        return;
                    }
                    if (this.isHybridAward()) {
                        const existingOverrideKey = this.getFVOComparableKey(this.RSFairValueGridOptions.data[i]);
                        if (
                            newOverrideKey.asOfDate === existingOverrideKey.asOfDate &&
                            newOverrideKey.trancheDate === existingOverrideKey.trancheDate &&
                            newOverrideKey.performanceCycleId === existingOverrideKey.performanceCycleId &&
                            newOverrideKey.performanceMetricId === existingOverrideKey.performanceMetricId
                        ) {
                            this.uiAlertsService.warning("An override already exists for the selected combination. The existing record must be deleted to add new record.");
                            return;
                        }
                    }
                }

                this.RSFairValueGridOptions.data.push(angular.copy(this.newFairValueForRS));
                this.grantService.grant.fairValueOverrides = this.RSFairValueGridOptions.data;

                // reset fields and form
                this.newFairValueForRS = this.getNewFairValueForRS();
                activeForm.$setPristine();
            }
        }

        public isDateAndAccountingStandardDuplicated(newFairValueOverride, existingValue, trancheDateCheck) {
            if (this.fasOrIrsfExpenseRewrite && new Date(existingValue.asOfDate).getTime() === newFairValueOverride.asOfDate.getTime() &&
                existingValue.accountingStandard == newFairValueOverride.accountingStandard && trancheDateCheck) {
                return true;
            }
            return false;
        }

        // delete FVO for RS
        public deleteRSFairValue() {
            this.selectedRSFairValues.forEach((fairValue) => {
                this.RSFairValueGridOptions.data.splice(this.RSFairValueGridOptions.data.indexOf(fairValue), 1);
            });
            this.grantService.grant.fairValueOverrides = this.RSFairValueGridOptions.data;
            this.selectedRSFairValues = [];
        }

        // add new service period
        public addServicePeriod() {
            const activeForm = this.$scope.detailForm.overridesForm.addNewServicePeriodForm as IFormController;
            if (activeForm.$invalid) {
                this.setInactive(activeForm);
            }
            else if (!this.newServicePeriod.recognizeUnamortizedExpenseStraightline
                && this.newServicePeriod.servicePeriodBeginDate.getTime() > this.newServicePeriod.servicePeriodEndDate.getTime()) {
                this.uiAlertsService.danger("Service End Date cannot be earlier than Service Period Begin Date.");
                this.validationService.setFormDirty(activeForm);
            }
            else if (this.isPerformanceHybridEnabled && this.grantService.grantLastVestDate
                && (this.grantService.grantLastVestDate.getTime() < this.newServicePeriod.servicePeriodBeginDate.getTime()
                    || this.grantService.grantLastVestDate.getTime() < this.newServicePeriod.servicePeriodEndDate.getTime())) {
                this.uiAlertsService.danger("Service Begin or End Date cannot be greater than Last Vest Date");
                this.validationService.setFormDirty(activeForm);
            }
            else {
                const newOverrideKey = this.getComparableKey(this.newServicePeriod);
                for (let i = 0, j = this.servicePeriodOptions.data.length; i < j; i++) {
                    const existingOverrideKey = this.getComparableKey(this.servicePeriodOptions.data[i]);

                    if (
                        newOverrideKey.asOfDate === existingOverrideKey.asOfDate &&
                        newOverrideKey.vestingDate === existingOverrideKey.vestingDate &&
                        newOverrideKey.performanceCycleId === existingOverrideKey.performanceCycleId &&
                        newOverrideKey.performanceMetricId === existingOverrideKey.performanceMetricId
                    ) {
                        this.uiAlertsService.warning("An override already exists for that date. The existing record must be deleted to add a new record for that date.");
                        return;
                    }
                }

                this.servicePeriodOptions.data.push(angular.copy(this.newServicePeriod));
                this.grantService.grant.servicePeriodOverrides = this.servicePeriodOptions.data;

                // reset fields and form
                this.newServicePeriod = this.getNewServicePeriod();
                activeForm.$setPristine();
            }
        }

        // delete FVO for options
        public deleteServicePeriod() {
            this.selectedServicePeriods.forEach((servicePeriod) => {
                this.servicePeriodOptions.data.splice(this.servicePeriodOptions.data.indexOf(servicePeriod), 1);
            });
            this.grantService.grant.servicePeriodOverrides = this.servicePeriodOptions.data;
            this.selectedServicePeriods = [];
        }

        private setupDataForOverrides() {
            this.expenseGridOptions.columnDefs = this.getExpenseGridColumnDefs();
            this.optionFVOGridOptions.columnDefs = this.getOptionFVOGridColumnDefs();
            this.forfeitureGridOptions.columnDefs = this.getForfeitureGridColumnDefs();
            this.servicePeriodOptions.columnDefs = this.getServicePeriodColumnDefs();
            this.RSFairValueGridOptions.columnDefs = this.getRSFairValueGridColumnDefs();

            this.expenseGridOptions.data = this.grantService.grant.expenseOverrides;
            this.optionFVOGridOptions.data = this.grantService.grant.fairValueOverrides;
            this.forfeitureGridOptions.data = this.grantService.grant.forfeitureRateOverrides;
            this.servicePeriodOptions.data = this.grantService.grant.servicePeriodOverrides;
            this.RSFairValueGridOptions.data = this.grantService.grant.fairValueOverrides;
        }

        public updateRS_FVOMetrics() {
            const selectedCycle = this.grantService.awardOptions.performanceSchedules.find(
                (cycle) => cycle.id === this.newFairValueForRS.performanceCycle?.id
            );
            const selectedCycleMetricSegments = selectedCycle?.performanceCycleSegments
                .flatMap(segment => segment.performanceMetricSegments)
                .map(({ id, metricNumber, metricName, performanceScheduleId }) => ({
                    id,
                    metricNumber,
                    metricName,
                    performanceScheduleId: selectedCycle.id,
                    metric: `${metricNumber} - ${metricName}`
                }));
            this.fvoFilteredMetrics = selectedCycle ? selectedCycleMetricSegments : [];
        }
        public updateFVOPerformanceCycles() {
            const selectedCycles = this.grantService.perfSchedulesOverrides.filter(perfScheduleOverride => new Date(perfScheduleOverride.vestDate).getTime() === this.newFairValueForRS.trancheDate?.getTime());
            this.fvoFilteredPerformanceCycles = selectedCycles ? selectedCycles : [];
        }
        public updateSPOPerformanceCycles() {
            const selectedCycles = this.grantService.perfSchedulesOverrides.filter(perfScheduleOverride => new Date(perfScheduleOverride.vestDate).getTime() === this.newServicePeriod.vestingDate?.getTime());
            this.spoFilteredPerformanceCycles = selectedCycles ? selectedCycles : [];
        }

        public updateSPOMetrics() {
            const selectedCycle = this.grantService.awardOptions.performanceSchedules.find(
                (cycle) => cycle.id === this.newServicePeriod.performanceCycle?.id
            );
            const selectedCycleMetricSegments = selectedCycle?.performanceCycleSegments
                .flatMap(segment => segment.performanceMetricSegments)
                .map(({ id, metricNumber, metricName, performanceScheduleId }) => ({
                    id,
                    metricNumber,
                    metricName,
                    performanceScheduleId: selectedCycle.id,
                    metric: `${metricNumber} - ${metricName}`
                }));
            this.spoFilteredMetrics = selectedCycle ? selectedCycleMetricSegments : [];
        }

        public updateFrPerformanceCycles() {
            const selectedCycles = this.grantService.perfSchedulesOverrides.filter(perfScheduleOverride => new Date(perfScheduleOverride.vestDate).getTime() === this.newForfeitureRate.vestingDate?.getTime());
            this.frFilteredPerformanceCycles = selectedCycles ? selectedCycles : [];
        }

        public updateFRMetrics() {
            const selectedCycle = this.grantService.awardOptions.performanceSchedules.find(
                (cycle) => cycle.id === this.newForfeitureRate.performanceCycle?.id
            );
            const selectedCycleMetricSegments = selectedCycle?.performanceCycleSegments
                .flatMap(segment => segment.performanceMetricSegments)
                .map(({ id, metricNumber, metricName, performanceScheduleId }) => ({
                    id,
                    metricNumber,
                    metricName,
                    performanceScheduleId: selectedCycle.id,
                    metric: `${metricNumber} - ${metricName}`
                }));
            this.frFilteredMetrics = selectedCycle ? selectedCycleMetricSegments : [];
        }

        private setInactive(activeForm: IFormController) {
            const message = activeForm.$name === "addExpenseForm"
                ? "There are missing fields required for save. AsOfdate and at least one of the expense field is required."
                : "There are missing fields required for save. See the tabs and fields indicated below."
            this.uiAlertsService.danger(message);
            this.validationService.setFormDirty(activeForm);
        }

        private getNewExpenseOverride() {
            return {
                asOfDate: null as Date,
                expenseToDate: null,
                commonEquivalentExpenseToDate: null,
                vestedExpense: null
            };
        }

        private getNewForfeitureRate() {
            this.frFilteredPerformanceCycles = [];
            this.frFilteredMetrics = [];
            return {
                asOfDate: null as Date,
                forfeiturePercentage: null,
                performanceCycle: null,
                performanceMetric: null,
                vestingDate: null as Date
            };
        }

        //option
        private getNewOptionFVO() {
            return {
                asOfDate: null as Date,
                fairValue: null,
                volatilityRate: null,
                pricingTerm: null,
                marketPriceAtGrant: null,
                riskFreeInterestRate: null,
                dividendRate: null,
                trancheEndDate: null,
                accountingStandard: "FAS",
                metric: null
            };
        }

        private getNewServicePeriod() {
            this.spoFilteredPerformanceCycles = [];
            this.spoFilteredMetrics = [];
            return {
                asOfDate: null as Date,
                recognizeUnamortizedExpenseStraightline: false,
                servicePeriodBeginDate: null,
                servicePeriodEndDate: null,
                vestingDate: null as Date,
                performanceCycle: null,
                performanceMetric: null,
            };
        }

        private getNewFairValueForRS() {
           this.fvoFilteredPerformanceCycles = [];
           this.fvoFilteredMetrics = [];
            return {
                asOfDate: null as Date,
                fairValue: null,
                fairMarketValue: null,
                purchasePrice: null,
                trancheDate: null,
                accountingStandard: "FAS",
                performanceCycle: null,
                performanceMetric: null,
            };
        }

        // expense grid options
        private getExpenseGridColumnDefs() {
            return [
                {
                    field: "asOfDate",
                    displayName: "As of Date",
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    cellClass: 'grid-align-center',
                    filterCellFiltered: true,
                    enableCellEdit: false,
                    type: "date",
                    minWidth: 150
                },
                {
                    field: "expenseToDate",
                    displayName: "Expense To Date",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 150
                },
                {
                    field: "commonEquivalentExpenseToDate",
                    displayName: "CE Expense To Date",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 150
                },
                {
                    field: "vestedExpense",
                    displayName: "Vested Expense",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 150
                }
            ] as uiGrid.IColumnDef[];
        }

        // forfeiture rate override grid option
        private getForfeitureGridColumnDefs() {
            return [
                {
                    field: "asOfDate",
                    displayName: "As of Date",
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    filterCellFiltered: true,
                    cellClass: 'grid-align-center',
                    enableCellEdit: false,
                    type: "date",
                    minWidth: 150,
                },
                {
                    field: "forfeiturePercentage",
                    displayName: "Forfeiture %",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    minWidth: 150,
                },
                {
                    field: "vestingDate",
                    displayName: "Vesting Date",
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    filterCellFiltered: true,
                    cellClass: 'grid-align-center',
                    enableCellEdit: false,
                    type: "date",
                    minWidth: 150,
                    visible: this.isPerformanceHybridEnabled,
                },
                {
                    field: 'performanceCycle.cycleScheduleName',
                    displayName: 'Performance Cycle',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    filter: { type: 'select' },
                    minWidth: 150,
                    visible: this.isHybridAward(),
                    cellTooltip: true,
                },
                {
                    field: 'performanceMetric.metric',
                    displayName: 'Metric',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    filter: { type: 'select' },
                    minWidth: 150,
                    visible: this.isHybridAward(),
                    cellTooltip: true,
                }
            ] as uiGrid.IColumnDef[];
        }

        // fair value override grid option for options (FVO)
        private getOptionFVOGridColumnDefs() {
            let options = [
                {
                    field: "asOfDate",
                    displayName: "As of Date",
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    cellClass: 'grid-align-center',
                    filterCellFiltered: true,
                    enableCellEdit: false,
                    type: "date",
                    minWidth: 100,
                },
                {
                    field: "fairValue",
                    displayName: "Fair Value",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 100,
                },
                {
                    field: "volatilityRate",
                    displayName: "Volatility Rate",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    minWidth: 100,
                },
                {
                    field: "pricingTerm",
                    displayName: "Expected Term",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    minWidth: 100,
                },
                {
                    field: "marketPriceAtGrant",
                    displayName: "Market Price",
                    enableColumnMenu: false,
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    enableCellEdit: false,
                    type: "number",
                    minWidth: 100,
                },
                {
                    field: "riskFreeInterestRate",
                    displayName: "Risk Free Rate",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    minWidth: 100,
                },
                {
                    field: "dividendRate",
                    displayName: "Dividend Yield",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    minWidth: 100,
                },
                {
                    field: "trancheEndDate",
                    displayName: this.vestingDateLabel,
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    cellClass: 'grid-align-center',
                    filterCellFiltered: true,
                    enableCellEdit: false,
                    type: "date",
                    minWidth: 100,
                },
                {
                    field: "metric",
                    displayName: "Metric Number",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    filterCellFiltered: true,
                    type: "number",
                    minWidth: 100,
                    visible: this.isHybridAward(),
                },
                {
                    field: 'accountingStandard',
                    displayName: 'Accounting Std',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"MODEL_COL_FIELD\" " +
                        "ng-options=\"field.value as field.value CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    editDropdownOptionsFunction: this.getAccountingStandardGroupOptions(),
                    filter: { type: 'select' },
                    minWidth: 100
                }
            ] as uiGrid.IColumnDef[];

            if (this.fasOrIrsfExpenseRewrite == false) {
                options.pop();
            }

            return options;
        }

        // service period grid options
        private getServicePeriodColumnDefs() {
            return [
                {
                    field: "asOfDate",
                    displayName: "As of Date",
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    filterCellFiltered: true,
                    cellClass: 'grid-align-center',
                    enableCellEdit: false,
                    type: "date",
                    minWidth: 150,
                },
                {
                    field: "servicePeriodBeginDate",
                    displayName: "Service Period Begin Date",
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    filterCellFiltered: true,
                    cellClass: 'grid-align-center',
                    enableCellEdit: false,
                    type: "date",
                    minWidth: 150,
                },
                {
                    field: "servicePeriodEndDate",
                    displayName: "Service Period End Date",
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    filterCellFiltered: true,
                    cellClass: 'grid-align-center',
                    enableCellEdit: false,
                    type: "date",
                    minWidth: 150,
                },
                {
                    field: 'recognizeUnamortizedExpenseStraightline',
                    displayName: 'Recognize Unamortized Expense Straightline from the As of Date',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    cellClass: 'grid-align-center',
                    headerCellClass: 'grid-align-center',
                    cellTemplate: '<div class="checkbox">' +
                        '<input disabled type="checkbox" ng-model="row.entity.recognizeUnamortizedExpenseStraightline" ng-checked="{{COL_FIELD}}"/>' +
                        '<label></label>' +
                        '</div>',
                    editableCellTemplate:
                        "<div class=\"no-padding\"><form name=\"inputForm\">" +
                        "<div class=\"checkbox grid-checkbox-wrap\">" +
                        "<input class=\"grid-checkbox\" type=\"checkbox\" ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown " +
                        "ng-model=\"MODEL_COL_FIELD\">" +
                        "<label></label>" +
                        "</form>" +
                        "</div>" +
                        "</div>",
                    cellFilter: 'friendlyBoolFilter',
                    filter: {
                        type: this.uiGridConstants.filter.SELECT,
                        selectOptions: [{ value: 'Yes', label: 'Yes' }, { value: 'No', label: 'No' }]
                    },
                    filterCellFiltered: true,
                    minWidth: 500,
                    visible: !this.isPerformanceHybridEnabled,
                }, 
                {
                    field: 'vestingDate',
                    displayName: 'Vesting Date',
                    enableColumnMenu: false,
                    cellFilter: 'companyDate',
                    filterCellFiltered: true,
                    cellClass: 'grid-align-center',
                    enableCellEdit: false,
                    type: 'date',
                    minWidth: 150,
                    visible: this.isPerformanceHybridEnabled,
                },
                {
                    field: 'performanceCycle.cycleScheduleName',
                    displayName: 'Performance Cycle',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    filter: { type: 'select' },
                    minWidth: 150,
                    visible: this.isHybridAward(),
                    cellTooltip: true,
                },
                {
                    field: 'performanceMetric.metric',
                    displayName: 'Metric',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    filter: { type: 'select' },
                    minWidth: 150,
                    visible: this.isHybridAward(),
                    cellTooltip: true,
                }
            ] as uiGrid.IColumnDef[];
        }

        private getAccountingStandardGroupOptions() {
            return [
                {
                    id: "FAS",
                    value: "FAS"
                },
                {
                    id: "IFRS",
                    value: "IFRS"
                }
            ];
        };

        // grid option for Fair Value Override for RS
        private getRSFairValueGridColumnDefs() {
            let options = [
                {
                    field: "asOfDate",
                    displayName: "As of Date",
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    filterCellFiltered: true,
                    cellClass: 'grid-align-center',
                    enableCellEdit: false,
                    type: "date",
                    minWidth: 100,
                },
                {
                    field: "fairValue",
                    displayName: "Fair Value",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 100,
                },
                {
                    field: "fairMarketValue",
                    displayName: "Market Price",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 100,
                },
                {
                    field: "purchasePrice",
                    displayName: "Purchase Price",
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    type: "number",
                    cellClass: 'grid-align-number-right',
                    cellFilter: this.grantService.priceCellFilter,
                    minWidth: 100,
                },
                {
                    field: "trancheDate",
                    displayName: this.vestingDateLabel,
                    enableColumnMenu: false,
                    cellFilter: "companyDate",
                    filterCellFiltered: true,
                    cellClass: 'grid-align-center',
                    enableCellEdit: false,
                    type: "date",
                    minWidth: 100,
                },
                {
                    field: 'performanceCycle.cycleScheduleName',
                    displayName: 'Performance Cycle',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    filter: { type: 'select' },
                    minWidth: 150,
                    visible: this.isHybridAward(),
                    cellTooltip: true,
                },
                {
                    field: 'performanceMetric.metric',
                    displayName: 'Metric',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    filter: { type: 'select' },
                    minWidth: 150,
                    visible: this.isHybridAward(),
                    cellTooltip:true
                },
                {
                    field: 'accountingStandard',
                    displayName: 'Accounting Standard',
                    enableColumnMenu: false,
                    enableCellEdit: false,
                    editableCellTemplate: "<div>" +
                        "<form name=\"inputForm\">" +
                        "<select ng-class=\"'colt' + col.uid\" ui-grid-edit-dropdown ng-model=\"MODEL_COL_FIELD\" " +
                        "ng-options=\"field.value as field.value CUSTOM_FILTERS " +
                        "for field in editDropdownOptionsArray\">" +
                        "</select>" +
                        "</form>" +
                        "</div>",
                    editDropdownOptionsFunction: this.getAccountingStandardGroupOptions(),
                    filter: { type: 'select' }
                }
            ] as uiGrid.IColumnDef[];

            if (this.fasOrIrsfExpenseRewrite == false) {
                options.pop();
            }

            return options;
        }
    }

    angular.module('admin.grants').controller('adminGrantsOverridesController', AdminGrantsOverridesController);

})();