(function () {
    angular.module('admin.grants').controller('adminGrantsPerformanceController', ctrlFn);

    ctrlFn.$inject = ["grantService", "grantValidationService", "$scope", "validationService", "$localStorage", "$timeout", "uiAlertsService", "$uibModal", "$confirm"];
    function ctrlFn(grantService, grantValidationService, $scope, validationService, $localStorage, $timeout, uiAlertsService, $uibModal, $confirm) {
        var vm = this;
        vm.grantService = grantService;
        var precision = $localStorage.userProfileLocal.deuPrecision;
        vm.YNValues = [{ value: true, label: 'Yes' }, { value: false, label: 'No' }];
        vm.showPostPerfSegment = false;
        // accordion controls

        vm.performanceSection = { open: true };
        vm.performanceCycleSegmentSection = { open: true };
        vm.performanceCycleSegmentSectionPostperfFactor = { open: true };
        vm.performanceMetricSegmentSection = { open: true };
        vm.dividendEquivalentCashAccrucedSection = { open: true };
        vm.toggleAllText = "Collapse All";
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.performanceSection.open = false;
                vm.performanceCycleSegmentSection = { open: false };
                vm.performanceCycleSegmentSectionPostperfFactor = { open: false };
                vm.performanceMetricSegmentSection = { open: false };
                vm.dividendEquivalentCashAccrucedSection = { open: false };
                vm.toggleAllText = "Expand All";
            } else {
                vm.performanceSection.open = true;
                vm.performanceCycleSegmentSection = { open: true };
                vm.performanceCycleSegmentSectionPostperfFactor = { open: true };
                vm.performanceMetricSegmentSection = { open: true };
                vm.dividendEquivalentCashAccrucedSection = { open: true };
                vm.toggleAllText = "Collapse All";
            }
        }

        // grid options
        vm.cycleGridOptionsWithDEU = {};
        vm.cycleGridOptionsWithDEUHybrid = {};
        vm.cycleGridOptionsWithoutDEU = {};
        vm.cycleGridOptionsWithoutDEUHybrid = {};
        vm.metricGridOptionsWithDEU = {};
        vm.metricGridOptionsWithDEUHybrid = {};
        vm.metricGridOptionsWithoutDEU = {};
        vm.metricGridOptionsWithoutDEUHybrid = {};
        vm.cycleGridOptionsPostPerf = {}; 
        vm.cycleSharesTitle = ($localStorage.userProfileLocal.configCompanyName?.toLowerCase() === "nextgen") ? "Performance Accrual Shares" : "Banked Shares For Cycle";
        vm.deuForCycleTitle = ($localStorage.userProfileLocal.configCompanyName?.toLowerCase() === "nextgen") ? "DEUs for Cycle" : "Banked DEUs for Cycle";
        // for cycle
        vm.cycleGridOptionsWithDEU.columnDefs = [
            {
                field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "cycleBeginDate", displayName: "Cycle Begin Date", enableColumnMenu: false, cellFilter: 'companyDate', filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "cycleEndDate", displayName: "Cycle End Date", enableColumnMenu: false, cellFilter: 'companyDate', filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "vestDate", displayName: "Vesting Date", enableColumnMenu: false, cellFilter: 'companyDate', filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "cycleLength", displayName: "Cycle Length", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "percentSharesGranted", displayName: "% of Granted Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "cycleTargetShares", displayName: "Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "manualCancelledShares", displayName: "Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "adjustedTargetShares", displayName: "Adjusted Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "cycleSharesCancelled", displayName: "Cycle Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "cycleIncrementalShares", displayName: "Cycle Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "bankedSharesForCycle", displayName: vm.cycleSharesTitle, enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "deuCycleTargetShares", displayName: "Cycle Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuManualCancelledShares", displayName: "Manually Cancelled DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "deuAdjustedTargetShares", displayName: "Adjusted Cycle Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "deuCycleSharesCancelled", displayName: "Cycle DEUs Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuCycleIncrementalShares", displayName: "Cycle Incremental DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuBankedSharesForCycle", displayName: vm.deuForCycleTitle, enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "accountingEffectiveDate", displayName: "Accounting Effective Date", enableColumnMenu: false, cellFilter: 'companyDate', filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            }
        ];

        // for cycle
        vm.cycleGridOptionsWithDEUHybrid.columnDefs = [
            {
                field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "cycleBeginDate", displayName: "Cycle Begin Date", enableColumnMenu: false, cellFilter: 'companyDate', cellClass: 'grid-align-center', filterCellFiltered: true, enableCellEdit: false, type: "date", minWidth: 100
            },
            {
                field: "cycleEndDate", displayName: "Cycle End Date", enableColumnMenu: false, cellFilter: 'companyDate', cellClass: 'grid-align-center', filterCellFiltered: true, enableCellEdit: false, type: "date", minWidth: 100
            },
            {
                field: "vestDate", displayName: "Vesting Date", enableColumnMenu: false, cellFilter: 'companyDate', filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "percentSharesGranted", displayName: "% of Granted Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "cycleTargetShares", displayName: "Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "manualCancelledShares", displayName: "Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "adjustedTargetShares", displayName: "Adjusted Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "cycleSharesCancelled", displayName: "Cycle Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "cycleIncrementalShares", displayName: "Cycle Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "bankedSharesForCycle", displayName: vm.cycleSharesTitle, enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "deuCycleTargetShares", displayName: "Cycle Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuManualCancelledShares", displayName: "Manually Cancelled DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "deuAdjustedTargetShares", displayName: "Adjusted Cycle Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "deuCycleSharesCancelled", displayName: "Cycle DEUs Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuCycleIncrementalShares", displayName: "Cycle Incremental DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuBankedSharesForCycle", displayName: vm.deuForCycleTitle, enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "accountingEffectiveDate", displayName: "Accounting Effective Date", enableColumnMenu: false, cellFilter: 'companyDate', filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            }
        ];

        vm.cycleGridOptionsWithoutDEU.columnDefs = [
            {
                field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, cellClass: 'grid-align-center', type: "number", minWidth: 100
            },
            {
                field: "cycleBeginDate", displayName: "Cycle Begin Date", enableColumnMenu: false, cellFilter: 'companyDate', cellClass: 'grid-align-center', filterCellFiltered: true, enableCellEdit: false, type: "date", minWidth: 100
            },
            {
                field: "cycleEndDate", displayName: "Cycle End Date", enableColumnMenu: false, cellFilter: 'companyDate', cellClass: 'grid-align-center', filterCellFiltered: true, enableCellEdit: false, type: "date", minWidth: 100
            },
            {
                field: "vestDate", displayName: "Vesting Date", enableColumnMenu: false, cellFilter: 'companyDate', filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "cycleLength", displayName: "Cycle Length", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "percentSharesGranted", displayName: "% of Granted Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "cycleTargetShares", displayName: "Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "manualCancelledShares", displayName: "Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "adjustedTargetShares", displayName: "Adjusted Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "cycleSharesCancelled", displayName: "Cycle Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "cycleIncrementalShares", displayName: "Cycle Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "bankedSharesForCycle", displayName: vm.cycleSharesTitle, enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "accountingEffectiveDate", displayName: "Accounting Effective Date", enableColumnMenu: false, cellFilter: 'companyDate', filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            }
        ];

        vm.cycleGridOptionsWithoutDEUHybrid.columnDefs = [
            {
                field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, cellClass: 'grid-align-center', type: "number", minWidth: 100
            },
            {
                field: "cycleBeginDate", displayName: "Cycle Begin Date", enableColumnMenu: false, cellFilter: 'companyDate', cellClass: 'grid-align-center', filterCellFiltered: true, enableCellEdit: false, type: "date", minWidth: 100
            },
            {
                field: "cycleEndDate", displayName: "Cycle End Date", enableColumnMenu: false, cellFilter: 'companyDate', cellClass: 'grid-align-center', filterCellFiltered: true, enableCellEdit: false, type: "date", minWidth: 100
            },
            {
                field: "vestDate", displayName: "Vesting Date", enableColumnMenu: false, cellFilter: 'companyDate', filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "percentSharesGranted", displayName: "% of Granted Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "cycleTargetShares", displayName: "Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "manualCancelledShares", displayName: "Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "adjustedTargetShares", displayName: "Adjusted Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "cycleSharesCancelled", displayName: "Cycle Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "cycleIncrementalShares", displayName: "Cycle Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "bankedSharesForCycle", displayName: vm.cycleSharesTitle, enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "accountingEffectiveDate", displayName: "Accounting Effective Date", enableColumnMenu: false, cellFilter: 'companyDate', filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            }
        ];

        // for cycle
        vm.cycleGridOptionsPostPerf.columnDefs = [
            {
                field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "cycleBeginDate", displayName: "Cycle Begin Date", enableColumnMenu: false, cellFilter: 'companyDate', filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 150
            },
            {
                field: "cycleEndDate", displayName: "Cycle End Date", enableColumnMenu: false, cellFilter: 'companyDate', filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "vestDate", displayName: "Vesting Date", enableColumnMenu: false, cellFilter: 'companyDate', filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "cycleLength", displayName: "Cycle Length", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "percentSharesGranted", displayName: "% of Granted Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "postPerfDEUCycleTargetShares", displayName: "Cycle Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "postPerfDEUAdjustedTargetShares", displayName: "Adjusted Cycle Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "postPerfDEUCycleSharesCancelled", displayName: "Cycle DEUs Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "postPerfDEUCycleIncrementalShares", displayName: "Cycle Incremental DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "postPerfDEUBankedSharesForCycle", displayName: vm.deuForCycleTitle, enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "accountingEffectiveDate", displayName: "Accounting Effective Date", enableColumnMenu: false, cellFilter: 'companyDate', filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            }
        ];

        // For Metric
        vm.metricGridOptionsWithDEU.columnDefs = [
            {
                field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "metricNumber", displayName: "Metric Number", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "metricName", displayName: "Metric Name", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 200
            },
            {
                field: "percentOfCycleSegmentShares", displayName: "% of Cycles Segment Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "minimumPerformanceFactor", displayName: "Min. Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "maximumPerformanceFactor", displayName: "Max. Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "metricTargetShares", displayName: "Metric Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricManualCancelledShares", displayName: "Metric Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 117, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricAdjustedTargetShares", displayName: "Metric Adjusted Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricCancelledShares", displayName: "Metric Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricIncrementalShares", displayName: "Metric Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "actualPerformanceFactor", displayName: "Actual Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "deuMetricTargetShares", displayName: "Metric Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuMetricManualCancelledShares", displayName: "Metric Manually Cancelled DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 110, cellFilter: formatNumber()
            },
            {
                field: "deuMetricAdjustedTargetShares", displayName: "Metric Adjusted Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuMetricCancelledShares", displayName: "Metric Cancelled DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuMetricIncrementalShares", displayName: "Metric Incremental DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "processedDate", displayName: "Date Processed (blank = not processed)", enableColumnMenu: false, cellFilter: "companyDateTime", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 180
            }
        ];

        // For Metric
        vm.metricGridOptionsWithDEUHybrid.columnDefs = [
            {
                field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "metricNumber", displayName: "Metric Number", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "metricName", displayName: "Metric Name", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 200
            },
            {
                field: "percentOfCycleSegmentShares", displayName: "% of Cycles Segment Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "performanceTreatmentType", displayName: "Performance Treatment Type", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 100
            },
            {
                field: "minimumPerformanceFactor", displayName: "Min. Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "maximumPerformanceFactor", displayName: "Max. Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "metricTargetShares", displayName: "Metric Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricManualCancelledShares", displayName: "Metric Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 117, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricAdjustedTargetShares", displayName: "Metric Adjusted Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricCancelledShares", displayName: "Metric Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricIncrementalShares", displayName: "Metric Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "actualPerformanceFactor", displayName: "Actual Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "deuMetricTargetShares", displayName: "Metric Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuMetricManualCancelledShares", displayName: "Metric Manually Cancelled DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 110, cellFilter: formatNumber()
            },
            {
                field: "deuMetricAdjustedTargetShares", displayName: "Metric Adjusted Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuMetricCancelledShares", displayName: "Metric Cancelled DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuMetricIncrementalShares", displayName: "Metric Incremental DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "processedDate", displayName: "Date Processed (blank = not processed)", enableColumnMenu: false, cellFilter: "companyDateTime", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 180
            }
        ];

        vm.metricGridOptionsWithoutDEU.columnDefs = [
            {
                field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "metricNumber", displayName: "Metric Number", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "metricName", displayName: "Metric Name", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 200
            },
            {
                field: "percentOfCycleSegmentShares", displayName: "% of Cycles Segment Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "minimumPerformanceFactor", displayName: "Min. Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "maximumPerformanceFactor", displayName: "Max. Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "metricTargetShares", displayName: "Metric Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricManualCancelledShares", displayName: "Metric Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 117, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricAdjustedTargetShares", displayName: "Metric Adjusted Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricCancelledShares", displayName: "Metric Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricIncrementalShares", displayName: "Metric Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "actualPerformanceFactor", displayName: "Actual Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "processedDate", displayName: "Date Processed (blank = not processed)", enableColumnMenu: false, cellFilter: "companyDateTime", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 180
            }
        ];

        vm.metricGridOptionsWithoutDEUHybrid.columnDefs = [
            {
                field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "metricNumber", displayName: "Metric Number", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "metricName", displayName: "Metric Name", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 200
            },
            {
                field: "percentOfCycleSegmentShares", displayName: "% of Cycles Segment Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "performanceTreatmentType", displayName: "Performance Treatment Type", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 100
            },
            {
                field: "minimumPerformanceFactor", displayName: "Min. Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "maximumPerformanceFactor", displayName: "Max. Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "metricTargetShares", displayName: "Metric Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricManualCancelledShares", displayName: "Metric Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 117, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricAdjustedTargetShares", displayName: "Metric Adjusted Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricCancelledShares", displayName: "Metric Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "metricIncrementalShares", displayName: "Metric Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: vm.grantService.formatShareNumber()
            },
            {
                field: "actualPerformanceFactor", displayName: "Actual Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "processedDate", displayName: "Date Processed (blank = not processed)", enableColumnMenu: false, cellFilter: "companyDateTime", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 180
            }
        ];
        vm.expandBody = function () {
            if (vm.performanceSection.open) {
                vm.toggleAllText = "Collapse All";
                $scope.$emit("expandPerformanceBody");
            } else {
                vm.performanceSection.open = true;
                $timeout(function () {
                    vm.expandBody();
                },
                    800);
            }

        }



        function formatNumber() {
            return 'formatNumberLocale:' + precision;
        }

        function adjustDataForProfile() {

            // building cycle metric objects all at once
            if (vm.grantService.grant.awardType) { // do not do anything if data is not ready
                var cycleSegments = vm.grantService.grant.performanceCycleSegments;
                if (cycleSegments) {
                    var metricSegments = [];
                    var vestingStartDate = vm.grantService.grant.vestingStartDate;

                    cycleSegments.forEach(function (cycleSegment) {

                        var beginDate = moment(cycleSegment.cycleBeginDate);
                        var endDate = moment(cycleSegment.cycleEndDate);

                        var duration = moment.duration(endDate.diff(beginDate));
                        if (cycleSegment.unit === 'Y') {
                            cycleSegment.cycleLength = parseFloat(duration.asYears().toFixed(1)) + ' Year(s)';
                        } else if (cycleSegment.unit === 'M') {
                            cycleSegment.cycleLength = parseFloat(duration.asMonths().toFixed(1)) + ' Month(s)';
                        } else if (cycleSegment.unit === 'D') {
                            cycleSegment.cycleLength = parseFloat(duration.asDays().toFixed(1)) + ' Day(s)';
                        } else {
                            cycleSegment.cycleLength = cycleSegment.time + ' ' + cycleSegment.unit;
                        }
                        cycleSegment.vestingStartDate = vestingStartDate;
                        cycleSegment.performanceMetricSegments.forEach(function (metricSegment) {
                            var tempMetricSegment = metricSegment;
                            tempMetricSegment.cycleNumber = cycleSegment.cycleNumber;
                            metricSegments.push(tempMetricSegment);
                        });
                    });
                    vm.cycleGridOptionsWithDEU.data = cycleSegments;
                    vm.cycleGridOptionsWithDEUHybrid.data = cycleSegments;
                    vm.cycleGridOptionsWithoutDEU.data = cycleSegments;
                    vm.cycleGridOptionsWithoutDEUHybrid.data = cycleSegments;
                    vm.cycleGridOptionsPostPerf.data = cycleSegments;
                    
                    vm.metricGridOptionsWithDEU.data = metricSegments;
                    vm.metricGridOptionsWithoutDEU.data = metricSegments;
                    vm.metricGridOptionsWithDEUHybrid.data = metricSegments;
                    vm.metricGridOptionsWithoutDEUHybrid.data = metricSegments;

                    if (vm.grantService.isHybridModelEnabled && vm.grantService.getDisplayAwardType() === 'PSUB') {
                        vm.cycleGridOptionsPostPerf.data.forEach(function (x) {
                            if (x.postPerfDEUCycleTargetShares)
                                vm.showPostPerfSegment = true;
                        });
                    }
                }
            }
        }


        // calling this function for the case we switch to Performance tab
        adjustDataForProfile();

        // update performance cycle segment detail changes
        vm.saveDetailChanges = function (rowEntity) {
            uiAlertsService.clearAlerts();
            uiAlertsService.createSavingAlert();
            var asOfDate;
            vm.grantService.grant.vestingSchedules.forEach(function (item) {
                //get the latest asOfDate
                if (!asOfDate) {
                    asOfDate = item.vestingStart;
                } else if (asOfDate < item.vestingStart) {
                    asOfDate = item.vestingStart;
                }
            });
            var detail = {
                asOfDate: asOfDate,
                segmentNumber: vm.grantService.grant.performanceAwardType === 'Banking' ? 1 : rowEntity.cycleNumber,
                datePerformanceFactorApplied: new Date(rowEntity.accountingEffectiveDate),
                vestDate: rowEntity.vestDate,
                id: vm.grantService.grant.vestingScheduleId
            };
            var savePromise = vm.grantService.updateVestingSchedPromise(detail, vm.grantService.grant.vestingScheduleId);
            savePromise.then(function (result) {
                if (result.successful) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createSavedAlert();
                }
                $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
            });
            savePromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
                vm.grantService.isInitialized.initialized = true;
            });
        };

        // this is where performance cycle segments opens the detail modal
        vm.onClickPerfCycleSegment = function (rowEntity) {
            uiAlertsService.clearAlerts();

            if (vm.grantService.grant.grantHasTerminationWithProration) {

                return;
            }

            if (rowEntity && !rowEntity.accountingEffectiveDate) {
                return;
            }
            $confirm({
                text:
                    'Accounting adjustments will occur on the date entered in Accounting Effective Date ' +
                    'field.  This date can only be edited after the vesting event has been processed, and ' +
                    'must be on or after the vesting date.\n\nIf performance was earned at less than ' +
                    '100 %, please adjust the Cancellation Effective Date on the cancellation record ' +
                    'when changing the Accounting Effective Date. Continue ?'
            },
                { size: 'sm modal-multiline' }).then(function () {
                    var perfCycleSegment = window.angular.copy(rowEntity);
                    var modalPromise = $uibModal.open({
                        templateUrl:
                            "/em/Areas/Administration/Angular/Grants/admin.grants.modal.performance.perfcyclesegments.html",
                        controller: "adminGrantsPerfCycleSegmentDetailsController",
                        controllerAs: 'ctrl',
                        size: 'sm',
                        resolve: {
                            perfCycleSegment: function () {
                                return perfCycleSegment;
                            }
                        }
                    });
                    modalPromise.result.then(function (perfCycleSegment) {
                        vm.grantService.isInitialized.initialized = false;
                        vm.saveDetailChanges(perfCycleSegment);
                    });
                });
        };

        // calling this function for the case we refresh the page while we are in Performance tab
        $scope.$on('grantDataReady', function () {
            adjustDataForProfile();
        });

        // validation
        $scope.$watch('detailForm.performanceForm.$valid', function (value) {

            if (angular.isDefined(value)) {
                grantValidationService.validationContext.performanceForm = value;

                //Force the field validation
                if (grantValidationService.validationContext.persistTabErrors) {
                    validationService.setFormDirty($scope.detailForm.profileForm);
                }
            }
        });
        $scope.$on('manualValidation', function () {
            validationService.setFormDirty($scope.detailForm.performanceForm);
        });

        $scope.$watch(function () {
            return vm.grantService.awardOptions.basePlans;
        },
            function () {
                if (vm.grantService.grant && vm.grantService.grant.awardType == 'PIU') {
                    vm.grantService.awardOptions.plans = vm.grantService.awardOptions.basePlans.filter(plan => plan.enablePiu == 'Y');
                    vm.grantService.enablePiu = 'Y';
                }
            });
        $scope.$watch(function () {
            return vm.grantService.grant.awardType;
        },
            function () {
                if (vm.grantService.awardOptions.basePlans && vm.grantService.grant.awardType == 'PIU') {
                    vm.grantService.awardOptions.plans = vm.grantService.awardOptions.basePlans.filter(plan => plan.enablePiu == 'Y');
                    vm.grantService.enablePiu = 'Y';
                }
            });

    }

})();