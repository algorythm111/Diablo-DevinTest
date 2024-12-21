(() => {
    class AdminGrantsPerformanceController implements ng.IController {
        public YNValues: any[];
        public performanceSection: any;
        public toggleAllText: string;
        public cycleGridOptionsWithDEU: any;
        public cycleGridOptionsWithDEUHybrid: any;
        public cycleGridOptionsWithoutDEU: any;
        public cycleGridOptionsWithoutDEUHybrid: any;
        public metricGridOptionsWithDEU: any;
        public metricGridOptionsWithDEUHybrid: any;
        public metricGridOptionsWithoutDEU: any;
        public metricGridOptionsWithoutDEUHybrid: any;
        private precision: any;

        static readonly $inject = [
            "grantService", 
            "grantValidationService", 
            "$scope", 
            "validationService", 
            "$localStorage", 
            "$timeout", 
            "uiAlertsService", 
            "$uibModal", 
            "$confirm"
        ];

        constructor(
            private readonly grantService: any,
            private readonly grantValidationService: any,
            private readonly $scope: any,
            private readonly validationService: any,
            private readonly $localStorage: any,
            private readonly $timeout: ng.ITimeoutService,
            private readonly uiAlertsService: any,
            private readonly $uibModal: any,
            private readonly $confirm: any
        ) {
            this.grantService = grantService;
            this.precision = $localStorage.userProfileLocal.deuPrecision;
            this.YNValues = [{ value: true, label: 'Yes' }, { value: false, label: 'No' }];

            // accordion controls
            this.performanceSection = { open: true };
            this.toggleAllText = "Collapse All";

            // grid options
            this.cycleGridOptionsWithDEU = {};
            this.cycleGridOptionsWithDEUHybrid = {};
            this.cycleGridOptionsWithoutDEU = {};
            this.cycleGridOptionsWithoutDEUHybrid = {};
            this.metricGridOptionsWithDEU = {};
            this.metricGridOptionsWithDEUHybrid = {};
            this.metricGridOptionsWithoutDEU = {};
            this.metricGridOptionsWithoutDEUHybrid = {};

            this.initializeGridOptions();
            this.adjustDataForProfile();

            // calling this function for the case we switch to Performance tab
            this.adjustDataForProfile();

            // calling this function for the case we refresh the page while we are in Performance tab
            $scope.$on('grantDataReady', () => {
                this.adjustDataForProfile();
            });

            // validation
            $scope.$watch('detailForm.performanceForm.$valid', (value: any) => {
                if (angular.isDefined(value)) {
                    grantValidationService.validationContext.performanceForm = value;

                    //Force the field validation
                    if (grantValidationService.validationContext.persistTabErrors) {
                        validationService.setFormDirty($scope.detailForm.profileForm);
                    }
                }
            });

            $scope.$on('manualValidation', () => {
                validationService.setFormDirty($scope.detailForm.performanceForm);
            });

            $scope.$watch(() => {
                return this.grantService.awardOptions.basePlans;
            }, () => {
                if (this.grantService.grant && this.grantService.grant.awardType == 'PIU') {
                    this.grantService.awardOptions.plans = this.grantService.awardOptions.basePlans.filter((plan: any) => plan.enablePiu == 'Y');
                    this.grantService.enablePiu = 'Y';
                }
            });

            $scope.$watch(() => {
                return this.grantService.grant.awardType;
            }, () => {
                if (this.grantService.awardOptions.basePlans && this.grantService.grant.awardType == 'PIU') {
                    this.grantService.awardOptions.plans = this.grantService.awardOptions.basePlans.filter((plan: any) => plan.enablePiu == 'Y');
                    this.grantService.enablePiu = 'Y';
                }
            });
        }

        public toggleAll() {
            if (this.toggleAllText === "Collapse All") {
                this.performanceSection.open = false;
                this.toggleAllText = "Expand All";
            } else {
                this.performanceSection.open = true;
                this.toggleAllText = "Collapse All";
            }
        }

        public expandBody() {
            if (this.performanceSection.open) {
                this.toggleAllText = "Collapse All";
                this.$scope.$emit("expandPerformanceBody");
            } else {
                this.performanceSection.open = true;
                this.$timeout(() => {
                    this.expandBody();
                }, 800);
            }
        }

        private formatNumber() {
            return 'formatNumberLocale:' + this.precision;
        }

        private adjustDataForProfile() {
            // building cycle metric objects all at once
            if (this.grantService.grant.awardType) { // do not do anything if data is not ready
                var cycleSegments = this.grantService.grant.performanceCycleSegments;
                if (cycleSegments) {
                    var metricSegments = [];
                    var vestingStartDate = this.grantService.grant.vestingStartDate;

                    cycleSegments.forEach((cycleSegment: any) => {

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
                        cycleSegment.performanceMetricSegments.forEach((metricSegment: any) => {
                            var tempMetricSegment = metricSegment;
                            tempMetricSegment.cycleNumber = cycleSegment.cycleNumber;
                            metricSegments.push(tempMetricSegment);
                        });
                    });
                    this.cycleGridOptionsWithDEU.data = cycleSegments;
                    this.cycleGridOptionsWithDEUHybrid.data = cycleSegments;
                    this.cycleGridOptionsWithoutDEU.data = cycleSegments;
                    this.cycleGridOptionsWithoutDEUHybrid.data = cycleSegments;

                    this.metricGridOptionsWithDEU.data = metricSegments;
                    this.metricGridOptionsWithoutDEU.data = metricSegments;
                    this.metricGridOptionsWithDEUHybrid.data = metricSegments;
                    this.metricGridOptionsWithoutDEUHybrid.data = metricSegments;
                }
            }
        }

        private initializeGridOptions() {
            // for cycle
            this.cycleGridOptionsWithDEU.columnDefs = [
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
                    field: "percentSharesGranted", displayName: "% of Granted Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "cycleTargetShares", displayName: "Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "manualCancelledShares", displayName: "Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "adjustedTargetShares", displayName: "Adjusted Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "cycleSharesCancelled", displayName: "Cycle Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "cycleIncrementalShares", displayName: "Cycle Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "bankedSharesForCycle", displayName: "Banked Shares For Cycle", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "deuCycleTargetShares", displayName: "Cycle Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "deuManualCancelledShares", displayName: "Manually Cancelled DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "deuAdjustedTargetShares", displayName: "Adjusted Cycle Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "deuCycleSharesCancelled", displayName: "Cycle DEUs Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "deuCycleIncrementalShares", displayName: "Cycle Incremental DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "deuBankedSharesForCycle", displayName: "Banked DEUs for Cycle", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "accountingEffectiveDate", displayName: "Accounting Effective Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
                }
            ];

            // for cycle
            this.cycleGridOptionsWithDEUHybrid.columnDefs = [
                {
                    field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-center', minWidth: 100
                },
                {
                    field: "vestDate", displayName: "Vesting Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
                },
                {
                    field: "percentSharesGranted", displayName: "% of Granted Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "cycleTargetShares", displayName: "Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "manualCancelledShares", displayName: "Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "adjustedTargetShares", displayName: "Adjusted Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "cycleSharesCancelled", displayName: "Cycle Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "cycleIncrementalShares", displayName: "Cycle Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "bankedSharesForCycle", displayName: "Banked Shares For Cycle", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "deuCycleTargetShares", displayName: "Cycle Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "deuManualCancelledShares", displayName: "Manually Cancelled DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "deuAdjustedTargetShares", displayName: "Adjusted Cycle Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "deuCycleSharesCancelled", displayName: "Cycle DEUs Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "deuCycleIncrementalShares", displayName: "Cycle Incremental DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "deuBankedSharesForCycle", displayName: "Banked DEUs for Cycle", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "accountingEffectiveDate", displayName: "Accounting Effective Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
                }
            ];

            this.cycleGridOptionsWithoutDEU.columnDefs = [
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
                    field: "vestDate", displayName: "Vesting Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
                },
                {
                    field: "cycleLength", displayName: "Cycle Length", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
                },
                {
                    field: "percentSharesGranted", displayName: "% of Granted Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
                },
                {
                    field: "cycleTargetShares", displayName: "Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "manualCancelledShares", displayName: "Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "adjustedTargetShares", displayName: "Adjusted Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "cycleSharesCancelled", displayName: "Cycle Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "cycleIncrementalShares", displayName: "Cycle Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "bankedSharesForCycle", displayName: "Banked Shares For Cycle", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "accountingEffectiveDate", displayName: "Accounting Effective Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
                }
            ];

            this.cycleGridOptionsWithoutDEUHybrid.columnDefs = [
                {
                    field: "cycleNumber", displayName: "Cycle Number", enableColumnMenu: false, enableCellEdit: false, cellClass: 'grid-align-center', type: "number", minWidth: 100
                },
                {
                    field: "vestDate", displayName: "Vesting Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
                },
                {
                    field: "percentSharesGranted", displayName: "% of Granted Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
                },
                {
                    field: "cycleTargetShares", displayName: "Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "manualCancelledShares", displayName: "Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "adjustedTargetShares", displayName: "Adjusted Cycle Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "cycleSharesCancelled", displayName: "Cycle Shares Cancelled", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "cycleIncrementalShares", displayName: "Cycle Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "bankedSharesForCycle", displayName: "Banked Shares For Cycle", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "accountingEffectiveDate", displayName: "Accounting Effective Date", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 100
                }
            ];
            
            // For Metric
            this.metricGridOptionsWithDEU.columnDefs = [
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
                    field: "metricTargetShares", displayName: "Metric Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricManualCancelledShares", displayName: "Metric Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 117, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricAdjustedTargetShares", displayName: "Metric Adjusted Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricCancelledShares", displayName: "Metric Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricIncrementalShares", displayName: "Metric Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "actualPerformanceFactor", displayName: "Actual Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
                },
                {
                    field: "deuMetricTargetShares", displayName: "Metric Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "deuMetricManualCancelledShares", displayName: "Metric Manually Cancelled DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 110, cellFilter: this.formatNumber()
                },
                {
                    field: "deuMetricAdjustedTargetShares", displayName: "Metric Adjusted Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "deuMetricCancelledShares", displayName: "Metric Cancelled DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "deuMetricIncrementalShares", displayName: "Metric Incremental DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "processedDate", displayName: "Date Processed (blank = not processed)", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 150
                }
            ];

            // For Metric
            this.metricGridOptionsWithDEUHybrid.columnDefs = [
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
                    field: "performanceTreatmentType", displayName: "Performance Treatment Type", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 100
                },            
                {
                    field: "minimumPerformanceFactor", displayName: "Min. Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
                },
                {
                    field: "maximumPerformanceFactor", displayName: "Max. Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
                },
                {
                    field: "metricTargetShares", displayName: "Metric Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricManualCancelledShares", displayName: "Metric Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 117, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricAdjustedTargetShares", displayName: "Metric Adjusted Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricCancelledShares", displayName: "Metric Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricIncrementalShares", displayName: "Metric Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "actualPerformanceFactor", displayName: "Actual Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
                },
                {
                    field: "deuMetricTargetShares", displayName: "Metric Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "deuMetricManualCancelledShares", displayName: "Metric Manually Cancelled DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 110, cellFilter: this.formatNumber()
                },
                {
                    field: "deuMetricAdjustedTargetShares", displayName: "Metric Adjusted Target DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "deuMetricCancelledShares", displayName: "Metric Cancelled DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "deuMetricIncrementalShares", displayName: "Metric Incremental DEUs", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.formatNumber()
                },
                {
                    field: "processedDate", displayName: "Date Processed (blank = not processed)", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 150
                }
            ];

            this.metricGridOptionsWithoutDEU.columnDefs = [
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
                    field: "metricTargetShares", displayName: "Metric Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricManualCancelledShares", displayName: "Metric Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 117, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricAdjustedTargetShares", displayName: "Metric Adjusted Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricCancelledShares", displayName: "Metric Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricIncrementalShares", displayName: "Metric Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "actualPerformanceFactor", displayName: "Actual Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
                },
                {
                    field: "processedDate", displayName: "Date Processed (blank = not processed)", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 150
                }
            ];

            this.metricGridOptionsWithoutDEUHybrid.columnDefs = [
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
                    field: "performanceTreatmentType", displayName: "Performance Treatment Type", enableColumnMenu: false, enableCellEdit: false, type: "text", minWidth: 100
                },
                {
                    field: "minimumPerformanceFactor", displayName: "Min. Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
                },
                {
                    field: "maximumPerformanceFactor", displayName: "Max. Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
                },
                {
                    field: "metricTargetShares", displayName: "Metric Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricManualCancelledShares", displayName: "Metric Manually Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 117, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricAdjustedTargetShares", displayName: "Metric Adjusted Target Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricCancelledShares", displayName: "Metric Cancelled Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "metricIncrementalShares", displayName: "Metric Incremental Shares", enableColumnMenu: false, enableCellEdit: false, type: "number", cellClass: 'grid-align-number-right', minWidth: 100, cellFilter: this.grantService.formatShareNumber()
                },
                {
                    field: "actualPerformanceFactor", displayName: "Actual Perf. Factor", enableColumnMenu: false, enableCellEdit: false, type: "number", minWidth: 100
                },
                {
                    field: "processedDate", displayName: "Date Processed (blank = not processed)", enableColumnMenu: false, cellFilter: "date: MM/dd/yyyy", filterCellFiltered: true, enableCellEdit: false, type: "date", cellClass: 'grid-align-center', minWidth: 150
                }
            ];
        }

        public saveDetailChanges(rowEntity: any) {
            this.uiAlertsService.clearAlerts();
            this.uiAlertsService.createSavingAlert();
            var asOfDate;
            this.grantService.grant.vestingSchedules.forEach((item: any) => {
                //get the latest asOfDate
                if (!asOfDate) {
                    asOfDate = item.vestingStart;
                } else if (asOfDate < item.vestingStart) {
                    asOfDate = item.vestingStart;
                }
            });
            var detail = {
                asOfDate: asOfDate,
                segmentNumber: this.grantService.grant.performanceAwardType === 'Banking' ? 1 : rowEntity.cycleNumber,
                datePerformanceFactorApplied: new Date(rowEntity.accountingEffectiveDate),
                vestDate: rowEntity.vestDate,
                id: this.grantService.grant.vestingScheduleId
            };
            var savePromise = this.grantService.updateVestingSchedPromise(detail, this.grantService.grant.vestingScheduleId);
            savePromise.then((result: any) => {
                if (result.successful) {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createSavedAlert();
                }
                this.$scope.$emit('finishUpdatingInGrantsIndependentTab', true);
            });
            savePromise.catch((err: any) => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(err);
                this.grantService.isInitialized.initialized = true;
            });
        }

        public onClickPerfCycleSegment(rowEntity: any) {
            this.uiAlertsService.clearAlerts();

            if (rowEntity && !rowEntity.accountingEffectiveDate) {
                return;
            }
            this.$confirm({
                    text:
                        'Accounting adjustments will occur on the date entered in Accounting Effective Date ' +
                            'field.  This date can only be edited after the vesting event has been processed, and ' +
                            'must be on or after the vesting date.\n\nIf performance was earned at less than ' +
                            '100 %, please adjust the Cancellation Effective Date on the cancellation record ' +
                    'when changing the Accounting Effective Date. Continue ?'
                },
                { size: 'sm modal-multiline' }).then(() => {
                var perfCycleSegment = window.angular.copy(rowEntity);
                var modalPromise = this.$uibModal.open({
                    templateUrl:
                        "/em/Areas/Administration/Angular/Grants/admin.grants.modal.performance.perfcyclesegments.html",
                    controller: "adminGrantsPerfCycleSegmentDetailsController",
                    controllerAs: 'ctrl',
                    size: 'sm',
                    resolve: {
                        perfCycleSegment: () => {
                            return perfCycleSegment;
                        }
                    }
                });
                modalPromise.result.then((perfCycleSegment: any) => {
                    this.grantService.isInitialized.initialized = false;
                    this.saveDetailChanges(perfCycleSegment);
                });
            });
        }
    }

    angular.module('admin.grants').controller('adminGrantsPerformanceController', AdminGrantsPerformanceController);
})();