(function () {

    'use strict';

    angular.module("settings.util").controller("settingsNewPerformanceCycleController", ctrlFn);

    ctrlFn.$inject = ["$scope", "perfcyclesSvc", "uiGridConstants", "$state", "uiAlertsService", "validationService", "$localStorage"];
    function ctrlFn($scope, perfcyclesSvc, uiGridConstants, $state, uiAlertsService, validationService, $localStorage) {

        uiAlertsService.clearAlerts();

        var vm = this;

        vm.isInitialized = false;
        vm.perfcyclesSvc = perfcyclesSvc;

        vm.forms = {};
        vm.selectedPlans = [];

        vm.cycleSection = { open: true };
        vm.cycleSegmentSection = { open: true };
        vm.metricSection = { open: true };
        vm.toggleAllText = "Collapse All";
        vm.performanceTreatmentTypes = ["Market", "Performance"];
        vm.toggleAll = function() {
            if (vm.toggleAllText === "Collapse All") {
                vm.cycleSection.open = vm.cycleSegmentSection.open =
                    vm.metricSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.cycleSection.open = vm.cycleSegmentSection.open =
                    vm.metricSection.open = true;
                vm.toggleAllText = "Collapse All";
            }
        }

        // new schedule
        vm.performanceCycles = [];
        vm.performanceMetrics = [];

        vm.newCycle = {
            stockOptionPlans: [],
            cycleScheduleName: "",
            useGrantDateForCycleStartFlag: "Y",
            useGrantDate: "",
            cycleStartDate: null,
        };

        // get stock plans
        function loadPlans() {

            vm.isInitialized = false;
            var getPromise = perfcyclesSvc.getStockPlans();
            getPromise.then(function (result) {
                var retArr = [];
                for (var prop in result) {
                    //TODO: use plan api 
                    if (result.hasOwnProperty(prop) && !isNaN(+prop)) {
                        retArr.push({ 'id': prop, 'value': result[prop] });
                    }
                }
                vm.stockOptionPlans = retArr;
                vm.isInitialized = true;
            });
            getPromise.finally(function () {
                vm.isInitialized = true;
            });
        }

        loadPlans();

        vm.performanceCycleSegment = {
            cycleNumber: 1,
            time: 0,
            unit: "Month(s)",
            percentSharesGranted: 0
        }

        vm.perfcycleTotalPerecent = 0;

        vm.performanceMetricSegment = {
            metricNumber: 1,
            metricName: "",
            percentOfCycleSegmentShares: 0,
            minimumPerformanceFactor: 0,
            maximumPerformanceFactor: 0
        }

        vm.perfmetricTotalPercent = 0;

        vm.saveSchedule = function () {

            // validation
            var activeForm = $scope.forms.parameterForm;
            var cycleSegmentForm = $scope.forms.perfcycleSegmentForm;
            var metricSegmentForm = $scope.forms.perfmetricForm;
            const alert = {} as IAlert;

            if (activeForm.$invalid || cycleSegmentForm.$invalid || metricSegmentForm.$invalid) { // check for basic parameter info

                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "There are fields missing required for save. See the field(s) indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("manualValidation", true);
                
            } else if (vm.performanceCycles.length === 0 || vm.performanceMetrics.length === 0) {

                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "Performance Cycle Segments and Performance Metric Parameters are required.";
                uiAlertsService.addNewAlert(alert);

            } else if (checkForCycleTimes(vm.performanceCycles)) {
                
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "The Performance Cycle Quantity cannot be 0 or negative.";
                uiAlertsService.addNewAlert(alert);

            } else if (checkForCycleSegmentPercent(vm.performanceCycles)) {

                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "All Percentage of Granted Shares must be greater than 0.";
                uiAlertsService.addNewAlert(alert); 

            } else if (checkForMetricSegmentPercent(vm.performanceMetrics)) {

                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "All Percentage of Cycle Shares must be greater than 0.";
                uiAlertsService.addNewAlert(alert);

            } else if (vm.perfcycleTotalPerecent !== 100 || vm.perfmetricTotalPercent !== 100) {

                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "Percentage of Granted Shares and Percentage of Cycle Shares must be 100%.";
                uiAlertsService.addNewAlert(alert);

            } else if (checkForMinFactors(vm.performanceMetrics)) {
                
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "Minimum Performance Factor must not be less than 0.";
                uiAlertsService.addNewAlert(alert); 

            } else if (checkForMaxFactors(vm.performanceMetrics)) {
                
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "Maximum Performance Factor must not be greater 9999.";
                uiAlertsService.addNewAlert(alert);

            } else if (checkForMinAndMaxFactors(vm.performanceMetrics)) {
                
                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "Minimum Performance Factor must be less than Maximum Performance Factor.";
                uiAlertsService.addNewAlert(alert); 
            }

            else {
             
                vm.isInitialized = false;
                uiAlertsService.clearAlerts();
                uiAlertsService.createSavingAlert();

                // constrct object
                vm.newCycle.stockOptionPlans = {};
                vm.newCycle.applyToHybridModel = vm.applyToHybridModel;
                vm.selectedPlans.forEach(function (plan) {
                    if (angular.isObject(plan)) {
                        vm.newCycle.stockOptionPlans[plan.id] = plan.value;
                    }
                });

                vm.newCycle.performanceCycleSegments = vm.performanceCycles;
                for (var i = 0, j = vm.performanceCycles.length; i < j; i++) {
                    vm.newCycle.performanceCycleSegments[i].performanceMetricSegments = angular.copy(vm.performanceMetrics);
                }
                vm.newCycle.performanceAwardType = "Banking";
                var savePromise = perfcyclesSvc.createPerfcycleParameter(vm.newCycle);
                savePromise.then(function (result) {

                    if (result.successful) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createSavedAlert();
                    }
                    $state.go("PerformanceCycles", {}, { reload: true });
                });
                savePromise.catch(function(err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(function() {
                    vm.isInitialized = true;
                });
            }
        }

        // validation helper functions
        function checkForCycleTimes(segments) {

            return segments.some(function(segment) {
                return segment.time <= 0;
            });
        }

        function checkForCycleSegmentPercent(segments) {
            
            return segments.some(function(segment) {
                return segment.percentSharesGranted <= 0;
            });
        }

        function checkForMetricSegmentPercent(segments) {
            
            return segments.some(function(segment) {
                return segment.percentOfCycleSegmentShares <= 0;
            });
        }

        function checkForMinFactors(segments) {

            return segments.some(function(segment) {
                return segment.minimumPerformanceFactor < 0;
            });
        }

        function checkForMaxFactors(segments) {

            return segments.some(function(segment) {
                return segment.maximumPerformanceFactor > 9999;
            });
        }

        function checkForMinAndMaxFactors(segments) {

            return segments.some(function (segment) {
                return segment.minimumPerformanceFactor >= segment.maximumPerformanceFactor;
            });
        }

        vm.exit = function() {
            $state.go("PerformanceCycles", {}, { reload: true });
        }

        vm.actionList = [
            {
                displayName: 'SAVE & EXIT',
                action: vm.saveSchedule
            },
            {
                displayName: 'EXIT WITHOUT SAVE',
                action: vm.exit
            }
        ];

        // add cycle 
        vm.addCycles = function () {

            var activeForm = $scope.forms.addPerfcycleForm;
            const alert = {} as IAlert;

            if (activeForm.$invalid) {

                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "There are fields missing required for save. See the field(s) indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("addCycleValidation", true);

            } else {
             
                vm.performanceCycles.push(angular.copy(vm.performanceCycleSegment));
                vm.perfcycleTotalPerecent += vm.performanceCycleSegment.percentSharesGranted;

                // reset
                vm.performanceCycleSegment.cycleNumber++;
                vm.performanceCycleSegment.time = 0;
                vm.performanceCycleSegment.unit = "Month(s)";
                vm.performanceCycleSegment.percentSharesGranted = 0;

                $scope.forms.addPerfcycleForm.$setPristine();
            }
        }

        // recalcualte performance cycle total
        vm.recalculateCycleTotal = function() {

            vm.perfcycleTotalPerecent = 0;
            vm.performanceCycles.forEach(function(cycle) {
                vm.perfcycleTotalPerecent += cycle.percentSharesGranted;
            });
        }

        // delete a cycle row
        vm.deleteCycle = function (rowIndex) {

            vm.perfcycleTotalPerecent -= vm.performanceCycles[rowIndex].percentSharesGranted;
            
            for (var i = vm.performanceCycles.length - 1; i >= rowIndex; i--) {
                vm.performanceCycles[i].cycleNumber -= 1;
            }

            vm.performanceCycleSegment.cycleNumber -= 1;

            vm.performanceCycles.splice(rowIndex, 1);

            if (vm.applyToHybridModel) {
                vm.performanceCycleSegment.percentSharesGranted = 100;
            }
        }

        // add Metric
        vm.addMetric = function() {

            var activeForm = $scope.forms.addPerfmetricForm;
            const alert = {} as IAlert;

            if (activeForm.$invalid) {

                uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "There are fields missing required for save. See the field(s) indicated below.";
                uiAlertsService.addNewAlert(alert);
                $scope.$broadcast("addMetricValidation", true);

            } else {
                vm.performanceMetrics.push(angular.copy(vm.performanceMetricSegment));
                vm.perfmetricTotalPercent += vm.performanceMetricSegment.percentOfCycleSegmentShares;

                // reset
                vm.performanceMetricSegment.metricNumber++;
                vm.performanceMetricSegment.metricName = "";
                vm.performanceMetricSegment.percentOfCycleSegmentShares = 0;
                vm.performanceMetricSegment.minimumPerformanceFactor = 0;
                vm.performanceMetricSegment.maximumPerformanceFactor = 0;

                $scope.forms.addPerfmetricForm.$setPristine();

            }
        }

        // recalculate performance metric cycle 
        vm.recalculateMetricCycleTotal = function () {

            vm.perfmetricTotalPercent = 0;
            vm.performanceMetrics.forEach(function (cycle) {
                vm.perfmetricTotalPercent += cycle.percentOfCycleSegmentShares;
            });
        }

        // delete a cycle row
        vm.deleteMetric = function (rowIndex) {

            vm.perfmetricTotalPercent -= vm.performanceMetrics[rowIndex].percentOfCycleSegmentShares;

            for (var i = vm.performanceMetrics.length - 1; i >= rowIndex; i--) {
                vm.performanceMetrics[i].metricNumber -= 1;
            }

            vm.performanceMetricSegment.metricNumber -= 1;

            vm.performanceMetrics.splice(rowIndex, 1);
        }

        // reset start date 
        vm.resetStartDate = function() {
            vm.newCycle.cycleStartDate = null;
        }

        // reset Cycles
        vm.changeApllyToHybridModel = function () {
            if (vm.applyToHybridModel) {
                vm.performanceCycles = [];
                vm.perfcycleTotalPerecent = 0;
                vm.performanceCycleSegment.cycleNumber = 1;
                vm.performanceCycleSegment.percentSharesGranted = 100;
                vm.performanceCycleSegment.time = 1;
                vm.performanceCycleSegment.unit = 'Year(s)';
                this.addCycles();

            }
            else {
                vm.performanceCycleSegment.percentSharesGranted = 0;
            }
        }

        vm.enabledHybridModelFeature = function () {
            return $localStorage.userProfileLocal.enabledHybridModel;
        }

        //validation
        $scope.$on("manualValidation", function (event, data) {
            validationService.setFormDirty($scope.forms.parameterForm);
            validationService.setFormDirty($scope.forms.perfmetricForm);
            validationService.setFormDirty($scope.forms.perfcycleSegmentForm);
        });

        $scope.$on("addCycleValidation", function(event, data) {
            validationService.setFormDirty($scope.forms.addPerfcycleForm);
        });

        $scope.$on("addMetricValidation", function(event, data) {
            validationService.setFormDirty($scope.forms.addPerfmetricForm);
        });

    }

})();