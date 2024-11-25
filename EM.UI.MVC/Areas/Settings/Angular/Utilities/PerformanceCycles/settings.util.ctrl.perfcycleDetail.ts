(function () {

    'use strict';

    angular.module("settings.util").controller("settingsPerfcycleDetailController", ctrlFn);

    ctrlFn.$inject = ["$scope", "perfcyclesSvc", "$state", "$stateParams", "utilitiesMainSvc", "gatewaySvc", "uiAlertsService", "$confirm", "validationService", "$localStorage"];
    function ctrlFn($scope, perfcyclesSvc, $state, $stateParams, utilitiesMainSvc, gatewaySvc, uiAlertsService, $confirm, validationService, $localStorage) {

        uiAlertsService.clearAlerts();

        var vm = this;

        vm.isInitialized = false;
        vm.perfcyclesSvc = perfcyclesSvc;
        vm.perfcycleId = $stateParams.id;

        vm.perfcycle = {};
        vm.convertedCycleSegments = [];

        vm.cycleDetailSection = { open: true };
        vm.cycleSegmentDetailSection = { open: true };
        vm.toggleAllText = "Collapse All";
        vm.performanceTreatmentTypes = ["Market", "Performance"];
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.cycleDetailSection.open = vm.cycleSegmentDetailSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.cycleDetailSection.open = vm.cycleSegmentDetailSection.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }

        // init perfcycle detail
        function loadData() {
            vm.isInitialized = false;
            var getPromise = perfcyclesSvc.getPerfcycleParameter(vm.perfcycleId);

            getPromise.then(function (result) {

                vm.convertedCycleSegments = [];
                vm.perfcycle = result;
                result.performanceCycleSegments.forEach(function (cycle) {
                    let perfcycleSegmentObj: any = {};
                    perfcycleSegmentObj.cycleNumber = cycle.cycleNumber;
                    perfcycleSegmentObj.percentSharesGranted = cycle.percentSharesGranted;
                    perfcycleSegmentObj.timePeriod = cycle.time + " " + cycle.unit;

                    cycle.performanceMetricSegments.forEach(function (metric) {

                        perfcycleSegmentObj.metricNumber = metric.metricNumber;
                        perfcycleSegmentObj.metricName = metric.metricName;
                        perfcycleSegmentObj.percentOfCycleSegmentShares = metric.percentOfCycleSegmentShares;
                        perfcycleSegmentObj.performanceTreatmentType = metric.performanceTreatmentType;
                        perfcycleSegmentObj.minimumPerformanceFactor = metric.minimumPerformanceFactor;
                        perfcycleSegmentObj.maximumPerformanceFactor = metric.maximumPerformanceFactor;
                        vm.convertedCycleSegments.push(angular.copy(perfcycleSegmentObj));
                    });
                });
                vm.perfcycle.cycleStartDate = new Date(vm.perfcycle.cycleStartDate);
                vm.perfcycle.model = "Banking without Carry-Forward";
                vm.perfcycle.cycleScheduleName = result.cycleScheduleName;
                vm.perfcycle.applyToHybridModel = result.applyToHybridModel;
                vm.perfcycle.isAssignedToGrant = result.isAssignedToGrant;

                vm.perfcycle.appliesToPlans = [];
                for (var prop in result.stockOptionPlans) {
                    if (result.stockOptionPlans.hasOwnProperty(prop)) {
                        vm.perfcycle.appliesToPlans.push(result.stockOptionPlans[prop]);
                    }
                }

                vm.isInitialized = true;

            });
            getPromise.catch(function (err) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert(err);
            });

            getPromise.finally(function () {
                vm.isInitialized = true;
            });
        }

        loadData();

        vm.saveSchedule = function () {
            vm.persistSchedule(false);
        }

        vm.saveAndExitSchedule = function () {
            vm.persistSchedule(true);
        }


        vm.persistSchedule = function (exitAfterSave) {

            var activeForm = $scope.scheduleDetailForm.segmentForm;
            const alert = {} as IAlert;

            if (activeForm.$invalid) {
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "There are fields missing required for save. See the field(s) indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
            }
            else if (checkForMinFactors(vm.convertedCycleSegments)) {
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "Minimum Performance Factor must not be less than 0.";
                uiAlertsService.addNewAlert(alert);
            }
            else if (checkForMaxFactors(vm.convertedCycleSegments)) {
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "Maximum Performance Factor must not be greater 9999.";
                uiAlertsService.addNewAlert(alert);
            }
            else if (checkForMinAndMaxFactors(vm.convertedCycleSegments)) {
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "Minimum Performance Factor must be less than Maximum Performance Factor.";
                uiAlertsService.addNewAlert(alert);
            }
            else if (vm.perfcycle.applyToHybridModel && checkPerformanceTreatmentType(vm.convertedCycleSegments)) {
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "Performance Treatment Type must be selected for hybrid model.";
                uiAlertsService.addNewAlert(alert);
            } else {

                vm.isInitialized = false;
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();

                var curIndex = 0;
                var currentMaxLength = vm.perfcycle.performanceCycleSegments[0].performanceMetricSegments.length;
                vm.perfcycle.performanceCycleSegments.forEach(function (cycleSegment) {

                    for (var i = 0; i < currentMaxLength; i++) {
                        var performanceMetricSegment = cycleSegment.performanceMetricSegments[i];
                        performanceMetricSegment.minimumPerformanceFactor = vm.convertedCycleSegments[curIndex].minimumPerformanceFactor;
                        performanceMetricSegment.maximumPerformanceFactor = vm.convertedCycleSegments[curIndex].maximumPerformanceFactor;
                        performanceMetricSegment.performanceTreatmentType = vm.convertedCycleSegments[curIndex].performanceTreatmentType;
                        curIndex++;
                    }

                });

                var updatePromise = perfcyclesSvc.updatePerfcycleParameter(vm.perfcycle, vm.perfcycle.id);
                updatePromise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                    }
                });
                updatePromise.catch(function (err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                updatePromise.finally(function () {
                    if (exitAfterSave) {
                        $state.go("PerformanceCycles", {}, { reload: true });
                    }
                    vm.isInitialized = true;
                });
            }

        }

        vm.performanceTreatmentTypeChange = function (cycleNumber) {
            var cycles = vm.convertedCycleSegments.filter(x => x.cycleNumber === cycleNumber);
            for (var i = 1; i < cycles.length; i++) {
                cycles[i].performanceTreatmentType = cycles[0].performanceTreatmentType;
            }

        }
        vm.enabledHybridModelFeature = function () {
            return $localStorage.userProfileLocal.enabledHybridModel;
        }

        vm.enableApplyToHybrid = function () {
            return vm.perfcycle.performanceCycleSegments ? !vm.perfcycle.isAssignedToGrant && vm.perfcycle.performanceCycleSegments.length === 1 : false;
        }

        function checkPerformanceTreatmentType(segments) {
            return segments.some(function (segment) {
                return segment.performanceTreatmentType != 'Market' && segment.performanceTreatmentType != 'Performance';
            });
        }

        function checkForMinAndMaxFactors(segments) {

            return segments.some(function (segment) {
                return segment.minimumPerformanceFactor >= segment.maximumPerformanceFactor;
            });
        }

        function checkForMinFactors(segments) {

            return segments.some(function (segment) {
                return segment.minimumPerformanceFactor < 0;
            });
        }

        function checkForMaxFactors(segments) {

            return segments.some(function (segment) {
                return segment.maximumPerformanceFactor > 9999;
            });
        }

        // delete schedules TODO: currently remove delete function, wait for Brad direction
        //vm.deleteSchedule = function () {
        //    $confirm({ text: 'Are you sure you want to delete this schedule? This cannot be reversed.' },
        //        { size: 'sm' })
        //        .then(function () {

        //            vm.isInitialized = false;
        //            uiAlertsService.clearAlerts();

        //            var alert = {
        //                type: 'info',
        //                message: "Deleting this schedule..."
        //            }

        //            uiAlertsService.addNewAlert(alert);

        //            var deletePromise = perfcyclesSvc.deletePerfcycleParameter(vm.perfcycleId);

        //            deletePromise.then(function(result) {

        //                if (result.successful) {
        //                    alert.type = 'success';
        //                    alert.message = 'Schedule deleted successfully.';
        //                } else {
        //                    alert.type = 'warning';
        //                    alert.message = 'Unable to delete this schedule.';
        //                }
        //                uiAlertsService.clearAlerts();
        //                uiAlertsService.addNewAlert(alert);
        //                vm.isInitialized = true;
        //                $state.go("PerformanceCycles", {}, { reload: true });

        //            });
        //            deletePromise.catch(function(err) {
        //                uiAlertsService.clearAlerts(err);
        //                uiAlertsService.createErrorAlert(err);
        //                vm.isInitialized = true;
        //            });
        //            deletePromise.finally(function() {
        //                vm.isInitialized = true;
        //            });

        //        });
        //}

        vm.exit = function () {
            $state.go("PerformanceCycles", {}, { reload: true });
        }

        vm.actionList = [
            {
                displayName: "SAVE",
                action: vm.saveSchedule,
                safeForReadOnly: false
            },
            {
                displayName: 'SAVE & EXIT',
                action: vm.saveAndExitSchedule,
                safeForReadOnly: false
            },
            {
                displayName: 'EXIT WITHOUT SAVE',
                action: vm.exit
            }
            //{
            //    displayName: "DELETE",
            //    action: vm.deleteSchedule
            //}
        ];

        //validation
        $scope.$on("manualValidation", function (event, data) {
            validationService.setFormDirty($scope.scheduleDetailForm.segmentForm);
        });

    };


})();