(function () {
    angular.module('admin.grants').controller('adminGrantsPerformanceController', ctrlFn);

    ctrlFn.$inject = ["grantService", "grantValidationService", "$scope", "validationService", "$localStorage", "$timeout"];
    function ctrlFn(grantService, grantValidationService, $scope, validationService, $localStorage, $timeout) {
        var me = this;
        me.grantService = grantService;
        var precision = $localStorage.userProfileLocal.deuPrecision;
        me.YNValues = [{ value: true, label: 'Yes' }, { value: false, label: 'No' }];

        // accordion controls

        me.performanceSection = { open: true };
        me.toggleAllText = "Collapse All";
        me.toggleAll = function () {
            if (me.toggleAllText === "Collapse All") {
                me.performanceSection.open = false;
                me.toggleAllText = "Expand All";
            } else {
                me.performanceSection.open = true;
                me.toggleAllText = "Collapse All";
            }
        }

        // grid options
        me.cycleGridOptionsWithDEU = {};
        me.cycleGridOptionsWithoutDEU = {};
        me.metricGridOptionsWithDEU = {};
        me.metricGridOptionsWithoutDEU = {};

        // for cycle
        me.cycleGridOptionsWithDEU.columnDefs = [
            {
                field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "cycleBeginDate", displayName: "Cycle Begin Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 150
            },
            {
                field: "cycleEndDate", displayName: "Cycle End Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "vestDate", displayName: "Vesting Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "cycleLength", displayName: "Cycle Length", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "percentSharesGranted", displayName: "% of Granted Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "cycleTargetShares", displayName: "Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100
            },
            {
                field: "cycleSharesCancelled", displayName: "Cycle Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number",cellClass: 'grid-align-number-right', minWidth: 100
            },
            {
                field: "cycleIncrementalShares", displayName: "Cycle Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100
            },
            {
                field: "bankedSharesForCycle", displayName: "Banked Shares For Cycle", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100
            },
            {
                field: "deuCycleTargetShares", displayName: "Cycle Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuCycleSharesCancelled", displayName: "Cycle DEUs Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuCycleIncrementalShares", displayName: "Cycle Incremental DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuBankedSharesForCycle", displayName: "Banked DEUs for Cycle", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            }
        ];

        me.cycleGridOptionsWithoutDEU.columnDefs = [
            {
                field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, cellClass: 'grid-align-center', type: "number", minWidth: 100
            },
            {
                field: "cycleBeginDate", displayName: "Cycle Begin Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", cellClass: 'grid-align-center', filterCellFiltered: true, enableCellEdit: false, type: "date", minWidth: 200
            },
            {
                field: "cycleEndDate", displayName: "Cycle End Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", cellClass: 'grid-align-center', filterCellFiltered: true, enableCellEdit: false, type: "date", minWidth: 100
            },
            {
                field: "cycleLength", displayName: "Cycle Length", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "percentSharesGranted", displayName: "% of Granted Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "cycleTargetShares", displayName: "Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100
            },
            {
                field: "cycleSharesCancelled", displayName: "Cycle Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100
            },
            {
                field: "cycleIncrementalShares", displayName: "Cycle Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100
            },
            {
                field: "bankedSharesForCycle", displayName: "Banked Shares For Cycle", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100
            }
        ];

        // For Metric
        me.metricGridOptionsWithDEU.columnDefs = [
            {
                field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "metricNumber", displayName: "Metric Number", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "metricName", displayName: "Metric Name", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150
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
                field: "metricTargetShares", displayName: "Metric Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100
            },
            {
                field: "metricCancelledShares", displayName: "Metric Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100
            },
            {
                field: "metricIncrementalShares", displayName: "Metric Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100
            },
            {
                field: "actualPerformanceFactor", displayName: "Actual Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "deuMetricTargetShares", displayName: "Metric Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuMetricCancelledShares", displayName: "Metric Cancelled DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "deuMetricIncrementalShares", displayName: "Metric Incremental DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: formatNumber()
            },
            {
                field: "processedDate", displayName: "Date Processed (blank = not processed)", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 150
            }
        ];

        me.metricGridOptionsWithoutDEU.columnDefs = [
            {
                field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-center', minWidth: 100
            },
            {
                field: "metricNumber", displayName: "Metric Number", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "metricName", displayName: "Metric Name", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 150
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
                field: "metricTargetShares", displayName: "Metric Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100
            },
            {
                field: "metricCancelledShares", displayName: "Metric Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100
            },
            {
                field: "metricIncrementalShares", displayName: "Metric Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100
            },
            {
                field: "actualPerformanceFactor", displayName: "Actual Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
            },
            {
                field: "processedDate", displayName: "Date Processed (blank = not processed)", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 150
            }
        ];

        me.expandBody = function () {
            if (me.performanceSection.open) {
                me.toggleAllText = "Collapse All";
                $scope.$emit("expandPerformanceBody");
            } else {
                me.performanceSection.open = true;
                $timeout(function() {
                        me.expandBody();
                    },
                    800);
            }

        }



        function formatNumber() {
            return 'formatNumberLocale:' + precision;
        }

        function adjustDataForProfile() {

            // building cycle metric objects all at once
            if (me.grantService.grant.awardType) { // do not do anything if data is not ready
                var cycleSegments = me.grantService.grant.performanceCycleSegments;
                if (cycleSegments) {
                    var metricSegments = [];
                    var vestingStartDate = me.grantService.grant.vestingStartDate;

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
                    me.cycleGridOptionsWithDEU.data = cycleSegments;
                    me.cycleGridOptionsWithoutDEU.data = cycleSegments;

                    me.metricGridOptionsWithDEU.data = metricSegments;
                    me.metricGridOptionsWithoutDEU.data = metricSegments;
                }
            }

        }

        // calling this function for the case we switch to Performance tab
        adjustDataForProfile();

        // calling this function for the case we refresh the page whille we are in Performance tab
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

       

    }

})();