(() => {
    class AdminGrantsPerformanceCyclesController {

        static readonly $inject = [
            "grantService",
            "grantValidationService",
            "$scope",
            "$state",
            "validationService",
        ];

        private vestingTemplate: any;
        private roundingRule: string;

        constructor(
            public readonly grantService: GrantService, // used in html template!
            private readonly valSvc: GrantValidationService,
            private readonly $scope,
            private readonly $state,
            private readonly validationService: ValidationService,
        ) {
            if (!this.grantService.grant.isHybridModel) {
                this.$state.go("Grantees");
            }
            // validation
            this.$scope.$watch('performanceCyclesForm.$valid', (value) => {

                if (angular.isDefined(value)) {
                    this.valSvc.validationContext.performanceCyclesForm = value;

                    //Force the field validation
                    if (this.valSvc.validationContext.persistTabErrors) {
                        validationService.setFormDirty($scope.performanceCyclesForm);
                    }
                }
            });

            this.$scope.$on("manualValidation", () => {
                validationService.setFormDirty($scope.performanceCyclesForm);
            });

            this.roundingRule = this.grantService.awardOptions.plans.find(plan => plan.id === this.grantService.grant.planId).perfRoundingRule;

            this.prepareCycles();
        }

        public prepareCycles() {
            if (this.grantService.grant.performanceCycleSegments === undefined || this.grantService.grant.performanceCycleSegments.length < 1) {
                this.grantService.grant.performanceCycleSegments = [];

                this.vestingTemplate = this.grantService.awardOptions.vestingTemplates.find(x => x.id == this.grantService.grant.vestingTemplateId);
                if (this.vestingTemplate !== null && this.vestingTemplate !== undefined) {
                    let vestingSegments = this.vestingTemplate.vestingTemplateSegments;
                    let vestDate = new Date(this.grantService.grant.vestingStartDate);
                    vestingSegments.forEach((value) => {
                        let prevSegmentNumber = this.grantService.grant.performanceCycleSegments.length;
                        let months = 0;
                        switch (value.periodicUnitType) {
                            case 'years': {
                                months = 12;
                                break;
                            }
                            case 'quarters': {
                                months = 3;
                                break;
                            }
                            case 'months': {
                                months = 1;
                                break;
                            }
                        }
                        let segments = value.vestFrequency === 'Once at End' ? 1 : value.periodicUnits;
                        let vestingPercent = (value.vestingPercent / segments).toFixed(2);
                        let lastVestingPercent = (100 - Number(vestingPercent) * (segments - 1)).toFixed(2);

                        for (var i = 0; i < segments; i++) {
                            let cycleSegment = {} as any;
                            cycleSegment.cycleNumber = 1;
                            cycleSegment.segmentNumber = prevSegmentNumber + i + 1;
                            cycleSegment.percentSharesGranted = i!=0 && i == segments - 1 ? lastVestingPercent : vestingPercent;
                            cycleSegment.vestingPercent = i != 0 && i == segments - 1 ? lastVestingPercent : vestingPercent;;
                            cycleSegment.percentSegmentGranted = 100;
                            cycleSegment.cycleBeginDate = new Date(vestDate);

                            if (value.vestFrequency === 'Once at End') {
                                if (value.periodicUnitType === 'days') {
                                    cycleSegment.vestDate = new Date(vestDate.setDate(vestDate.getDate() + value.periodicUnits));
                                    cycleSegment.time = value.periodicUnits;
                                    cycleSegment.unit = 'DAY(S)';
                                }
                                else {
                                    cycleSegment.vestDate = new Date(vestDate.setMonth(vestDate.getMonth() + value.periodicUnits * months));
                                    cycleSegment.time = value.periodicUnits * months;
                                    cycleSegment.unit = 'MONTH(S)';
                                }

                            }
                            else {
                                if (value.periodicUnitType === 'days') {
                                    cycleSegment.vestDate = new Date(vestDate.setDate(vestDate.getDate() + 1));
                                    cycleSegment.time = 1;
                                    cycleSegment.unit = 'DAY(S)';
                                }
                                else {
                                    cycleSegment.vestDate = new Date(vestDate.setMonth(vestDate.getMonth() + months));
                                    cycleSegment.time = months;
                                    cycleSegment.unit = 'MONTH(S)';
                                }
                            }

                            this.grantService.grant.performanceCycleSegments.push(cycleSegment);
                        }
                    });

                    this.preparePerf();
                }
            }
        }

        public preparePerf() {

            this.grantService.grant.performanceCycleSegments.forEach((value) => {
                let performanceMetricSegment = {} as any;

                performanceMetricSegment.minimumPerformanceFactor = 0;
                performanceMetricSegment.maximumPerformanceFactor = 100;
                performanceMetricSegment.percentOfCycleSegmentShares = 100;
                performanceMetricSegment.metricNumber = 1;
                performanceMetricSegment.cycleNumber = value.cycleNumber;
                performanceMetricSegment.metricName = 'Hybrid';

                value.performanceMetricSegments = [];
                value.performanceMetricSegments.push(performanceMetricSegment);
            });
        }

        public getPerformanceCycleSegments() {
            return this.grantService.grant.performanceCycleSegments.filter((value, index, self) => self.map(x => x.segmentNumber).indexOf(value.segmentNumber) == index);
        }

        public getPerformanceMetricSegments(segmentNumber: number) {
            return this.grantService.grant.performanceCycleSegments.filter((value) => value.segmentNumber === segmentNumber).map(x => x.performanceMetricSegments).reduce((accumulator, value) => accumulator.concat(value), []);
        }

        public isLastMetricInCycle(segmentNumber: number, cycleNumber: number, metricNumber: number) {
            return this.grantService.grant.performanceCycleSegments.find(segment => segment.segmentNumber === segmentNumber &&
                segment.performanceMetricSegments.find(metric => metric.cycleNumber === cycleNumber)).performanceMetricSegments.length == metricNumber;
        }

        public filterForPerformanceSchedules(segment:any) {
            return (cycle) => {
                if (!this.grantService.grant.planId) {
                    return true;
                }
                var cycleEndDate = new Date(segment.cycleBeginDate);
                for (var i = 0; i < cycle.performanceCycleSegments.length; i++) {
                    cycleEndDate = this.getCycleEndDate(cycleEndDate, cycle.performanceCycleSegments[i].unit, cycle.performanceCycleSegments[i].time);
                }
                return ((cycleEndDate.getTime() - segment.vestDate.getTime()) <= 0) && (Object.keys(cycle.stockOptionPlans).indexOf(this.grantService.grant.planId.toString()) > -1);
            }
            
        }

        public onPerformanceScheduleChange(segment: any) {

            segment.performanceMetricSegments = [];
            segment.cycleScheduleName = "";
            segment.percentOfSegmentShares = 100;
            this.grantService.grant.performanceCycleSegments = this.grantService.grant.performanceCycleSegments.filter(x => !(x.isCopy && x.vestDate.getTime() === segment.vestDate.getTime()));

            if (!segment.performanceScheduleId) {
                this.addNewMetric(segment.segmentNumber, 1, 0);
                return;
            }

            let perfSchedule = this.grantService.awardOptions.performanceSchedules.find(x => x.id == segment.performanceScheduleId);

            var totalCycleShares = 0;
            var aggregateShares = 0;
            var prevCycleEndDate = segment.cycleBeginDate;

            for (var i = 0; i < perfSchedule.performanceCycleSegments.length; i++) {
                var totalMetricShares = 0;
                if (i === 0) {
                    segment.percentSharesGranted = segment.vestingPercent * perfSchedule.performanceCycleSegments[i].percentSharesGranted / 100;
                    segment.time = perfSchedule.performanceCycleSegments[i].time;
                    segment.unit = perfSchedule.performanceCycleSegments[i].unit;
                    segment.cycleEndDate = this.getCycleEndDate(segment.cycleBeginDate, segment.unit, segment.time);
                    prevCycleEndDate = segment.cycleEndDate;
                    /*
                    if (segment.segmentNumber > 1) {
                        var data = this.grantService.grant.performanceCycleSegments.filter(x => x.segmentNumber == segment.segmentNumber - 1);
                        var newTime = Math.floor((segment.cycleEndDate - data[data.length - 1].cycleEndDate.getTime()) / (24 * 60 * 60 * 1000));
                        segment.time = newTime;
                        segment.unit = 'Day(s)';
                    }*/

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

                        var metricShares = this.grantService.grant.sharesGranted * segment.vestingPercent / 100 * perfSchedule.performanceCycleSegments[i].percentSharesGranted / 100 * value.percentOfCycleSegmentShares / 100;
                        aggregateShares += metricShares;
                        performanceMetricSegment.metricShares = this.roundMetric(aggregateShares - totalCycleShares);
                        totalCycleShares += performanceMetricSegment.metricShares;
                        totalMetricShares += performanceMetricSegment.metricShares;

                        segment.performanceMetricSegments.push(performanceMetricSegment);
                    });
                    segment.performanceMetricSegments.forEach((value) => {
                        value.cycleShares = totalMetricShares;
                    });
                }
                else {
                    var newSegment = angular.copy(segment);
                    newSegment.percentSharesGranted = newSegment.vestingPercent * perfSchedule.performanceCycleSegments[i].percentSharesGranted / 100;
                    newSegment.time = perfSchedule.performanceCycleSegments[i].time;
                    newSegment.unit = perfSchedule.performanceCycleSegments[i].unit;
                    newSegment.cycleEndDate = this.getCycleEndDate(prevCycleEndDate, newSegment.unit, perfSchedule.performanceCycleSegments[i].time);
                    newSegment.performanceMetricSegments.forEach((value) => {
                        value.cycleNumber = perfSchedule.performanceCycleSegments[i].cycleNumber;
                        value.percentOfSegmentShares = perfSchedule.performanceCycleSegments[i].percentSharesGranted;
                        value.cycleEndDate = newSegment.cycleEndDate;
                        value.performanceTreatmentType = perfSchedule.performanceCycleSegments[i].performanceMetricSegments[0].performanceTreatmentType;

                        var metricShares = this.grantService.grant.sharesGranted * segment.vestingPercent / 100 * perfSchedule.performanceCycleSegments[i].percentSharesGranted / 100 * value.percentOfCycleSegmentShares / 100;
                        aggregateShares += metricShares;
                        value.metricShares = this.roundMetric(aggregateShares - totalCycleShares);
                        totalCycleShares += value.metricShares;
                        totalMetricShares += value.metricShares;
                    });
                    newSegment.performanceMetricSegments.forEach((value) => {
                        value.cycleShares = totalMetricShares;
                    });
                    newSegment.percentSegmentGranted = perfSchedule.performanceCycleSegments[i].percentSharesGranted;
                    newSegment.isCopy = true;
                    this.grantService.grant.performanceCycleSegments.push(newSegment);
                }
            }

            //Need calculate shares, use perfRoundingRule
            this.grantService.grant.performanceCycleSegments = this.grantService.grant.performanceCycleSegments.sort(function (a, b) {
                return a.cycleEndDate.getTime() - b.cycleEndDate.getTime();
            });
            for (var i = 0; i < this.grantService.grant.performanceCycleSegments.length; i++) {
                this.grantService.grant.performanceCycleSegments[i].cycleNumber = i + 1;
            }
        }

        public roundMetric(metricShares: number) {
            switch (this.roundingRule) {
                case 'UP':
                case 'CEIL':
                    metricShares = Math.ceil(metricShares);
                    break;
                case 'FIVE4':
                    metricShares = Math.round(metricShares);
                    break;
                default:
                    metricShares = Math.floor(metricShares);
                    break;
            }

            return metricShares;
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
                    cycleEndDate = new Date(cycleEndDate.setMonth(cycleEndDate.getMonth() + time*3));
                    break;
                case 'YEAR(S)':
                    cycleEndDate = new Date(cycleEndDate.setMonth(cycleEndDate.getMonth() + time * 12));
                    break;
            }
            return cycleEndDate;
        }

        public addNewCycle(segment: any, cycleNumber: number) {
            var newSegment = angular.copy(segment);
            newSegment.performanceMetricSegments = [];
            newSegment.isCopy = true;

            let performanceMetricSegment = {} as any;

            performanceMetricSegment.minimumPerformanceFactor = 0;
            performanceMetricSegment.maximumPerformanceFactor = 150;
            performanceMetricSegment.percentOfCycleSegmentShares = 100;
            performanceMetricSegment.metricNumber = 1;
            performanceMetricSegment.cycleNumber = cycleNumber + 1;
            performanceMetricSegment.metricName = 'Hybrid';

            newSegment.performanceMetricSegments.push(performanceMetricSegment);
            this.grantService.grant.performanceCycleSegments.push(newSegment);
            this.grantService.grant.performanceCycleSegments = this.grantService.grant.performanceCycleSegments.sort(function (a, b) {
                return a.cycleEndDate.getTime() - b.cycleEndDate.getTime();
            });

            var cycleLength = this.grantService.grant.performanceCycleSegments.length;
            //var sumSegmentPercent = 0;

            for (var i = 1; i <= cycleLength; i++) {
                this.grantService.grant.performanceCycleSegments[i - 1].cycleNumber = i;
                /*if (i == cycleLength) {
                    this.grantService.grant.performanceCycleSegments[i - 1].percentOfSegmentShares = 100 - sumSegmentPercent;
                }
                else {
                    this.grantService.grant.performanceCycleSegments[i - 1].percentOfSegmentShares = (100 / cycleLength).toFixed(2);
                    sumSegmentPercent += this.grantService.grant.performanceCycleSegments[i].percentOfSegmentShares;
                }
                this.grantService.grant.performanceCycleSegments[i - 1].performanceMetricSegments.forEach((value) => {
                    value.percentOfSegmentShares = this.grantService.grant.performanceCycleSegments[i - 1].percentOfSegmentShares;
                });*/
            }
        }

        public percentOfSegmentSharesChange(segmentNumber: number, cycleNumber: number, percentOfSegmentShares: number) {
            var segment = this.grantService.grant.performanceCycleSegments.find(segment => segment.segmentNumber === segmentNumber &&
                segment.performanceMetricSegments.find(metric => metric.cycleNumber === cycleNumber));
            segment.percentOfSegmentShares = percentOfSegmentShares;
            segment.performanceMetricSegments.forEach(metric => { metric.percentOfSegmentShares = percentOfSegmentShares });
        }

        public addNewMetric(segmentNumber: number, cycleNumber: number, metricNumber: number) {
            let performanceMetricSegment = {} as any;

            performanceMetricSegment.minimumPerformanceFactor = 0;
            performanceMetricSegment.maximumPerformanceFactor = 150;
            performanceMetricSegment.percentOfCycleSegmentShares = 100;
            performanceMetricSegment.metricNumber = metricNumber + 1;
            performanceMetricSegment.cycleNumber = cycleNumber;
            performanceMetricSegment.metricName = 'Hybrid';

            var segment = this.grantService.grant.performanceCycleSegments.find(segment => segment.segmentNumber === segmentNumber &&
                segment.performanceMetricSegments.find(metric => metric.cycleNumber === cycleNumber));
            if (!segment || metricNumber == 0) {
                segment = this.grantService.grant.performanceCycleSegments.find(segment => segment.segmentNumber === segmentNumber);
            }
            performanceMetricSegment.percentOfSegmentShares = segment.percentOfSegmentShares;
            segment.performanceMetricSegments.push(performanceMetricSegment);
            segment.performanceMetricSegments = segment.performanceMetricSegments.sort(function (a, b) {
                return a.cycleNumber - b.cycleNumber || a.metricNumber - b.metricNumber;
            });
        }

        public deleteCycle(segmentNumber: number, cycleNumber: number, metricNumber: number) {
            const segmentIndex = this.grantService.grant.performanceCycleSegments.findIndex(segment => segment.segmentNumber === segmentNumber &&
                segment.performanceMetricSegments.find(metric => metric.cycleNumber === cycleNumber && metric.metricNumber === metricNumber));
            var segment = this.grantService.grant.performanceCycleSegments[segmentIndex];
            const index = segment.performanceMetricSegments.findIndex(metric => metric.cycleNumber === cycleNumber && metric.metricNumber === metricNumber);
            if (index > -1) {
                if (segment.performanceMetricSegments.length === 1) {
                    var segments = this.grantService.grant.performanceCycleSegments;
                    segments.splice(segmentIndex, 1);

                    for (let i = segmentIndex; i < segments.length; i++) {
                        segments[i].cycleNumber = i + 1;
                    }
                    segments = this.grantService.grant.performanceCycleSegments.filter(cycle => cycle.segmentNumber === segmentNumber);
                    for (let i = 0; i < segments.length; i++) {
                        segments[i].performanceMetricSegments.forEach(metric => {
                            metric.cycleNumber = i + 1;
                        });
                    }
                }
                else {
                    segment.performanceMetricSegments.splice(index, 1);

                    for (let i = index; i < segment.performanceMetricSegments.length; i++) {
                        segment.performanceMetricSegments[i].metricNumber = i + 1;
                    }
                }
            }
        }
    }

    angular.module('admin.grants').controller('adminGrantsPerformanceCyclesController', AdminGrantsPerformanceCyclesController);
})();