(() => {
    class AdminGrantsPerformanceCyclesController {

        static readonly $inject = [
            "grantService",
            "grantValidationService",
            "$scope",
            "$state",
            "validationService",
        ];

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
            this.prepareCycles();
        }

        public prepareCycles() {
            if (this.grantService.grant.performanceCycleSegments === undefined || this.grantService.grant.performanceCycleSegments.length < 1) {
                this.grantService.grant.performanceCycleSegments = [];

                let vestingTemplate = this.grantService.awardOptions.vestingTemplates.find(x => x.id == this.grantService.grant.vestingTemplateId);
                if (vestingTemplate !== null && vestingTemplate !== undefined) {
                    let vestingSegments = vestingTemplate.vestingTemplateSegments;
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
                        let vestingPercent = value.vestingPercent / segments;

                        for (var i = 0; i < segments; i++) {
                            let cycleSegment = {} as any;
                            cycleSegment.cycleNumber = prevSegmentNumber + i + 1;
                            cycleSegment.percentSharesGranted = vestingPercent;

                            if (value.vestFrequency === 'Once at End') {
                                if (value.periodicUnitType === 'days') {
                                    cycleSegment.cycleEndDate = vestDate.setDate(vestDate.getDate() + value.periodicUnits);
                                    cycleSegment.time = value.periodicUnits;
                                    cycleSegment.unit = 'DAY(S)'; 
                                }
                                else {
                                    cycleSegment.cycleEndDate = vestDate.setMonth(vestDate.getMonth() + value.periodicUnits * months);
                                    cycleSegment.time = value.periodicUnits * months;
                                    cycleSegment.unit = 'MONTH(S)';
                                }

                            }
                            else {
                                if (value.periodicUnitType === 'days') {
                                    cycleSegment.cycleEndDate = vestDate.setDate(vestDate.getDate() + 1);
                                    cycleSegment.time = 1;
                                    cycleSegment.unit = 'DAY(S)'; 
                                }
                                else {
                                    cycleSegment.cycleEndDate = vestDate.setMonth(vestDate.getMonth() + months);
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
                performanceMetricSegment.metricName = 'Hybrid';          

                value.performanceMetricSegments = [];
                value.performanceMetricSegments.push(performanceMetricSegment);
            });
        }

        public getPerformanceCycleSegments() {
            return this.grantService.grant.performanceCycleSegments;
        }

        public filterForSelectedPlan() {
            return (cycle) => {
                if (!this.grantService.grant.planId) {
                    return true;
                }
                return Object.keys(cycle.stockOptionPlans).indexOf(this.grantService.grant.planId.toString()) > -1;
            }
        }

        public onPerformanceScheduleChange(segment: any) {

            segment.performanceMetricSegments = [];
            segment.cycleScheduleName = "";

            if (!segment.performanceScheduleId) {
                this.addNewCycle(0, segment.cycleNumber);
                return;
            }

            let perfSchedule = this.grantService.awardOptions.performanceSchedules.find(x => x.id == segment.performanceScheduleId);           

            perfSchedule.performanceCycleSegments[0].performanceMetricSegments.forEach((value) => {
                let performanceMetricSegment = {} as any;

                performanceMetricSegment.minimumPerformanceFactor = value.minimumPerformanceFactor;
                performanceMetricSegment.maximumPerformanceFactor = value.maximumPerformanceFactor;
                performanceMetricSegment.percentOfCycleSegmentShares = value.percentOfCycleSegmentShares;
                performanceMetricSegment.metricNumber = value.metricNumber;
                performanceMetricSegment.performanceScheduleId = perfSchedule.id;
                performanceMetricSegment.performanceTreatmentType = value.performanceTreatmentType;       
                performanceMetricSegment.metricName = value.metricName;       

                segment.performanceMetricSegments.push(performanceMetricSegment);
            });
        }

        public addNewCycle(metricNumber: number, segmentNumber: number) {
            let performanceMetricSegment = {} as any;

            performanceMetricSegment.minimumPerformanceFactor = 0;
            performanceMetricSegment.maximumPerformanceFactor = 100;
            performanceMetricSegment.percentOfCycleSegmentShares = 100;
            performanceMetricSegment.metricNumber = metricNumber + 1;
            performanceMetricSegment.metricName = 'Hybrid';      

            this.grantService.grant.performanceCycleSegments[segmentNumber - 1].performanceMetricSegments.push(performanceMetricSegment);
            this.grantService.grant.performanceCycleSegments[segmentNumber - 1].performanceScheduleId = null;
        }

        public deleteCycle(metricNumber: number, segmentNumber: number) {
            const index = this.grantService.grant.performanceCycleSegments[segmentNumber - 1].performanceMetricSegments.findIndex(value => value.metricNumber == metricNumber);
            if (index > -1) {
                this.grantService.grant.performanceCycleSegments[segmentNumber - 1].performanceMetricSegments.splice(index, 1);
                this.grantService.grant.performanceCycleSegments[segmentNumber - 1].performanceScheduleId = null;
                for (var i = index; i < this.grantService.grant.performanceCycleSegments[segmentNumber - 1].performanceMetricSegments.length; i++) {
                    this.grantService.grant.performanceCycleSegments[segmentNumber - 1].performanceMetricSegments[i].metricNumber = i + 1;
                }
            }
        }
    }

    angular.module('admin.grants').controller('adminGrantsPerformanceCyclesController', AdminGrantsPerformanceCyclesController);
})();