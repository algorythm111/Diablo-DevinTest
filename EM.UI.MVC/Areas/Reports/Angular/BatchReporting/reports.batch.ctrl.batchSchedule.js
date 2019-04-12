(function () {
    angular.module("reports.batch").controller("batchScheduleCtrl", ctrlFn);

    ctrlFn.$inject = ["$uibModalInstance", "batchReportSvc", "$q", "$scope", "uiAlertsService", "selectedBatch"];

    function ctrlFn($uibModalInstance, batchReportSvc, $q, $scope, uiAlertsService, selectedBatch) {
        var me = this;
        me.batchReportSvc = batchReportSvc;
        me.uiAlertsService = uiAlertsService;
        me.schedule = {};
        me.options = {};
        me.options.weekDays = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];
        me.options.quarterTime = {
            1: "Start",
            0: "End"
        };
        me.options.monthsDays = {};
        for (var i = 1; i < 32; i++) {
            me.options.monthsDays[i] = i;
        }
        me.options.monthsDays[0] = "Last";
        
        me.scheduleInitialized = false;
        me.isNewSchedule = !selectedBatch.hasSchedule;

        var optionsPromise = me.batchReportSvc.getScheduleOptionsForBatch(selectedBatch.id);
        optionsPromise.then(function (response) {
            me.options.frequencies = response.frequencies;
            me.options.periodTypes = response.periodTypes;
            me.scheduleInitialized = true;
        });

        if (selectedBatch.hasSchedule) {
            var promise = me.batchReportSvc.getScheduleForBatch(selectedBatch.id);
            promise.then(function (response) {
                scheduleFromResponse(response);
                me.scheduleInitialized = true;
            });
        }
        else {
            initializeSchedule();
            me.scheduleInitialized = true;
        }
              
        function initializeSchedule() {
            me.schedule = {
                id : 0,
                batchReportId: selectedBatch.id,
                currentStatus: "new",
                scheduleName: "",
                scheduleFrequency: "",
                scheduleDuration: [],
                reportDateSelection: "",
                dateAmount: 0,
                notifyOnCompletion: false,
                emailForNotification: ""
            };
        }

        function scheduleFromResponse(response) {
            me.schedule = response;
            // string dates to Date
            me.schedule.event.sRunTime = new Date(me.schedule.event.sRunTime);
            me.schedule.event.fRunTime = new Date(me.schedule.event.fRunTime);

            if (angular.isDefined(me.schedule.event.weekDays)) {
                me.schedule.event.weekDays = _.map(me.schedule.event.weekDays.split(",").clean(),
                    function (n) {
                        return n.toLowerCase().capitalize();
                    });

            }
        }
        
        me.suspend = function () {
            doActionOnSchedule(me.batchReportSvc.suspendBatchSchedule, me.schedule, "Suspending batch schedule", "Batch schedule suspended");
        };

        me.resume = function () {
            doActionOnSchedule(me.batchReportSvc.resumeBatchSchedule, me.schedule, "Resuming batch schedule", "Batch schedule resumed");
        };

        me.scheduleBatch = function () {
            doActionOnSchedule(me.batchReportSvc.scheduleBatch, me.schedule, "Scheduling batch", "Batch scheduled successfully");
        };
        
        me.save = function () {
            if (me.isNewSchedule)
                doActionOnSchedule(me.batchReportSvc.persistSchedule, me.schedule, "Saving schedule...", "Batch schedule saved successfully");
            else
                doActionOnSchedule(me.batchReportSvc.persistSchedule, me.schedule, "Updating schedule...", "Batch schedule saved successfully");
        }

        function doActionOnSchedule(action, obj, actionMessage, successMessage) {
            me.uiAlertsService.clearAndSaving();
            me.uiAlertsService.addNew("info", "", actionMessage);
            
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
                me.uiAlertsService.clearAlerts();
                me.uiAlertsService.addNew("saved", "", successMessage);


                me.close();
                // handle errors gracefully
            });
        }

        me.close = function () {
            $uibModalInstance.close();
            //$uibModalInstance.dismiss('close');
        };
    }
})();