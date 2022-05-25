(function () {
    angular.module("reports.batch").controller("batchScheduleCtrl", ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance", "batchReportSvc", "$q", "$scope", "uiAlertsService", "selectedBatch"];

    function ctrlFn($uibModalInstance, batchReportSvc, $q, $scope, uiAlertsService, selectedBatch) {
        var vm = this;
        vm.batchReportSvc = batchReportSvc;
        vm.uiAlertsService = uiAlertsService;
        vm.schedule = {};
        vm.options = {};
        vm.options.weekDays = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];
        vm.options.quarterTime = {
            1: "Start",
            0: "End"
        };
        vm.options.monthsDays = {};
        for (var i = 1; i < 32; i++) {
            vm.options.monthsDays[i] = i;
        }
        vm.options.monthsDays[0] = "Last";

        vm.delayDays = {};
        for (var i = 1; i < 32; i++) {
            vm.delayDays[i] = i;
        }
        vm.delayDays[0] = "";
        
        vm.scheduleInitialized = false;
        vm.isNewSchedule = !selectedBatch.hasSchedule;

        var optionsPromise = vm.batchReportSvc.getScheduleOptionsForBatch(selectedBatch.id);
        optionsPromise.then(function (response) {
            vm.options.frequencies = response.frequencies;
            vm.options.periodTypes = response.periodTypes;
            vm.scheduleInitialized = true;
        });

        if (selectedBatch.hasSchedule) {
            var promise = vm.batchReportSvc.getScheduleForBatch(selectedBatch.id);
            promise.then(function (response) {
                scheduleFromResponse(response);
                vm.scheduleInitialized = true;
            });
        }
        else {
            initializeSchedule();
            vm.scheduleInitialized = true;
        }
              
        function initializeSchedule() {
            vm.schedule = {
                id : 0,
                batchReportId: selectedBatch.id,
                currentStatus: "new",
                scheduleName: "",
                scheduleFrequency: "",
                scheduleDuration: [],
                reportDateSelection: "",
                dateAmount: 0,
                notifyOnCompletion: false,
                emailForNotification: "",
                delayBatchInDays: 0
            };
        }

        function scheduleFromResponse(response) {
            vm.schedule = response;

            vm.schedule.periodSelection =
                (vm.schedule.periodType > 0 && vm.schedule.periodType < 12 || vm.schedule.periodType == 15) ? "Period"
                : vm.schedule.periodType == 12 ? "Days"
                : vm.schedule.periodType == 13 ? "Weeks"
                : vm.schedule.periodType == 14 ? "Months"
                : "";

            // string dates to Date
            vm.schedule.event.sRunTime = new Date(vm.schedule.event.sRunTime);
            vm.schedule.event.fRunTime = new Date(vm.schedule.event.fRunTime);

            if (angular.isDefined(vm.schedule.event.weekDays)) {
                vm.schedule.event.weekDays = _.map(vm.schedule.event.weekDays.split(",").clean(),
                    function (n) {
                        return n.toLowerCase().capitalize();
                    });

            }
        }
        
        vm.suspend = function () {
            doActionOnSchedule(vm.batchReportSvc.suspendBatchSchedule, vm.schedule, "Suspending batch schedule", "Batch schedule suspended");
        };

        vm.resume = function () {
            doActionOnSchedule(vm.batchReportSvc.resumeBatchSchedule, vm.schedule, "Resuming batch schedule", "Batch schedule resumed");
        };

        vm.scheduleBatch = function () {
            doActionOnSchedule(vm.batchReportSvc.scheduleBatch, vm.schedule, "Scheduling batch", "Batch scheduled successfully");
        };
        
        vm.save = function () {
            if (vm.isNewSchedule)
                doActionOnSchedule(vm.batchReportSvc.persistSchedule, vm.schedule, "Saving schedule...", "Batch schedule saved successfully");
            else
                doActionOnSchedule(vm.batchReportSvc.persistSchedule, vm.schedule, "Updating schedule...", "Batch schedule saved successfully");
        }

        function doActionOnSchedule(action, obj, actionMessage, successMessage) {
            vm.uiAlertsService.clearAndSaving();
            vm.uiAlertsService.addNew("info", "", actionMessage);
            
            if (obj.event.frequencyType == 4 && //soft check for strings or number
                    obj.event.weekDays !== null && 
                    obj.event.weekDays.length > 0){
                obj.event.weekDays = obj.event.weekDays.join(",").toUpperCase();
            }
            obj.reportBatchId = selectedBatch.id;
            switch(obj.periodSelection) {
                case "Days":
                    obj.periodType = 12;
                    break;
                case "Weeks":
                    obj.periodType = 13;
                    break;
                case "Months":
                    obj.periodType = 14;
                    break;
                case "All":
                    obj.periodType = 15;
                    break;
                default:
                    obj.periodType = obj.periodType;
                    break;
            }

            var promise = action(obj);
            promise.then(function (response) {
                vm.uiAlertsService.clearAlerts();
                vm.uiAlertsService.addNew("saved", "", successMessage);


                vm.close();
                // handle errors gracefully
            });
        }

        vm.close = function () {
            $uibModalInstance.close();
            //$uibModalInstance.dismiss('close');
        };
    }
})();