(() => {
    class AdminGrantsHybridPerformanceCyclesController {

        private toggleAllText = "Collapse All";
        private vestingScheduleSection = { open: true };
        private additionalSegments;
        private vestSchedule;
        private perfRoundingRule: string;

        static readonly $inject = [
            "grantService",
            "$scope",
            "$state",
            "$localStorage",
            "$confirm",
            '$timeout',
        ];

        constructor(
            private readonly grantService: GrantService,
            private readonly $scope,
            private readonly $state,
            private readonly $localStorage,
            private readonly $confirm,
            private readonly $timeout,
        ) {
            if (!($localStorage.userProfileLocal.enabledHybridModel && this.grantService.grant.isHybridModel)) {
                this.$state.go("Profile");
            }
            if (this.grantService.grant.performanceCycleSegments) {
                if (!this.grantService.grant.performanceCycleSegmentsHybridCopy) {
                    this.grantService.grant.performanceCycleSegmentsHybridCopy = angular.copy(this.grantService.grant.performanceCycleSegments);
                    this.grantService.grant.performanceCycleSegmentsHybridCopy.forEach(value => {
                        value.vestDate = new Date(value.vestDate);
                        value.unit = this.translateLongTimeUnit(value.unit);
                        value.cycleBeginDate = new Date(value.cycleBeginDate);
                    });

                }
                this.grantService.grant.vestingStartDate = new Date(this.grantService.grant.vestingStartDate);

                this.setScopeWatcher();
            }
            let plan = this.grantService.awardOptions.plans.find(plan => plan.id === this.grantService.grant.planId);
            if (plan) {
                this.perfRoundingRule = plan.perfRoundingRule;
            }
            if (this.grantService.grant.vestingSchedules) {
                this.vestSchedule = this.grantService.grant.vestingSchedules[this.grantService.grant.vestingSchedules.length - 1];
                this.vestSchedule.vestingStart = new Date(this.vestSchedule.vestingStart);
            }
        }

        private setScopeWatcher() {
            this.$scope.$watch(
                () => this.grantService.grant.performanceCycleSegments,
                (value) => {
                    this.grantService.grant.vestingStartDate = new Date(this.grantService.grant.vestingStartDate);
                    value.forEach(cycle => {
                        cycle.vestDate = new Date(cycle.vestDate);
                        cycle.unit = this.translateLongTimeUnit(cycle.unit);
                        cycle.cycleBeginDate = new Date(cycle.cycleBeginDate);
                    });
                    if (!this.grantService.grant.performanceCycleSegmentsHybridCopy)
                        this.grantService.grant.performanceCycleSegmentsHybridCopy = angular.copy(this.grantService.grant.performanceCycleSegments);
                    this.recalculateMetricShares(1);
                }
            )
        }

        private getPerfCycle(cycleNumber) {
            return this.grantService.grant.performanceCycleSegmentsHybridCopy.find(x => x.cycleNumber === cycleNumber);
        }

        private getPrevVestDate(cycleNumber) {
            let prevVestDate = new Date(this.grantService.grant.vestingStartDate);
            let prevCycle = this.getPerfCycle(cycleNumber - 1);
            if (prevCycle) prevVestDate = new Date(prevCycle.vestDate);
            prevVestDate.setDate(prevVestDate.getDate() + 1);
            return prevVestDate
        }

        private reorderCyclesNumber() {
            for (let i = 0; i < this.grantService.grant.performanceCycleSegmentsHybridCopy.length; i++) {
                this.grantService.grant.performanceCycleSegmentsHybridCopy[i].cycleNumber = i + 1;
            }
        }

        private getCycleEndDate(cycleBeginDate: Date, unit: string, time: number) {
            var cycleEndDate = new Date(cycleBeginDate);
            switch (unit.toUpperCase()) {
                case 'DAY(S)':
                    cycleEndDate = new Date(cycleEndDate.setDate(cycleEndDate.getDate() + time));
                    break;
                case 'MONTH(S)':
                    cycleEndDate = new Date(cycleEndDate.setMonth(cycleEndDate.getMonth() + time));
                    break;
                case 'QUARTER(S)':
                    cycleEndDate = new Date(cycleEndDate.setMonth(cycleEndDate.getMonth() + time * 3));
                    break;
                case 'YEAR(S)':
                    cycleEndDate = new Date(cycleEndDate.setMonth(cycleEndDate.getMonth() + time * 12));
                    break;
            }

            if (cycleBeginDate.getDate() !== cycleEndDate.getDate() && unit.toUpperCase() !== 'DAY(S)') {
                cycleEndDate.setDate(0);
            }

            return cycleEndDate;
        }

        private prepareVestingSegments() {
            if (!this.vestSchedule) {
                this.vestSchedule = this.grantService.grant.vestingSchedules[this.grantService.grant.vestingSchedules.length - 1];
            }
            this.vestSchedule.vestingSegments = [];
            this.grantService.grant.performanceCycleSegmentsHybridCopy.forEach((value) => {
                var segment = {
                    cancelledShares: 0,
                    processed: false,
                    segmentNumber: value.cycleNumber,
                    shares: value.cycleTargetShares,
                    vestDate: new Date(value.vestDate),
                    vestFrequency: "Once at End",
                }
                this.vestSchedule.vestingSegments.push(segment);
            });
            this.grantService.grant.vestingSchedules[this.grantService.grant.vestingSchedules.length - 1] = this.vestSchedule;
        }

        private preparePerformanceCycles() {
            this.grantService.grant.performanceCycleSegmentsHybridCopy = [];
            this.vestSchedule.vestingSegments.forEach((value) => {
                var cycle = {
                    cycleNumber: value.segmentNumber,
                    cycleTargetShares: value.shares,
                    percentSharesGranted: Math.ceil(value.shares * 100 / this.grantService.grant.sharesGranted * 100) / 100,
                    percentOfSegmentShares: Math.ceil(value.shares * 100 / this.grantService.grant.sharesGranted * 100) / 100,
                    vestDate: new Date(value.vestDate),
                }
                this.grantService.grant.performanceCycleSegmentsHybridCopy.push(cycle);
            });
        }

        private recalculatePersent(cycleNumber) {
            var remainingPersent = 100;
            var cyclesBefore = this.grantService.grant.performanceCycleSegmentsHybridCopy.filter(cycle => cycle.cycleNumber < cycleNumber);
            var cyclesAfter = this.grantService.grant.performanceCycleSegmentsHybridCopy.filter(cycle => cycle.cycleNumber > cycleNumber);
            cyclesBefore.forEach(cycle => {
                remainingPersent -= cycle.percentSharesGranted;
            });
            remainingPersent = remainingPersent < 0 ? 0 : remainingPersent;
            var cycle = this.getPerfCycle(cycleNumber);
            if (cycle.percentSharesGranted > remainingPersent) {
                cycle.percentSharesGranted = Math.ceil(remainingPersent * 100) / 100;
                cycle.percentOfSegmentShares = cycle.percentSharesGranted
            }
            remainingPersent -= cycle.percentSharesGranted;
            cyclesAfter.forEach(c => {
                c.percentSharesGranted = Math.ceil(c.cycleTargetShares * 100 / this.grantService.grant.sharesGranted * 100) / 100;
                cycle.percentOfSegmentShares = cycle.percentSharesGranted
                if (c.percentSharesGranted > remainingPersent) {
                    c.percentSharesGranted = Math.ceil(remainingPersent * 100) / 100;
                    cycle.percentOfSegmentShares = cycle.percentSharesGranted
                    remainingPersent = 0;
                }
                else {
                    remainingPersent -= c.percentSharesGranted;
                }
            });
        }

        private recalculateMetricShares(cycleNumber) {
            var totalCycleShares = 0;
            var totalPercentShares = 0;
            var aggregateShares = 0;
            if (this.grantService.grant.performanceCycleSegmentsHybridCopy) {

                var cyclesBefore = this.grantService.grant.performanceCycleSegmentsHybridCopy.filter(cycle => cycle.cycleNumber < cycleNumber);
                cyclesBefore.forEach(cycle => {
                    totalCycleShares += cycle.cycleTargetShares;
                    totalPercentShares += cycle.percentSharesGranted;
                    aggregateShares = cycle.aggregateShares ?? totalCycleShares;
                });

                var cyclesAfter = this.grantService.grant.performanceCycleSegmentsHybridCopy.filter(cycle => cycle.cycleNumber >= cycleNumber);
                var lastCycleNumber = Math.max(...cyclesAfter.map(o => o.cycleNumber));
                cyclesAfter.forEach((cycle) => {
                    var totalMetricShares = 0;
                    var remainingShares = this.grantService.grant.sharesGranted - totalCycleShares;
                    if (cycle.cycleNumber === lastCycleNumber) {
                        totalPercentShares = totalPercentShares > 100 ? 100 : totalPercentShares;
                        cycle.percentSharesGranted = Math.ceil((100 - totalPercentShares) * 100) / 100;
                        cycle.percentOfSegmentShares = cycle.percentSharesGranted
                        cycle.cycleTargetShares = remainingShares;
                        totalPercentShares = 100;
                    }
                    totalPercentShares += cycle.percentSharesGranted;
                    totalPercentShares > 100 ? 100 : totalPercentShares;
                    cycle.cycleTargetShares = cycle.cycleTargetShares > remainingShares ? remainingShares : cycle.cycleTargetShares;

                    if (cycle.performanceMetricSegments && cycle.performanceMetricSegments.length > 0) {
                        var lastMetricNumber = Math.max(...cycle.performanceMetricSegments.map(o => o.metricNumber));
                        cycle.performanceMetricSegments.forEach((value) => {
                            if ((cycle.cycleNumber === lastCycleNumber || totalPercentShares === 100) && value.metricNumber === lastMetricNumber) {
                                value.metricTargetShares = this.grantService.grant.sharesGranted - totalCycleShares;
                                totalMetricShares += value.metricTargetShares;
                                aggregateShares += value.metricTargetShares;
                                totalCycleShares += value.metricTargetShares;
                                return;
                            }
                            var cycleShares = this.grantService.grant.sharesGranted * cycle.percentSharesGranted / 100;
                            aggregateShares += Number((cycleShares * value.percentOfCycleSegmentShares / 100).toFixed(6));
                            value.metricTargetShares = this.roundShares(aggregateShares - totalCycleShares, this.perfRoundingRule);
                            totalCycleShares += value.metricTargetShares;
                            totalMetricShares += value.metricTargetShares;
                        });
                    }
                    else {
                        aggregateShares += Number((this.grantService.grant.sharesGranted * cycle.percentSharesGranted / 100).toFixed(6));
                        var cycleShares = this.roundShares(Number(aggregateShares.toFixed(6)) - totalCycleShares, this.perfRoundingRule);
                        totalCycleShares += cycleShares;
                        totalMetricShares = cycleShares;
                    }
                    cycle.cycleTargetShares = totalMetricShares;
                    cycle.aggregateShares = aggregateShares;
                });
            }
        }

        public isDeleteVestingScheduleAvailable() {
            let isAvailable = false;
            if (this.grantService.grant.vestingSchedules && this.grantService.grant.performanceCycleSegmentsHybridCopy) {
                let isProcessedOrCancelled = this.grantService.grant.performanceCycleSegmentsHybridCopy.some((cycle) => {
                    if (cycle.performanceMetricSegments)
                        return cycle.datePerformanceFactorApplied || cycle.cycleSharesCancelled > 0 || cycle.performanceMetricSegments.some(metric => metric.processedDate)
                });
                isAvailable = this.grantService.grant.vestingSchedules.length > 1 && !isProcessedOrCancelled;
            }
            return isAvailable;
        }

        public isCycleChangeable(cycleNumber) {
            var cycle = this.getPerfCycle(cycleNumber);
            if (cycle && cycle.performanceMetricSegments) {
                let isMetricProcessed = cycle.performanceMetricSegments.some(metric => metric.processedDate);
                if (cycle.datePerformanceFactorApplied || cycle.cycleSharesCancelled > 0 || isMetricProcessed) {
                    return false;
                }
            }
            return true;
        }

        public isDeleteEnabled(cycleNumber) {
            var cyclesBefore = this.grantService.grant.performanceCycleSegmentsHybridCopy.filter(cycle => cycle.cycleNumber < cycleNumber && this.isCycleChangeable(cycle.cycleNumber));
            return cyclesBefore && cyclesBefore.length > 0;
        }

        public addCycles() {
            if (!this.additionalSegments)
                this.additionalSegments = 1;
            this.grantService.grant.vestingTemplateId = 0;
            for (let i = 0; i < this.additionalSegments; i++) {
                let newCycle = { cycleNumber: this.grantService.grant.performanceCycleSegmentsHybridCopy.length + 1, cycleTargetShares: 0, percentSharesGranted: 0, percentOfSegmentShares: 0, performanceMetricSegments: [] };
                if (this.grantService.grant.performanceCycleSegmentsHybridCopy.length === 0) {
                    newCycle.cycleTargetShares = this.grantService.grant.sharesGranted;
                    newCycle.percentSharesGranted = 100;
                    newCycle.percentOfSegmentShares = 100;
                }
                this.grantService.grant.performanceCycleSegmentsHybridCopy.push(newCycle);
            }
        }

        public deleteCycle(cycleNumber) {
            let index = this.grantService.grant.performanceCycleSegmentsHybridCopy.findIndex(x => x.cycleNumber === cycleNumber);
            this.grantService.grant.performanceCycleSegmentsHybridCopy.splice(index, 1);
            this.grantService.grant.vestingTemplateId = 0;
            let segment = this.grantService.grant.performanceCycleSegmentsHybridCopy.find(x => x.cycleNumber === cycleNumber + 1);
            if (segment) {
                segment.cycleBeginDate = this.getPrevVestDate(segment.cycleNumber - 1);
                segment.cycleEndDate = this.getCycleEndDate(segment.cycleBeginDate, segment.unit, segment.time);
                segment.cycleEndDate.setDate(segment.cycleEndDate.getDate() - 1);
                this.reorderCyclesNumber();
            }
            this.recalculateShares(1);
        }

        public deleteVestingSchedules() {
            this.$confirm({ text: 'Deleting the vesting schedule(s) cannot be reversed. Continue?' }, { size: 'sm' })
                .then(() => {
                    if (this.grantService.grant.vestingSchedules.length > 1) {
                        this.grantService.grant.vestingSchedules.pop();
                        this.vestSchedule = this.grantService.grant.vestingSchedules[this.grantService.grant.vestingSchedules.length - 1];
                        this.vestSchedule.vestingStart = new Date(this.vestSchedule.vestingStart);

                        this.preparePerformanceCycles();
                        this.recalculatePersentShares(1);
                        //
                        this.grantService.grant.performanceCycleSegmentsHybridCopy.forEach((value) => { value.performanceScheduleId = null });
                    }
                });
        }
        public changedVestDate(cycleNumber) {
            this.$timeout(() => {
                var cycle = this.getPerfCycle(cycleNumber);
                if (cycle && cycle.vestDate) {
                    this.grantService.grant.vestingTemplateId = 0;
                    cycle.cycleBeginDate = this.getPrevVestDate(cycleNumber);
                    cycle.cycleEndDate = new Date(cycle.vestDate);
                    var nextCycle = this.getPerfCycle(cycleNumber + 1);
                    if (nextCycle) {
                        nextCycle.cycleBeginDate = new Date(cycle.vestDate);
                        nextCycle.cycleBeginDate.setDate(nextCycle.cycleBeginDate.getDate() + 1);
                        nextCycle.cycleEndDate = this.getCycleEndDate(nextCycle.cycleBeginDate, nextCycle.unit, nextCycle.time);
                        nextCycle.cycleEndDate.setDate(nextCycle.cycleEndDate.getDate() - 1);
                    }
                    this.prepareVestingSegments();
                }
            });
        }

        public recalculatePersentShares(cycleNumber) {
            var cycle = this.getPerfCycle(cycleNumber);
            if (cycle.cycleTargetShares < 0)
                cycle.cycleTargetShares = -cycle.cycleTargetShares;
            cycle.percentSharesGranted = Math.ceil(cycle.cycleTargetShares * 100 / this.grantService.grant.sharesGranted * 100) / 100;
            cycle.percentOfSegmentShares = cycle.percentSharesGranted;
            this.recalculatePersent(cycleNumber);
            this.recalculateMetricShares(cycleNumber);
            this.prepareVestingSegments();
        }

        public recalculateShares(cycleNumber) {
            var cycle = this.getPerfCycle(cycleNumber);
            if (cycle && cycle.percentSharesGranted < 0) {
                cycle.percentSharesGranted = -cycle.percentSharesGranted;
                cycle.percentOfSegmentShares = cycle.percentSharesGranted;
            }
            this.recalculatePersent(cycleNumber);
            this.recalculateMetricShares(cycleNumber);
            this.prepareVestingSegments();
        }


        public filterForPerformanceSchedules(segment: any) {
            return (cycle) => {
                if (!this.grantService.grant.planId) {
                    return true;
                }

                var performanceScheduleId = this.grantService.grant.performanceScheduleId;
                const schedules = this.grantService.awardOptions.performanceSchedules.find(x => x.parentPerformanceSchedule === cycle.id);
               
                if (schedules && performanceScheduleId === schedules.id ) {
                    return true;
                }

                if (cycle.applyToHybridModel) {
                    let cycleEndDate = new Date(segment.cycleBeginDate);
                    cycleEndDate.setDate(cycleEndDate.getDate() - 1);
                    for (var i = 0; i < cycle.performanceCycleSegments.length; i++) {
                        cycleEndDate = this.getCycleEndDate(cycleEndDate, cycle.performanceCycleSegments[i].unit, cycle.performanceCycleSegments[i].time);
                    }
                    if (cycleEndDate && segment.vestDate) {
                        return ((cycleEndDate.getTime() - segment.vestDate.getTime()) <= 0) && (Object.keys(cycle.stockOptionPlans).indexOf(this.grantService.grant.planId.toString()) > -1) && (cycle.terminationAndAccelaration === false);

                    }


                }
                return false;
            }
        }

        public onPerformanceScheduleChange(segment: any) {

            segment.performanceMetricSegments = [];
            segment.cycleScheduleName = "";
            segment.percentOfSegmentShares = 100;

            let perfSchedule = this.grantService.awardOptions.performanceSchedules.find(x => x.id == segment.performanceScheduleId);
            if (perfSchedule) {
                var totalCycleShares = 0;
                var aggregateShares = 0;
                segment.cycleBeginDate = this.getPrevVestDate(segment.cycleNumber);
                var prevCycleEndDate = segment.cycleBeginDate;

                for (var i = 0; i < perfSchedule.performanceCycleSegments.length; i++) {
                    var totalMetricShares = 0;
                    segment.time = perfSchedule.performanceCycleSegments[i].time;
                    segment.unit = perfSchedule.performanceCycleSegments[i].unit;
                    segment.cycleEndDate = this.getCycleEndDate(segment.cycleBeginDate, segment.unit, segment.time);
                    if (segment.cycleNumber != 1) segment.cycleEndDate.setDate(segment.cycleEndDate.getDate() - 1);
                    prevCycleEndDate = segment.cycleEndDate;

                    perfSchedule.performanceCycleSegments[i].performanceMetricSegments.forEach((value) => {

                        let performanceMetricSegment = {} as any;

                        performanceMetricSegment.minimumPerformanceFactor = value.minimumPerformanceFactor;
                        performanceMetricSegment.maximumPerformanceFactor = value.maximumPerformanceFactor;
                        performanceMetricSegment.percentOfCycleSegmentShares = value.percentOfCycleSegmentShares;
                        performanceMetricSegment.metricNumber = value.metricNumber;
                        performanceMetricSegment.performanceScheduleId = perfSchedule.id;
                        performanceMetricSegment.performanceTreatmentType = value.performanceTreatmentType;
                        performanceMetricSegment.metricName = value.metricName;
                        performanceMetricSegment.cycleNumber = perfSchedule.performanceCycleSegments[i].cycleNumber;
                        performanceMetricSegment.percentOfSegmentShares = perfSchedule.performanceCycleSegments[i].percentSharesGranted;
                        performanceMetricSegment.cycleEndDate = segment.cycleEndDate;

                        var metricShares = segment.cycleTargetShares * perfSchedule.performanceCycleSegments[i].percentSharesGranted / 100 * value.percentOfCycleSegmentShares / 100;
                        aggregateShares += metricShares;
                        performanceMetricSegment.metricTargetShares = this.roundShares(aggregateShares - totalCycleShares, this.perfRoundingRule);
                        totalCycleShares += performanceMetricSegment.metricTargetShares;
                        totalMetricShares += performanceMetricSegment.metricTargetShares;

                        segment.performanceMetricSegments.push(performanceMetricSegment);
                    });
                    segment.performanceMetricSegments.forEach((value) => {
                        value.cycleShares = totalMetricShares;
                    });
                }
                this.prepareVestingSegments();
            }
        }

        public roundShares(shares: number, roundingRule: string) {
            switch (roundingRule) {
                case 'UP':
                case 'CEIL':
                    shares = Math.ceil(shares);
                    break;
                case 'FIVE4':
                    shares = Math.round(shares);
                    break;
                default:
                    shares = Math.floor(shares);
                    break;
            }

            return shares;
        }

        public translateLongTimeUnit(code: string) {
            switch (code) {
                case 'D':
                    code = "DAY(S)";
                    break;
                case 'M':
                    code = "MONTH(S)";
                    break;
                case 'Q':
                    code = "QUARTER(S)";
                    break;
                case 'Y':
                    code = "YEAR(S)"
                    break;
            }

            return code;
        }

        public toggleAll = function () {
            if (this.toggleAllText === "Collapse All") {
                this.vestingScheduleSection.open = false;
                this.toggleAllText = "Expand All";
            } else {
                this.vestingScheduleSection.open = true;
                this.toggleAllText = "Collapse All";
            }
        }
    }
    angular.module('admin.grants').controller('adminGrantsHybridPerformanceCyclesController', AdminGrantsHybridPerformanceCyclesController);
})();