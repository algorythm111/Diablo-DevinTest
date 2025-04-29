(function () {
    angular.module("admin.grants").controller("adminGrantsCancelReplaceModificationController", ctrlFn);

    ctrlFn.$inject = ["grantService", "$scope", "validationService", "modalAlertService", "$uibModalInstance", "uiAlertsService", "$timeout", "$confirm"];

    function ctrlFn(grantService: GrantService, $scope, validationService, modalAlertService, $uibModalInstance, uiAlertsService, $timeout, $confirm) {

        modalAlertService.clearAlerts();

        const vm = this;
        vm.aNewGrantCreated = false;
        vm.isPerformanceCycleDisabled = true;
        vm.grantSvc = grantService;
        vm.loadingMarketPrice = false;
        vm.valSvc = validationService;
        vm.alertsService = modalAlertService;
        vm.validationContext = {};
        vm.newGrant = createDefaultGrant();
        vm.validationContext.createReplaceForm = true;
        vm.vestingTemplate = null;
        vm.perfRoundingRule = "";
        vm.vestRoundingRule = "";
        vm.employeeAwardAccountingMethods = ["Fixed", "Variable"];
        vm.filteredPerformanceAwardTypes = vm.grantSvc.awardOptions.performanceAwardTypes;


        vm.useMulticurrencyLayout = () => {
            // Per requirements, the multicurrency layout is applicable for ISO/NQSO/PNQ, 
            // that is StockOptions excluding SSAR and CSAR.
            return ["ISO", "NQSO", "PNQ"].indexOf(vm.newGrant.awardType) >= 0
                && vm.grantSvc.isMultiCurrencyEnabled;
        }

        if (vm.grantSvc.isMultiCurrencyEnabled) {
            vm.grantPriceInput = {} as admin.grants.CurrencyInput;
            vm.grantPriceInput.currency = vm.grantSvc.$localStorage.userProfileLocal.companyCurrencySettings.currencies[0].isoSymbol;
            vm.newGrant.grantPriceInput = vm.grantPriceInput;
            vm.newGrant.stockExchangeCurrency = vm.grantSvc.grant.stockExchangeCurrency;
        }

        vm.isPIULast = false;

        // IRC 422 validation flag for new ISO
        vm.isIRC422Validated = false;

        vm.validationContext.isValid = function () {
            return vm.validationContext.createReplaceForm;
        }

        vm.grantTypeUpdate = () => {
            if (vm.newGrant.awardType === 'PIU') {
                vm.grantSvc.awardOptions.crmPlans = vm.grantSvc.awardOptions.basePlans.filter(plan => plan.enablePiu == 'Y');
                vm.isPIULast = true;
                vm.filteredPerformanceAwardTypes = vm.grantSvc.awardOptions.performanceAwardTypes.filter((item: any) => item !== "Hybrid");
            }
            else if (vm.isPIULast) {
                vm.grantSvc.awardOptions.crmPlans = vm.grantSvc.awardOptions.basePlans;
                vm.isPIULast = false;
                vm.filteredPerformanceAwardTypes = [...vm.grantSvc.awardOptions.performanceAwardTypes]
            }
            else {
                vm.filteredPerformanceAwardTypes = [...vm.grantSvc.awardOptions.performanceAwardTypes];
            }
            vm.newGrant.newGrantUseBankingModel = null;
            vm.newGrant.employeeAwardAccountingMethod = "Fixed";
            vm.newGrant.performanceScheduleId = null;
            vm.newGrant.vestingTemplateId = null;
            vm.newGrant.isHybridModel = false;
            vm.newGrant.performanceAwardType = "Multiplier";
            vm.updateGrantPrice();
        }

        vm.getPrice = () => {
            const planField = $scope.createReplaceForm.plan;
            const grantDateField = $scope.createReplaceForm.grantDate;
            if (planField.$valid && grantDateField.$valid) {

                vm.loadingMarketPrice = true;
                const marketPricePromise = grantService
                    .getMarketPrice(vm.newGrant.grantDate, vm.newGrant.planId, vm.newGrant.awardType);
                marketPricePromise.then(function (result) {
                    if (vm.newGrant.awardType === "PIU") {
                        vm.newGrant.marketPriceAtAward = result.value;
                    } else {
                        vm.newGrant.grantPrice = result.value;
                    }
                });
                marketPricePromise.finally(function () {
                    vm.loadingMarketPrice = false;
                    vm.calculateExchangeRate();
                });
            } else {
                validationService.setFieldDirty(planField);
                validationService.setFieldDirty(grantDateField);
            }
        }

        vm.persistAward = (shouldExitAfterSave: boolean): void => {
            vm.alertsService.clearAlerts();
            let alert: IAlert;

            const isValid = vm.validationContext.isValid();
            if (!isValid) {
                alert = {
                    type: "danger",
                    message: "There are missing fields required for save. See fields indicated below."
                }
                vm.alertsService.addNewAlert(alert);

                $scope.$broadcast("manualValidation", true);
                return;
            }

            if (vm.grantSvc.grant.shareBalance == 0) {
                alert = {
                    type: "danger",
                    message: "Shares outstanding must be more than 0."
                }
                vm.alertsService.addNewAlert(alert);
                return;
            }
            if (vm.newGrant.awardType === "PIU" && !vm.enablePiu) {
                alert = {
                    type: "danger",
                    message: "The selected plan prohibits PIUs. In order to select PIU as the grant type, select a plan that allows PIUs."
                }
                vm.alertsService.addNewAlert(alert);
                return;
            }
            else if (vm.newGrant.awardType === "PIU" && !vm.piuPlanDistributionMethod) {
                alert = {
                    type: "danger",
                    message: "PIU Settings must be completed for the selected Stock Incentive Plan (Plan Settings) before a PIU grant can be issued from the plan"
                }
                vm.alertsService.addNewAlert(alert);
                return;
            }
            alert = {
                type: "info",
                message: "Saving changes..."
            }
            vm.alertsService.addNewAlert(alert);

            // Here we make a copy of vm.newGrant so massaging data will not cause
            // visible changes to the UI after we Save and Exit
            const modifiedGrant = angular.copy(vm.newGrant);

            if (vm.newGrant.useOriginalVestingSchedule) {
                modifiedGrant.vestingTemplateId = vm.grantSvc.grant.vestingTemplateId;
            }
            modifiedGrant.equityHolder = vm.grantSvc.grant.equityHolder;
            if (["ISO", "NQSO", "PNQ", "CSAR", "SSAR"].indexOf(vm.grantSvc.grant.awardType) >= 0) {
                modifiedGrant.grantTypeModified = "O";
            } else {
                modifiedGrant.grantTypeModified = "R";
            }

            if (vm.newGrant.awardType !== "PIU") {
                modifiedGrant.marketPriceAtAward = vm.newGrant.grantPrice;
            }

            if (vm.newGrant.awardType === "PIU" && !vm.newGrant.grantPrice) {
                modifiedGrant.grantPrice = 0;
            }

            if ((vm.newGrant.awardType === "CPSU" || vm.newGrant.awardType === "PSS" || vm.newGrant.awardType === "PSU") && vm.grantSvc.grant.isHybridModel && vm.newGrant.performanceAwardType === "Hybrid") {
                modifiedGrant.performanceAwardType = "Banking";
            }

            modifiedGrant.id = vm.grantSvc.grant.id;
            modifiedGrant.grantPriceInput = vm.grantPriceInput;
            vm.grantsList = [modifiedGrant];

            let promise: Promise<any>;
            if (modifiedGrant.awardType !== "ISO" || vm.isIRC422Validated) {
                // if award type is not ISO or it was ISO but has been validated once, we do the normal cancel/replace.
                // set isValidateOnly false, isCancelReplace true, alsoValidateIRC422 false
                promise = createMethodCaller(modifiedGrant.awardType, vm.grantsList, false, true, false);
                promise.then(function () {
                    vm.alertsService.clearAlerts();
                    vm.aNewGrantCreated = true;
                    if (shouldExitAfterSave) {
                        uiAlertsService.createSavedAlert();
                        $uibModalInstance.close(vm.aNewGrantCreated);
                    }

                    vm.alertsService.createSavedAlert();
                });
                promise.catch(function (response) {
                    vm.alertsService.clearAlerts();
                    vm.alertsService.createErrorAlert(response);
                });

            } else { // award type is ISO
                // set isValidateOnly true, isCancelReplace true, alsoValidateIRC422 true
                promise = createMethodCaller(modifiedGrant.awardType, vm.grantsList, true, true, true);
                promise.then(function () {

                    // if it is successful, auto create the ISO
                    // set isValidateOnly false, isCancelReplace true, alsoValidateIRC422 true
                    const isoCreatePromise =
                        createMethodCaller(modifiedGrant.awardType, vm.grantsList, false, true, false);

                    isoCreatePromise.then(function () {
                        vm.alertsService.clearAlerts();
                        vm.aNewGrantCreated = true;
                        if (shouldExitAfterSave) {
                            uiAlertsService.createSavedAlert();
                            $uibModalInstance.close(vm.aNewGrantCreated);
                        }

                        vm.alertsService.createSavedAlert();
                    });
                    isoCreatePromise.catch(function (err) {
                        vm.alertsService.clearAlerts();
                        vm.alertsService.createErrorAlert(err);
                    });
                });
                promise.catch(function (err) {

                    // if it fails, we need to know if the error is related to IRC 422. If so, set vm.isIRC422Validated to true
                    // for the other errors, just throw the error message as normal
                    if (err.data && err.data.errors) {
                        const errorMessage = err.data.errors[0];
                        if (errorMessage.indexOf("422(d)") > -1) {
                            vm.isIRC422Validated = true;
                            alert.type = "warning";
                            alert.message = errorMessage + " To continue, press SAVE or SAVE AND EXIT.";
                        } else {
                            alert.type = "danger";
                            alert.message = errorMessage;
                        }
                        vm.alertsService.clearAlerts();
                        vm.alertsService.addNewAlert(alert);
                    } else {

                        // other errors such as 500, 400, etc.
                        vm.alertsService.clearAlerts();
                        vm.alertsService.createErrorAlert(err);
                    }
                });
            }
        }


        vm.changeGrantPriceInputCurrency = (isoSymbol: string) => {
            vm.grantPriceInput.currency = isoSymbol;
            vm.updateGrantPrice();
        }

        vm.calculateGrantPrice = () => {
            if (!vm.useMulticurrencyLayout()) return;
            vm.newGrant.grantPrice = +(vm.grantPriceInput.value * vm.grantPriceInput.exchangeRate).toPrecision(16);
        }

        vm.calculateExchangeRate = () => {
            if (!vm.useMulticurrencyLayout()) return;
            vm.grantPriceInput.exchangeRate = +(vm.newGrant.grantPrice / vm.grantPriceInput.value).toPrecision(16);
        }

        vm.updateGrantPrice = () => {
            vm.grantSvc.changeGrantPriceInput(vm.newGrant)
                .then(() => {
                    vm.calculateGrantPrice();
                });
        }

        // begin Hybrid model grant logic block
        vm.prepareHybridCycles = () => {
            $timeout(() => {
                if (vm.allValidValues === false) {
                    return;
                }
                vm.newGrant.performanceCycleSegments = [];
                if (vm.newGrant.useOriginalVestingSchedule) {
                    vm.vestingTemplate = vm.grantSvc.awardOptions.vestingTemplates.find(x => x.id == vm.grantSvc.grant.vestingTemplateId);
                } else {
                    vm.vestingTemplate = vm.grantSvc.awardOptions.vestingTemplates.find(x => x.id == vm.newGrant.vestingTemplateId);
                };
                if (vm.vestingTemplate !== null && vm.vestingTemplate !== undefined) {
                    let vestingSegments = vm.vestingTemplate.vestingTemplateSegments;
                    let vestDate = vm.newGrant.useOriginalVestingSchedule ? new Date(vm.grantSvc.grant.vestingStartDate) : new Date(vm.newGrant.vestingStartDate);
                    let vestingSegmentsCount = 0;
                    let totalShares = 0;
                    let totalSharesDraw = 0;
                    let totalPercentShares = 0;
                    let totalSegmentsShares = 0;
                    if (!vm.vestingTemplate.vestingTemplateSegments) {
                        return;
                    }

                    vestingSegments.forEach((value) => {
                        vestingSegmentsCount++;
                        let prevSegmentNumber = vm.newGrant.performanceCycleSegments.length;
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
                        let lastVestingPercent = (value.vestingPercent - Number(vestingPercent) * (segments - 1)).toFixed(2);
                        totalSegmentsShares += vm.newGrant.sharesGranted * value.vestingPercent / 100;
                        let newDate = new Date(vestDate);
                        for (var i = 0; i < segments; i++) {
                            let cycleSegment = {} as any;
                            cycleSegment.cycleNumber = 1;
                            cycleSegment.segmentNumber = prevSegmentNumber + i + 1;
                            cycleSegment.percentSharesGranted = i != 0 && i == segments - 1 ? lastVestingPercent : vestingPercent;
                            cycleSegment.vestingPercent = i != 0 && i == segments - 1 ? lastVestingPercent : vestingPercent;

                            totalPercentShares += Number(cycleSegment.vestingPercent);
                            totalSharesDraw = totalPercentShares * vm.newGrant.sharesGranted / 100;
                            cycleSegment.vestingShares = i == segments - 1 && (i != 0 || vestingSegmentsCount === vm.vestingTemplate.vestingTemplateSegments.length) ?
                                vm.roundShares(totalSegmentsShares - totalShares, vm.vestRoundingRule) :
                                vm.roundShares(totalSharesDraw - totalShares, vm.vestRoundingRule);
                            totalShares += cycleSegment.vestingShares;
                            cycleSegment.percentSegmentGranted = 100;

                            cycleSegment.cycleBeginDate = new Date(newDate);
                            newDate = new Date(vestDate);

                            if (value.vestFrequency === 'Once at End') {
                                if (value.periodicUnitType === 'days') {
                                    cycleSegment.vestDate = new Date(newDate.setDate(newDate.getDate() + value.periodicUnits));
                                    cycleSegment.time = value.periodicUnits;
                                    cycleSegment.unit = 'DAY(S)';
                                }
                                else {
                                    newDate.setMonth(newDate.getMonth() + value.periodicUnits * months)
                                    if (newDate.getDate() !== vestDate.getDate()) {
                                        newDate.setDate(0);
                                    }
                                    cycleSegment.vestDate = new Date(newDate);
                                    cycleSegment.time = value.periodicUnits * months;
                                    cycleSegment.unit = 'MONTH(S)';
                                }

                            }
                            else {
                                if (value.periodicUnitType === 'days') {
                                    cycleSegment.vestDate = new Date(newDate.setDate(newDate.getDate() + i + 1));
                                    cycleSegment.time = 1;
                                    cycleSegment.unit = 'DAY(S)';
                                }
                                else {
                                    newDate.setMonth(newDate.getMonth() + (i + 1) * months)
                                    if (newDate.getDate() !== vestDate.getDate()) {
                                        newDate.setDate(0);
                                    }
                                    cycleSegment.vestDate = new Date(newDate);
                                    cycleSegment.time = months;
                                    cycleSegment.unit = 'MONTH(S)';
                                }
                            }
                            if (typeof cycleSegment.vestDate === "string") {
                                debugger;
                            }
                            vm.newGrant.performanceCycleSegments.push(cycleSegment);
                        }
                    });

                    vm.preparePerf();
                }
            }, 0);
        }

        vm.preparePerf = () => {

            vm.newGrant.performanceCycleSegments.forEach((value) => {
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

        vm.handlePrepareHybridCycles = () => {
            if (vm.newGrant.isHybridModel === true) {
                vm.prepareHybridCycles();
            }
        }
        vm.allValidValues = false;
        $scope.$watchCollection(
            () => {
                const watchedValues = [
                    vm.newGrant.awardType,
                    vm.newGrant.performanceAwardType,
                    vm.newGrant.planId,
                    vm.newGrant.grantDate,
                    vm.newGrant.sharesGranted,
                    vm.newGrant.vestingStartDate,
                    vm.newGrant.vestingTemplateId
                ];
                return watchedValues;
            },
            (newValues) => {
                vm.allValidValues = newValues.every(value => value !== null && value !== "" && value !== 0);
            });


        vm.roundShares = (shares: number, roundingRule: string) => {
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

        vm.getPerformanceCycleSegments = () => {
            return vm.newGrant.performanceCycleSegments.filter((value, index, self) => self.map(x => x.segmentNumber).indexOf(value.segmentNumber) == index);
        }

        vm.getPerformanceMetricSegments = (segmentNumber: number) => {
            return vm.newGrant.performanceCycleSegments.filter((value) => value.segmentNumber === segmentNumber).map(x => x.performanceMetricSegments).reduce((accumulator, value) => accumulator.concat(value), []);
        }

        vm.addNewMetric = (segmentNumber: number, cycleNumber: number, metricNumber: number) => {
            let performanceMetricSegment = {} as any;

            performanceMetricSegment.minimumPerformanceFactor = 0;
            performanceMetricSegment.maximumPerformanceFactor = 150;
            performanceMetricSegment.percentOfCycleSegmentShares = 100;
            performanceMetricSegment.metricNumber = metricNumber + 1;
            performanceMetricSegment.cycleNumber = cycleNumber;
            performanceMetricSegment.metricName = 'Hybrid';

            var segment = vm.newGrant.performanceCycleSegments.find(segment => segment.segmentNumber === segmentNumber &&
                segment.performanceMetricSegments.find(metric => metric.cycleNumber === cycleNumber));
            if (!segment || metricNumber == 0) {
                segment = vm.newGrant.performanceCycleSegments.find(segment => segment.segmentNumber === segmentNumber);
            }
            performanceMetricSegment.percentOfSegmentShares = segment.percentOfSegmentShares;
            segment.performanceMetricSegments.push(performanceMetricSegment);
            segment.performanceMetricSegments = segment.performanceMetricSegments.sort(function (a, b) {
                return a.cycleNumber - b.cycleNumber || a.metricNumber - b.metricNumber;
            });
        }

        vm.isLastMetricInCycle = (segmentNumber: number, cycleNumber: number, metricNumber: number) => {
            return vm.newGrant.performanceCycleSegments.find(segment => segment.segmentNumber === segmentNumber &&
                segment.performanceMetricSegments.find(metric => metric.cycleNumber === cycleNumber)).performanceMetricSegments.length == metricNumber;
        }

        vm.percentOfSegmentSharesChange = (segmentNumber: number, cycleNumber: number, percentOfSegmentShares: number) => {
            var segment = vm.newGrant.performanceCycleSegments.find(segment => segment.segmentNumber === segmentNumber &&
                segment.performanceMetricSegments.find(metric => metric.cycleNumber === cycleNumber));
            segment.percentOfSegmentShares = percentOfSegmentShares;
            segment.performanceMetricSegments.forEach(metric => { metric.percentOfSegmentShares = percentOfSegmentShares });
        }

        vm.onPerformanceScheduleChange = (segment: any) => {

            segment.performanceMetricSegments = [];
            segment.cycleScheduleName = "";
            segment.percentOfSegmentShares = 100;
            vm.newGrant.performanceCycleSegments = vm.newGrant.performanceCycleSegments.filter(x => !(x.isCopy && x.vestDate.getTime() === segment.vestDate.getTime()));

            if (!segment.performanceScheduleId) {
                vm.addNewMetric(segment.segmentNumber, 1, 0);
                return;
            }

            let perfSchedule = vm.grantSvc.awardOptions.performanceSchedules.find(x => x.id == segment.performanceScheduleId);

            var totalCycleShares = 0;
            var aggregateShares = 0;
            var prevCycleEndDate = segment.cycleBeginDate;

            for (var i = 0; i < perfSchedule.performanceCycleSegments.length; i++) {
                var totalMetricShares = 0;
                if (i === 0) {
                    segment.percentSharesGranted = segment.vestingPercent * perfSchedule.performanceCycleSegments[i].percentSharesGranted / 100;
                    segment.time = perfSchedule.performanceCycleSegments[i].time;
                    segment.unit = perfSchedule.performanceCycleSegments[i].unit;
                    segment.cycleEndDate = vm.getCycleEndDate(segment.cycleBeginDate, segment.unit, segment.time);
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

                        var metricShares = segment.vestingShares * perfSchedule.performanceCycleSegments[i].percentSharesGranted / 100 * value.percentOfCycleSegmentShares / 100;
                        aggregateShares += metricShares;
                        performanceMetricSegment.metricShares = vm.roundShares(aggregateShares - totalCycleShares, vm.perfRoundingRule);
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
                    newSegment.cycleEndDate = vm.getCycleEndDate(prevCycleEndDate, newSegment.unit, perfSchedule.performanceCycleSegments[i].time);
                    newSegment.performanceMetricSegments.forEach((value) => {
                        value.cycleNumber = perfSchedule.performanceCycleSegments[i].cycleNumber;
                        value.percentOfSegmentShares = perfSchedule.performanceCycleSegments[i].percentSharesGranted;
                        value.cycleEndDate = newSegment.cycleEndDate;
                        value.performanceTreatmentType = perfSchedule.performanceCycleSegments[i].performanceMetricSegments[0].performanceTreatmentType;

                        var metricShares = segment.vestingShares * perfSchedule.performanceCycleSegments[i].percentSharesGranted / 100 * value.percentOfCycleSegmentShares / 100;
                        aggregateShares += metricShares;
                        value.metricShares = vm.roundShares(aggregateShares - totalCycleShares, vm.perfRoundingRule);
                        totalCycleShares += value.metricShares;
                        totalMetricShares += value.metricShares;
                    });
                    newSegment.performanceMetricSegments.forEach((value) => {
                        value.cycleShares = totalMetricShares;
                    });
                    newSegment.percentSegmentGranted = perfSchedule.performanceCycleSegments[i].percentSharesGranted;
                    newSegment.isCopy = true;
                    vm.newGrant.performanceCycleSegments.push(newSegment);
                }
            }

            vm.newGrant.performanceCycleSegments = vm.newGrant.performanceCycleSegments.sort(function (a, b) {
                return a.cycleEndDate.getTime() - b.cycleEndDate.getTime();
            });
            for (var i = 0; i < vm.newGrant.performanceCycleSegments.length; i++) {
                vm.newGrant.performanceCycleSegments[i].cycleNumber = i + 1;
            }
        }

        vm.filterForPerformanceSchedules = (segment: any) => {
            return (cycle) => {
                if (!vm.newGrant.planId) {
                    return true;
                }
                if (cycle.applyToHybridModel) {
                    var cycleEndDate = new Date(segment.cycleBeginDate);
                    for (var i = 0; i < cycle.performanceCycleSegments.length; i++) {
                        cycleEndDate = vm.getCycleEndDate(cycleEndDate, cycle.performanceCycleSegments[i].unit, cycle.performanceCycleSegments[i].time);
                    }

                    return ((cycleEndDate.getTime() - new Date(segment.vestDate).getTime()) <= 0) && (Object.keys(cycle.stockOptionPlans).indexOf(vm.newGrant.planId.toString()) > -1);

                }
                return false;
            }
        }
        vm.filterForSelectedPlan = () => {
            return (cycle) => {
                if (!vm.newGrant.planId) {
                    return true;
                }
                return Object.keys(cycle.stockOptionPlans).indexOf(vm.newGrant.planId.toString()) > -1;
            }
        }

        vm.getCycleEndDate = (cycleBeginDate: Date, unit: string, time: number) => {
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
        vm.deleteCycle = (segmentNumber: number, cycleNumber: number, metricNumber: number) => {
            const segmentIndex = vm.newGrant.performanceCycleSegments.findIndex(segment => segment.segmentNumber === segmentNumber &&
                segment.performanceMetricSegments.find(metric => metric.cycleNumber === cycleNumber && metric.metricNumber === metricNumber));
            var segment = vm.newGrant.performanceCycleSegments[segmentIndex];
            const index = segment.performanceMetricSegments.findIndex(metric => metric.cycleNumber === cycleNumber && metric.metricNumber === metricNumber);
            if (index > -1) {
                if (segment.performanceMetricSegments.length === 1) {
                    var segments = vm.newGrant.performanceCycleSegments;
                    segments.splice(segmentIndex, 1);

                    for (let i = segmentIndex; i < segments.length; i++) {
                        segments[i].cycleNumber = i + 1;
                    }
                    segments = vm.newGrant.performanceCycleSegments.filter(cycle => cycle.segmentNumber === segmentNumber);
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

        let plan = vm.grantSvc.awardOptions.plans.find(plan => plan.id === vm.newGrant.planId);
        if (plan) {
            vm.perfRoundingRule = plan.perfRoundingRule;
            vm.vestRoundingRule = plan.vestRoundingRule;
        }

        vm.vestingTemplateResetCheck = () => {
            let invalidTemplateId = true;
            let invalidPerformanceScheduleId = true;
            vm.newGrant.performanceCycleSegments = [];

            // reset vesting template id if the id is not in the current option list. Doing so triggers the validation when click save.
            for (let i = 0, j = vm.grantSvc.awardOptions.singleSegmentVestingTemplates.length; i < j; i++) {
                if (vm.newGrant.vestingTemplateId ===
                    vm.grantSvc.awardOptions.singleSegmentVestingTemplates[i].id) {
                    invalidTemplateId = false;
                    break;
                }
            }

            if (invalidTemplateId) {
                vm.newGrant.vestingTemplateId = null;
            }

            // reset performance schedule(cycle) id if the id is not in the current option list. Doing so triggers the validation when click save.
            for (let k = 0, m = vm.grantSvc.awardOptions.performanceSchedules.length; k < m; k++) {
                if (vm.newGrant.performanceScheduleId ===
                    vm.grantSvc.awardOptions.performanceSchedules[k].id) {
                    invalidPerformanceScheduleId = false;
                    break;
                }
            }

            if (invalidPerformanceScheduleId) {
                vm.newGrant.performanceScheduleId = null;
            }
        }

        vm.performanceAwardTypeCheck = () => {
            const templateId = vm.newGrant.vestingTemplateId as number;
            if (vm.newGrant.performanceAwardType === "Multiplier" && templateId == null) {
                vm.newGrant.newGrantUseBankingModel = false;
                vm.newGrant.isHybridModel = false;
                vm.isPerformanceCycleDisabled = true;
                vm.newGrant.vestingTemplateId = vm.newGrant.performanceScheduleId;
            }
            if (vm.newGrant.performanceAwardType === "Multiplier" && templateId >= 0) {
                vm.newGrant.newGrantUseBankingModel = false;
                vm.newGrant.isHybridModel = false;
                vm.isPerformanceCycleDisabled = true;
                vm.newGrant.performanceScheduleId = templateId;
            }
            else if (vm.newGrant.performanceAwardType === "Banking") {
                vm.newGrant.newGrantUseBankingModel = true;
                vm.newGrant.isHybridModel = false;
                vm.isPerformanceCycleDisabled = false;
                vm.vestingTemplateResetCheck();
            } else if (vm.newGrant.performanceAwardType === "Hybrid") {
                vm.newGrant.newGrantUseBankingModel = true;
                vm.newGrant.isHybridModel = true;
                vm.prepareHybridCycles();
            }
        }
        // end Hybrid model grant logic block

        vm.processModifiedAward = (shouldExitAfterSave) => {
            if (vm.newGrant.awardType === "PIU" && vm.newGrant.marketPriceAtAward === 0) {
                $confirm({ text: "If the market price = 0 at grant, then the expense reports could be incorrect. A Fair Value Override setting should be used.", title: "Warning" }, { size: "sm" }).then(function () {
                    vm.persistAward(shouldExitAfterSave);
                });
            }
            else {
                vm.persistAward(shouldExitAfterSave);
            }
        }

        vm.loadDefaultGrantAction = () => {
            let index = vm.grantSvc.awardOptions.grantTypes.findIndex(item => item === 'PIU');
            if (vm.newGrant.planId && vm.grantSvc.awardOptions.basePlans.filter(plan => plan.id == vm.newGrant.planId).at(0).enablePiu == 'N') {
                if (index >= 0)
                    vm.grantSvc.awardOptions.grantTypes.splice(index, 1);
            }
            else {
                if (index < 0)
                    vm.grantSvc.awardOptions.grantTypes.push('PIU');
            }
            if (vm.newGrant.planId !== 0) {
                vm.isIRC422Validated = false;
                const planPromise = vm.grantSvc.getPlan(vm.newGrant.planId);
                planPromise.then(function (result) {
                    const plan = result;


                    if (plan && vm.grantSvc.isMultiCurrencyEnabled) {
                        vm.newGrant.stockExchangeCurrency = plan.security?.stockExchangeCurrency;

                        if (vm.useMulticurrencyLayout()) {
                            vm.newGrant.grantPriceInput.currency = plan.planCurrency
                                || vm.grantSvc.$localStorage.userProfileLocal.companyCurrencySettings.currencies[0].isoSymbol;
                            vm.updateGrantPrice();
                        }
                    }

                    vm.newGrant.grantActionSetup = plan.defaultGrantActionSetup;
                    vm.newGrant.planSharePrecision = plan.sharePrecision;
                    if (Number.isInteger(plan.sharePrecision)) {
                        vm.newGrant.planShareMin = Math.pow(10, plan.sharePrecision * -1);
                        vm.newGrant.planShareStep = vm.newGrant.planShareMin;
                    }
                    if (plan && plan.piuVestingType) {
                        vm.newGrant.piuVestingType = plan.piuVestingType;
                    }
                    if (plan && plan.enablePiu) {
                        vm.newGrant.enablePiu = plan.enablePiu;
                        vm.enablePiu = plan.enablePiu;
                    } else {
                        vm.newGrant.enablePiu = null;
                        vm.enablePiu = null;
                    }
                    if (plan && plan.piuDistributionMethod) {
                        vm.newGrant.piuDistributionMethod = plan.piuDistributionMethod;
                        vm.piuPlanDistributionMethod = plan.piuDistributionMethod;
                    } else {
                        vm.newGrant.piuDistributionMethod = null;
                        vm.piuPlanDistributionMethod = null;
                    }
                    if (plan && plan.piuReq100PctVesting) {
                        vm.newGrant.piuReq100PctVesting = plan.piuReq100PctVesting;
                    } else {
                        vm.newGrant.piuReq100PctVesting = false;
                    }
                    if (plan && vm.newGrant.awardType == "PIU") {
                        if (plan.piuDistributionMethod === "Cash" && plan.piuCashDistAccountingMethod) {
                            vm.newGrant.employeeAwardAccountingMethod = plan.piuCashDistAccountingMethod;
                        } else if (plan.piuDistributionMethod === "Stock" && plan.piuStockDistAccountingMethod) {
                            vm.newGrant.employeeAwardAccountingMethod = plan.piuStockDistAccountingMethod;
                        }
                    } else {
                        vm.newGrant.employeeAwardAccountingMethod = "Fixed";
                    }
                });
            }
        }

        vm.save = () => {
            vm.processModifiedAward(false);
        }

        vm.saveAndExit = () => {
            vm.processModifiedAward(true);
        }

        vm.exit = () => {
            $uibModalInstance.close(vm.aNewGrantCreated);
        }

        vm.updateVestingStartDate = () => {
            if (vm.newGrant.useOriginalVestingSchedule) {
                vm.newGrant.vestingStartDate = new Date(vm.grantSvc.grant.vestingStartDate);
                vm.newGrant.vestingTemplateId = vm.newGrant.isHybridModel ? vm.grantSvc.grant.vestingTemplateId : null;
            } else {
                if (vm.newGrant.isHybridModel === true) {
                    vm.newGrant.vestingTemplateId = null;
                }
                vm.newGrant.vestingStartDate = null;
            }
        }

        vm.newGrantDateChanged = () => {
            $timeout(function () {
                let sharesOutstandingPromise: any;
                vm.newGrant.accountingCreateDate = vm.newGrant.grantDate;
                if (vm.newGrant.grantDate) {
                    if (vm.grantSvc.isOptionGrant(vm.grantSvc.grant.awardType)) {
                        sharesOutstandingPromise = vm.grantSvc.getOptionsSharesOutstanding(vm.grantSvc.grantId, vm.newGrant.grantDate);
                        sharesOutstandingPromise.then(function (result) {
                            vm.grantSvc.grant.shareBalance = result.value;
                        });
                    } else {
                        sharesOutstandingPromise = vm.grantSvc.getAwardSharesOutstanding(vm.grantSvc.grantId, vm.newGrant.grantDate);
                        sharesOutstandingPromise.then(function (result) {
                            vm.grantSvc.grant.shareBalance = result.value;
                        });
                    }
                }
                vm.updateGrantPrice();
            }, 0);
        }

        // validation
        $scope.$watch('createReplaceForm.$valid', (value) => {
            if (angular.isDefined(value)) {
                vm.validationContext.createReplaceForm = value;
            }
        });

        $scope.$on("manualValidation", () => {
            vm.valSvc.setFormDirty($scope.createReplaceForm);
        });

        function createMethodCaller(grantType, newGrants, isValidateOnly, isCancelReplace, alsoValidateIRC422) {
            const modifiedGrant = newGrants[0];

            if (grantType === "ISO") return grantService.createISO(newGrants, isValidateOnly, isCancelReplace, alsoValidateIRC422);
            if (grantType === 'NQSO') return grantService.createNQSO(newGrants, isValidateOnly, isCancelReplace);
            if (grantType === 'SSAR') return grantService.createSSAR(newGrants, isValidateOnly, isCancelReplace);
            if (grantType === 'CSAR') return grantService.createCSAR(newGrants, isValidateOnly, isCancelReplace);
            if (grantType === 'RSU') return grantService.createRSU(newGrants, isValidateOnly, isCancelReplace);
            if (grantType === 'RSA') return grantService.createRSA(newGrants, isValidateOnly, isCancelReplace);
            if (grantType === 'RSP') return grantService.createRSP(newGrants, isValidateOnly, isCancelReplace);
            if (grantType === 'CRSU') return grantService.createCRSU(newGrants, isValidateOnly, isCancelReplace);

            if (grantType === 'CPSU') {
                if (!vm.newGrant.newGrantUseBankingModel) {
                    modifiedGrant.performanceAwardType = "Multiplier";
                    modifiedGrant.performanceScheduleId = vm.newGrant.vestingTemplateId;
                    return grantService.createCPSUM(newGrants, isValidateOnly, isCancelReplace);
                } else {
                    modifiedGrant.performanceAwardType = "Banking";
                    return grantService.createCPSUB(newGrants, isValidateOnly, isCancelReplace);
                }
            }

            if (grantType === 'PSS') {
                if (!vm.newGrant.newGrantUseBankingModel) {
                    modifiedGrant.performanceAwardType = "Multiplier";
                    modifiedGrant.performanceScheduleId = vm.newGrant.vestingTemplateId;
                    return grantService.createPSSM(newGrants, isValidateOnly, isCancelReplace);
                } else {
                    modifiedGrant.performanceAwardType = "Banking";
                    return grantService.createPSSB(newGrants, isValidateOnly, isCancelReplace);
                }
            }

            if (grantType === 'PSU') {
                if (!vm.newGrant.newGrantUseBankingModel) {
                    modifiedGrant.performanceAwardType = "Multiplier";
                    modifiedGrant.performanceScheduleId = vm.newGrant.vestingTemplateId;
                    return grantService.createPSUM(newGrants, isValidateOnly, isCancelReplace);
                } else {
                    modifiedGrant.performanceAwardType = "Banking";
                    return grantService.createPSUB(newGrants, isValidateOnly, isCancelReplace);
                }
            }

            if (grantType === 'PNQ') {
                modifiedGrant.performanceAwardType = "Banking";
                return grantService.createPNQ(newGrants, isValidateOnly, isCancelReplace);
            }

            if (grantType === 'PIU') {
                if (vm.newGrant.piuVestingType === "Performance Based") {
                    if (!vm.newGrant.newGrantUseBankingModel) {
                        modifiedGrant.performanceAwardType = "Multiplier";
                        modifiedGrant.performanceScheduleId = vm.newGrant.vestingTemplateId;
                    } else {
                        modifiedGrant.performanceAwardType = "Banking";
                    }
                    return grantService.createPPIU(newGrants, isValidateOnly, isCancelReplace);
                } else {
                    return grantService.createPIU(newGrants, isValidateOnly, isCancelReplace);
                }
            }

            return "";
        }


        function createDefaultGrant() {
            const grant: any = {};
            grant.accountingCreateDate = null;
            grant.awardComment = '';
            grant.awardLabels = [];
            grant.awardNumber = '';
            grant.awardProcessingDefaults = [];
            grant.awardStatus = "Pending";
            grant.awardSuspensionType = "None";
            grant.awardType = null;
            grant.cancelledShares = 0;
            grant.deferCertificateUntilPurchase = false;
            grant.dividendEquivalentType = '';
            //grant.companyId = x; // do we need this?
            grant.employeeAwardAccountingMethod = "Fixed";
            grant.equityHolder = {};
            grant.exerciseRequiresApproval = false;
            grant.exercisableSharesVested = 0;
            grant.expenseOverrides = [];
            grant.expenseStartType = "Grant Date";
            grant.fairValueOverrides = [];
            grant.filingDate83b = null;
            grant.fmVatGrant = 0;
            grant.forfeitureRateOverrides = [];
            grant.grantActionSetup = "None";
            grant.grantActionStatus = "None";
            grant.grantDate = null;
            grant.grantPackageCode = "";
            grant.grantPrice = 0;
            grant.grantStatus = "Pending";
            grant.id = 0;
            grant.grantIdModified = 0;
            grant.isHybridModel = false;
            grant.incrementalShares = 0;
            grant.linkedGAAPModifiedCancelledOptions = [];
            grant.linkedCancelledGrant = "";
            grant.linkedRegrant = "";
            grant.marketPrice = 0;
            grant.marketPriceAtAward = 0;
            grant.minimumPerformanceFactor = 0;
            grant.maximumPerformanceFactor = 150;
            grant.opted83bElection = false;
            grant.optionExpirationDate = null;
            grant.performanceCycleSegments = [];
            grant.performanceMetricSegments = [];
            grant.performanceSchedule = null;
            grant.performanceScheduleId = "";
            grant.performanceTreatmentType = "";
            grant.planId = ""; // this needs to set empty to trigger select validation
            grant.planProvisionOverride = {
                allowEarlyExercise: false,
                requireExerciseApproval: false,
                terminationOverrides: []
            };
            grant.planSharePrecision = 0;
            grant.planShareMin = 1;
            grant.planShareStep = 1;
            grant.purchasePrice = 0;
            grant.releaseAtTermination = false;
            grant.releaseDateAfterDeferral = null;
            grant.retirementEligibilityDate = null;
            grant.servicePeriodOverrides = [];
            grant.shareBalance = 0;
            grant.sharesCancelled = 0;
            grant.sharesGranted = 0;
            grant.sharesCancelledDueToPerformance = 0;
            grant.sharesScheduledToVest = 0;
            grant.sharesWithheldForTaxes = 0;
            grant.specialInstructions = "None";
            grant.supportsEarlyExercise = false;
            grant.suspenseEffectiveDate = null;
            grant.suspenseReleaseDate = null;
            grant.systemEntryDate = new Date();
            grant.targetSharesGranted = 0;
            grant.treatmentOfUnvestedSharesOnTerm = {};
            grant.useCustomExpensingDate = false;
            grant.doNotExpense = false;
            grant.vestingScheduleId = 0;
            grant.vestingStartDate = null;
            grant.vestingTemplateId = ""; // this needs to set empty to trigger select validation
            grant.performanceAwardType = "Multiplier"; // for new grant
            grant.validationMessage = "";
            grant.piuVestingType = "";
            grant.piuReq100PctVesting = false;
            grant.piuDistributionMethod = "";
            return grant;
        }
    }
})(); 