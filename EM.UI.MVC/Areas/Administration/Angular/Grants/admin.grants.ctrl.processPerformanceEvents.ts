(function () {

    'use strict';

    angular.module('admin.grants').controller('adminGrantsProcessPerformanceEventsController', controllerFn);

    controllerFn.$inject = ["grantService", "$scope", "uiAlertsService", "validationService", "$localStorage", "$timeout", "$uibModal"];

    function controllerFn(grantService, $scope, uiAlertsService, validationService, $localStorage, $timeout, $uibModal) {

        var vm = this;
        vm.grantService = grantService;
        vm.precision = $localStorage.userProfileLocal.deuPrecision;
        vm.isHybridModelEnabled = $localStorage.userProfileLocal.enabledHybridModel;
        vm.higherFixedHeight = true;
        vm.isPerfModelSelectDisabled = true;
        vm.isPerformanceFactorDisabled = true;
        vm.isViewButtonClicked = false;
        vm.useValidLabel = true;
        vm.useValidEventTypeLabel = true;
        vm.noRecordsFound = false;
        vm.totalRecords = 0;
        vm.filteredRows = 0;
        vm.performanceTypes = ["PNQ", "PSS", "PSU", "CPSU"];
        vm.performanceAwardTypes = ["PSS", "PSU", "CPSU"];
        vm.performanceVestWithReleaseTypes = ["PSS", "PSU"];
        vm.bankingGridOptions = {};
        vm.bankingGridOptions.data = [];
        vm.hybridBankingGridOptions = {};
        vm.hybridBankingGridOptions.data = [];
        vm.awardsOutsideRange = [];
        vm.actionList = [];
        vm.perfromanceModelTypes = angular.copy(this.grantService.awardOptions.performanceAwardTypes);
        vm.participantAttributeFilter = {};
        vm.grantAttributeFilter = {};

        window.currentContext.set('ADMINISTRATION.GRANTS.VIEWPROCESSEVENTS.PERFORMANCE');

        vm.processAwardsSection = {};
        vm.processAwardsSection.open = false;
        vm.awardsOutsideRangeSection = {};
        vm.awardsOutsideRangeSection.open = false;
        vm.toggleAllText = "Expand All";
        $timeout(function () {
            vm.toggleAll();
        }, 0);

        vm.toggleAll = function() {
            if (vm.toggleAllText === "Collapse All") {
                vm.processAwardsSection.open = vm.awardsOutsideRangeSection.open = true;
                vm.toggleAllText = "Expand All";
            } else {
                vm.processAwardsSection.open = vm.awardsOutsideRangeSection.open = false;
                vm.toggleAllText = "Collapse All";
            }
        };



        vm.noMarketPriceError = "";
        vm.bankingNotFullyProcessedError = "";
        vm.noMarketPriceErrorList = [];
        vm.bankingNotFullyProcessedErrorList = [];
        vm.isPerformanceHybridEnabled = $localStorage.userProfileLocal.enabledHybridModel;

        vm.bankingGridOptions.columnDefs = [
            { field: 'name', displayName: 'NAME', visible: true, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' }, // participant name
            { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
            { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableColumnMenu: false, minWidth: 150 },
            { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
            { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
            { field: 'beginDate', displayName: 'BEGIN DATE', visible: true, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
            { field: 'endDate', displayName: 'END DATE', visible: true, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', minWidth: 150 },
            { field: 'metricName', displayName: 'METRIC NAME', visible: true, enableColumnMenu: false, minWidth: 150 },
            { field: 'eventTargetShares', displayName: 'EVENT TARGET SHARES', visible: true, enableColumnMenu: false, cellClass: 'grid-align-number-right-18', minWidth: 150, cellFilter: vm.grantService.formatShareNumber() },
            { field: 'deuEventShares', displayName: 'EVENT DEU SHARES', visible: vm.isPerformanceHybridEnabled, enableColumnMenu: false, cellClass: 'grid-align-number-right-18', minWidth: 150, cellFilter: formatNumber() },
            { field: 'cancelledShares', displayName: 'SHARES TO CANCEL', visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: vm.grantService.formatShareNumber() },
            { field: 'deuCancelledShares', displayName: 'DEUs TO CANCEL', visible: vm.isPerformanceHybridEnabled, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: formatNumber() },
            { field: 'incrementalShares', displayName: "INCREMENTAL SHARES", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 200, cellFilter: vm.grantService.formatShareNumber() },
            { field: 'deuIncrementalShares', displayName: "INCREMENTAL DEUs", visible: vm.isPerformanceHybridEnabled, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 200, cellFilter: formatNumber() },
            { field: 'actualPerformanceFactor', displayName: "ACTUAL PERFORMANCE FACTOR", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 220, cellFilter: "number" },
            { field: 'factoredShares', displayName: "FACTORED SHARES", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: vm.grantService.formatShareNumber() },
            { field: 'deusToEarn', displayName: "FACTORED DEUs", visible: vm.isPerformanceHybridEnabled, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: formatNumber() }

        ];

        vm.hybridBankingGridOptions.columnDefs = [
            { field: 'name', displayName: 'NAME', visible: true, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' }, // participant name
            { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
            { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableColumnMenu: false, minWidth: 150 },
            { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
            { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
            { field: 'beginDate', displayName: 'BEGIN DATE', visible: true, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
            { field: 'endDate', displayName: 'END DATE', visible: true, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', minWidth: 150 },
            { field: 'eventDate', displayName: 'VEST DATE', visible: true, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', minWidth: 150 },
            { field: 'metricName', displayName: 'METRIC NAME', visible: true, enableColumnMenu: false, minWidth: 150 },
            { field: 'eventTargetShares', displayName: 'EVENT TARGET SHARES', visible: true, enableColumnMenu: false, cellClass: 'grid-align-number-right-18', minWidth: 150, cellFilter: vm.grantService.formatShareNumber() },
            { field: 'deuEventShares', displayName: 'EVENT DEU SHARES', visible: vm.isPerformanceHybridEnabled, enableColumnMenu: false, cellClass: 'grid-align-number-right-18', minWidth: 150, cellFilter: formatNumber() },
            { field: 'cancelledShares', displayName: 'SHARES TO CANCEL', visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: vm.grantService.formatShareNumber() },
            { field: 'deuCancelledShares', displayName: 'DEUs TO CANCEL', visible: vm.isPerformanceHybridEnabled, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: formatNumber() },
            { field: 'incrementalShares', displayName: "INCREMENTAL SHARES", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 200, cellFilter: vm.grantService.formatShareNumber() },
            { field: 'deuIncrementalShares', displayName: "INCREMENTAL DEUs", visible: vm.isPerformanceHybridEnabled, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 200, cellFilter: formatNumber() },
            { field: 'actualPerformanceFactor', displayName: "ACTUAL PERFORMANCE FACTOR", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 220, cellFilter: "number" },
            { field: 'factoredShares', displayName: "FACTORED SHARES", visible: true, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: vm.grantService.formatShareNumber() },
            { field: 'deusToEarn', displayName: "FACTORED DEUs", visible: vm.isPerformanceHybridEnabled, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: formatNumber() }
        ];

        var columnDefSet1 = [
            { field: 'name', displayName: 'NAME', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' }, // participant name
            { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
            { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
            { field: 'awardType', displayName: 'GRANT TYPE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
            { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
            { field: 'stockOptionPlanName', displayName: 'PLAN', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'text', minWidth: 180 },
            { field: 'relationship', displayName: 'RELATIONSHIP', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150, maskColumns: 'f_RELATIONSHIP' },
            { field: 'equityholderStatus', displayName: 'PARTICIPANT STATUS', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200, maskColumns: 'f_STATUS' }
        ];

        var columnDefSetlast = [
            { field: 'grantPackageCode', displayName: 'GRANT PACKAGE CODE', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 200 },
            { field: 'country', displayName: 'COUNTRY', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150 },
            { field: 'subsidiary', displayName: 'SUBSIDIARY', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
            { field: 'branch', displayName: 'BRANCH', visible: true, enableCellEdit: false, enableColumnMenu: false, filter: { type: 'select' }, minWidth: 150 },
            { field: 'labels', displayName: 'AWARD LABELS', visible: true, enableCellEdit: false, enableColumnMenu: false, minWidth: 150, cellTemplate: '<div uib-popover="{{grid.getCellValue(row, col)}}" popover-placement="auto left" popover-append-to-body="true" popover-trigger="mouseenter">{{grid.getCellValue(row, col)}}</div>' }
        ];

        vm.eventGridOptions = {};
        vm.eventGridOptions.data = [];

        function generatePerfEvents() {
            var columnDefSetVisibleFalse = [
                //hidden
                { field: 'sharesGranted', displayName: 'TARGET SHARES AWARDED', visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 280, cellFilter: vm.grantService.formatShareNumber() },
                { field: 'deuEventShares', displayName: 'TARGET DEUs AWARDED', visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 280, cellFilter: formatNumber() },
                { field: 'eventTargetShares', displayName: 'TARGET SHARES SCHEDULED TO VEST', visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 280, cellFilter: vm.grantService.formatShareNumber() },
                { field: 'deuScheduledToVested', displayName: "TARGET DEUs SCHEDULED TO VEST", visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", minWidth: 280, cellFilter: formatNumber() },
                { field: 'performanceFactor', displayName: "PERFORMANCE FACTOR", visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: "number" },
                { field: 'cancelledShares', displayName: 'NO. OF SHARES TO CANCEL', visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: vm.grantService.formatShareNumber() },
                { field: 'deuCancelledShares', displayName: 'NO. OF DEUs TO CANCEL', visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: formatNumber() },
                { field: 'incrementalShares', displayName: "NO. OF INCREMENTAL SHARES", visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 200, cellFilter: vm.grantService.formatShareNumber() },
                { field: 'deuIncrementalShares', displayName: "NO. OF INCREMENTAL DEUs", visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 150, cellFilter: formatNumber() },
                { field: 'sharesToEarn', displayName: "NO. OF SHARES TO BE EARNED AND VESTING", visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 280, cellFilter: vm.grantService.formatShareNumber() },
                { field: 'deusToEarn', displayName: "NO. OF DEUs TO BE EARNED AND VESTING", visible: false, enableCellEdit: false, enableColumnMenu: false, type: "number", cellClass: "grid-align-number-right-18", headerCellClass: "grid-align-right", minWidth: 250, cellFilter: formatNumber() }
            ];

            var columns = [];

            if (vm.grantService.selectedEventType === 2) { // Vest with release
                vm.isUnsuspendedCheckboxDisabled = false;
                columnDefSetVisibleFalse.forEach(function (column) {
                    column.visible = true;
                });

                columns = [
                    { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                    { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 }
                ];
            }
            else if (vm.grantService.selectedEventType === 3 || vm.grantService.selectedEventType === 7) { // Vest with deferral and DEU Vested Not Released
                vm.isUnsuspendedCheckboxDisabled = false;
                columns = [
                    { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                    { field: 'numberOfEventShares', displayName: 'SHARES FOR EVENT', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                    { field: 'bankedDeusForCycle', displayName: 'DEUS SHARES FOR EVENT', visible: true, enableCellEdit: false, enableColumnMenu: false, type: 'number', cellClass: 'grid-align-number-right', minWidth: 150 },
                    { field: 'suspensionReleaseDate', displayName: 'SUSPENSE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'grantAcceptanceReleaseDate ', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'deferredDate', displayName: 'DEFERRAL RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 }
                ];
            }
            else if (vm.grantService.selectedEventType === 4) { // CPSU Payout with release
                vm.isUnsuspendedCheckboxDisabled = false;
                columns = [
                    { field: 'vestDate', displayName: 'VESTING DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
                    { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 }
                ];
            }
            else if (vm.grantService.selectedEventType === 5) { // Deferred release
                vm.isUnsuspendedCheckboxDisabled = true;
                vm.isUnsuspended = false;
                columns = [
                    { field: 'suspensionReleaseDate', displayName: 'SUSPENSE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'grantAcceptanceReleaseDate', displayName: 'GRANT ACCEPTANCE RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 },
                    { field: 'deferredDate', displayName: 'DEFERRAL RELEASE DATE', visible: true, enableCellEdit: false, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 250 }
                ];
            }
            vm.eventGridOptions.columnDefs = columnDefSet1.concat(columns, columnDefSetVisibleFalse as any, columnDefSetlast);
        }

        function formatNumber() {
            return 'formatNumberLocale:' + vm.precision;
        }

        vm.NQVestingGridOptions = {};
        vm.NQVestingGridOptions.data = [];

        vm.NQVestingGridOptions.columnDefs = [
            { field: 'name', displayName: 'NAME', visible: true, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_FIRST NAME|f_LAST NAME' }, // participant name
            { field: 'equityholderCode', displayName: 'PARTICIPANT ID', visible: true, enableColumnMenu: false, minWidth: 150, maskColumns: 'f_PARTICIPANT ID' },
            { field: 'awardNumber', displayName: 'GRANT NUMBER', visible: true, enableColumnMenu: false, minWidth: 150 },
            { field: 'awardDate', displayName: 'GRANT DATE', visible: true, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
            { field: 'vestDate', displayName: 'VEST DATE', visible: true, enableColumnMenu: false, cellFilter: 'companyDate', type: 'date', cellClass: 'grid-align-center', filterCellFiltered: true, minWidth: 150 },
            { field: 'eventTargetShares', displayName: 'TARGET SHARES GRANTED', visible: true, enableColumnMenu: false, cellClass: 'grid-align-number-right-18', minWidth: 200, cellFilter: vm.grantService.formatShareNumber() },
            { field: 'incrementalShares', displayName: 'INCREMENTAL SHARES', visible: true, enableColumnMenu: false, cellClass: 'grid-align-number-right-18', minWidth: 200, cellFilter: vm.grantService.formatShareNumber() },
            { field: 'cancelledShares', displayName: 'CANCELLED SHARES', visible: true, enableColumnMenu: false, cellClass: 'grid-align-number-right-18', minWidth: 250, cellFilter: vm.grantService.formatShareNumber() }
        ];

        vm.settingModelAndFactorFields = function () {

            vm.grantService.grantTypes = [];
            vm.grantService.vestBeginDate = new Date("1/1/1990");
            vm.grantService.vestEndDate = new Date();
            vm.grantService.beginDate = new Date("1/1/1990");
            vm.grantService.endDate = new Date();
            vm.grantService.overridecancellationDate = "";
            vm.totalRecords = 0;
            vm.filteredRows = 0;

            vm.isViewButtonClicked = false;
            if ([0, 2, 3, 4].indexOf(vm.grantService.selectedEventType) >= 0 && vm.isHybridModelEnabled) {
                vm.perfromanceModelTypes = angular.copy(this.grantService.awardOptions.performanceAwardTypes);
                if (vm.grantService.selectedEventType === 0)
                    vm.perfromanceModelTypes = this.grantService.awardOptions.performanceAwardTypes.filter(el => el.value !== "Multiplier");
            }
            else {
                vm.perfromanceModelTypes = this.grantService.awardOptions.performanceAwardTypes.filter(el => el.value !== "Hybrid");
            }
            if ([0, 1, 5, 7].indexOf(vm.grantService.selectedEventType) >= 0) {
                if ([0, 1].indexOf(vm.grantService.selectedEventType) >= 0) {
                    // Banking, NQ Vesting
                    vm.grantService.selectedModel = 2;
                } else {
                    // Deferred Release, DEU Vested Not Released
                    vm.grantService.selectedModel = null;
                }
                vm.isPerfModelSelectDisabled = !(vm.isHybridModelEnabled && vm.grantService.selectedEventType === 0);
                vm.isPerformanceFactorDisabled = vm.grantService.selectedEventType !== 0;
                vm.grantService.performanceFactor = null;
            } else {
                // the others
                vm.grantService.selectedModel = null;
                vm.isPerformanceFactorDisabled = false;
                vm.isPerfModelSelectDisabled = false;
                vm.grantService.performanceFactor = null;
            }

            vm.useValidLabel = true;
            vm.useValidEventTypeLabel = true;
            $scope.performanceViewProcessEventForm.$setPristine();
        }

        // using this function as a hack to reset the label because label does not get reset to normal color.
        vm.resettingLabel = function () {

            if (vm.grantService.performanceFactor) {
                vm.useValidLabel = true;
            } else {
                vm.useValidLabel = false;
            }
        }

        vm.resettingPerformanceFactor = function () {
            vm.useValidLabel = true;
            if (vm.grantService.selectedModel === 2) {
                vm.grantService.performanceFactor = null;
            }

            $scope.performanceViewProcessEventForm.performanceFactor.$setPristine();
        }


        vm.generateEventGrid = function () {

            vm.bankingGridOptions.data = [];
            vm.hybridBankingGridOptions.data = [];
            vm.NQVestingGridOptions.data = [];
            vm.eventGridOptions.data = [];

            vm.noMarketPriceError = "";
            vm.bankingNotFullyProcessedError = "";
            vm.noMarketPriceErrorList = [];
            vm.bankingNotFullyProcessedErrorList = [];

            vm.awardsOutsideRange = [];

            vm.grantService.processPerformanceAward.awardsOutsideRangeFlag = false;

            $scope.selectedRecords.rows = [];

            var alert = { type: "", message: "" };
            var activeForm = $scope.performanceViewProcessEventForm;

            uiAlertsService.clearAlerts();

            //TODO: rewrite this validation for a simple one
            if (activeForm.eventType.$invalid) {
                vm.useValidEventTypeLabel = false;
                alert.type = "danger";
                alert.message = "Event Type is required. See the field indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
                return;
            }

            if (activeForm.$invalid) {
                alert.type = "danger";
                alert.message = "There are missing fields required for save. See the fields indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
                return;
            }

            if ([0, 2, 3, 4, 7].indexOf(vm.grantService.selectedEventType) >= 0) {
                if (activeForm.performanceFactor.$invalid) {
                    vm.useValidLabel = false;
                    alert.type = "danger";
                    alert.message = "Performance Factor is required. See the field indicated below.";
                    uiAlertsService.addNewAlert(alert);
                    $scope.$broadcast("manualValidation", true);
                    return;
                }
                if (activeForm.performanceModel.$invalid) {
                    vm.useValidLabel = false;
                    alert.type = "danger";
                    alert.message = "Performance Model is required. See the field indicated below.";
                    $scope.$broadcast("manualValidation", true);
                    if (activeForm.performanceModel.$invalid) {
                        vm.useValidLabel = false;
                    }
                    return;
                }
            }

            vm.grantService.isInitialized.intialized = false;
            vm.isViewButtonClicked = true;

            uiAlertsService.clearAlerts();

            alert.type = 'info';
            alert.message = 'Getting event type information...';

            if ([2, 3, 4, 5, 7].indexOf(vm.grantService.selectedEventType) >= 0) {
                generatePerfEvents();
            }

            uiAlertsService.addNewAlert(alert);

            // construct dto
            vm.grantService.processPerfAwardFilters = {};

            vm.grantService.processPerfAwardFilters.grantTypes = vm.grantService.grantTypes;
            if (vm.grantService.grantTypes.length === 0) {
                if (vm.grantService.selectedEventType === 0) {
                    vm.grantService.processPerfAwardFilters.grantTypes = vm.performanceTypes;
                } else if (vm.grantService.selectedEventType === 2) {
                    vm.grantService.processPerfAwardFilters.grantTypes = vm.performanceAwardTypes;
                } else if (vm.grantService.selectedEventType === 5) {
                    vm.grantService.processPerfAwardFilters.grantTypes = vm.performanceVestWithReleaseTypes;
                }
            }
            vm.grantService.processPerfAwardFilters.performanceEventType = vm.grantService.selectedEventType;
            vm.grantService.processPerfAwardFilters.performanceModel = vm.grantService.selectedModel;
            vm.grantService.processPerfAwardFilters.performanceFactor = vm.grantService.performanceFactor;
            vm.grantService.processPerfAwardFilters.vestBeginDate = vm.grantService.vestBeginDate;
            vm.grantService.processPerfAwardFilters.vestEndDate = vm.grantService.vestEndDate;
            vm.grantService.processPerfAwardFilters.beginDate = vm.grantService.beginDate;
            vm.grantService.processPerfAwardFilters.overridecancellationDate = vm.grantService.cancellationDate;
            vm.grantService.processPerfAwardFilters.endDate = vm.grantService.endDate;
            vm.grantService.processPerfAwardFilters.perfGrantNumber = vm.grantService.perfGrantNumber;
            vm.grantService.processPerfAwardFilters.participantAttributeFilters = vm.participantAttributeFilter;
            vm.grantService.processPerfAwardFilters.grantAttributeFilters = vm.grantAttributeFilter;

            var processPerfAwardFilters = JSON.stringify(vm.grantService.processPerfAwardFilters);
            var getPromise = grantService.getRecordsForPerfEvents(processPerfAwardFilters);
            getPromise.then(function (result) {

                vm.grantService.processPerformanceAward = result;

                vm.totalRecords = result.awards.length;
                vm.noRecordsFound = result.awards.length === 0;

                var modifiedRecords = constructErrorMessages(result.awards);

                if (vm.grantService.selectedEventType === 0) {
                    //banking
                    if (vm.grantService.selectedModel === 2) vm.bankingGridOptions.data = modifiedRecords;
                    //hybrid
                    if (vm.grantService.selectedModel === 3) vm.hybridBankingGridOptions.data = modifiedRecords;
                }
                else if (vm.grantService.selectedEventType === 1) {
                    //NQ

                    vm.NQVestingGridOptions.data = modifiedRecords;

                } else {
                    // the others
                    vm.eventGridOptions.data = modifiedRecords;
                }

                if (vm.grantService.processPerformanceAward.awardsOutsideRangeFlag) {
                    vm.awardsOutsideRange = result.awardsOutsideRange;
                }

                uiAlertsService.clearAlerts();
            });
            getPromise.catch(function (error) {
                uiAlertsService.clearAlerts(alert);
                uiAlertsService.createErrorAlert(error);
            });
            getPromise.finally(function () {
                vm.grantService.isInitialized.intialized = true;
            });
        }


        vm.viewAwardsOutsideRange = function() {
            $uibModal.open({
                templateUrl: '/em/Areas/Administration/Angular/Grants/admin.grants.modal.awardsOutOfRange.details.html',
                controller: 'adminGrantsAwardsOutOfRangeDetailsController',
                controllerAs: 'ctrl',
                size:'new-grant-confirm',
                resolve: {
                    param: function() {
                        return { data: vm.awardsOutsideRange, performanceFactor: vm.grantService.performanceFactor };
                    }
                }
            });
        };

        function constructErrorMessages(records) {

            var modifiedRecords = angular.copy(records);
            var marketPriceDates = [];

            modifiedRecords.forEach(function (record) {

                if (angular.isDefined(record.marketPriceAtVest) && record.marketPriceAtVest <= 0) { // it could be -1, if entity not found
                    marketPriceDates.push(record.marketPriceDate);
                    record.isCheckboxRemoved = true;
                }

                if (angular.isDefined(record.bankingFullyProcessed) && record.bankingFullyProcessed === 'N') {
                    vm.bankingNotFullyProcessedErrorList.push(record.awardNumber);
                    record.isCheckboxRemoved = true;
                }
            });

            // remove duplicates
            marketPriceDates.forEach(function (dateStr) {
                if (vm.noMarketPriceErrorList.indexOf(dateStr) === -1) {
                    vm.noMarketPriceErrorList.push(dateStr);
                }
            });
            
            if (vm.noMarketPriceErrorList.length > 0) {
                vm.noMarketPriceError = "No Market Price exists for the following date(s). Processing cannot occur until a Market Price has been entered for the following date(s):";
            }

            if (vm.bankingNotFullyProcessedErrorList.length > 0) {
                vm.bankingNotFullyProcessedError =
                    "Below grants cannot be processed: Please process all its banking events first.";
            }

            return modifiedRecords;
        }



        $scope.$on('manualValidation', function (value) {
            if (angular.isDefined(value)) {
                validationService.setFormDirty($scope.performanceViewProcessEventForm);
            };
        });

        $scope.$watch('selectedRecords.rows', function (newVal, oldVal) {
            if (newVal !== oldVal) {
                $scope.$parent.headerCtrl.actionList.forEach(function(actionItem) {
                    if (actionItem.displayName === "PROCESS SELECTED") {
                        actionItem.disabled = newVal.length === 0;
                    }
                });
            }
        });
    }

})();