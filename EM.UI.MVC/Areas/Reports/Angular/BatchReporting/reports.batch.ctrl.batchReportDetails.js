(function () {
    angular.module("reports.batch").controller("batchReportDetailsCtrl", ctrlFn);

    ctrlFn.$inject = ["batchReportSvc", "$state", "$q", "$scope", "validationService", "uiAlertsService", "batchReportId", "reportSvc", "$localStorage", "$timeout", "$confirm"];
    function ctrlFn(batchReportSvc, $state, $q, $scope, validationService, uiAlertsService, batchReportId, reportSvc, $localStorage, $timeout, $confirm) {
        var me = this;
        me.batchReportId = batchReportId;
        me.selectedReportIndex = 0;
        me.reportSvc = reportSvc;
        me.batchReportSvc = batchReportSvc;
        me.omitFilterFromBatch = ["MonthQuarter", "ReportDateRange", "ReportType"];

        me.initializeBatchDetails = function () {
            me.batchReportSvc.isInitialized.isInitialized = false;

            if (batchReportId != 0) {
                var getBatchReportPromise = me.batchReportSvc.getBatchReportDetails(batchReportId);
                getBatchReportPromise.then(function (response) {
                    if (response.data !== null) {
                        me.batchReportSvc.batchReport = response.data;
                        me.batchReportSvc.isInitialized.initialized = true;
                        $timeout(function () {
                            me.addNewReports(me.batchReportSvc.batchReport.reports.length + 1);
                        });
                    }
                });
            } else {
                me.batchReportSvc.initializeNewBatchReport();
            }
        };

        me.initializeBatchDetails();

        //Schedule init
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

        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        me.validationSvc = validationService;
        me.batchReportSvc.validationContext.activeForm = "Admin";

        me.alertsSvc = uiAlertsService;

        me.alertsSvc.clearAlerts();

        me.batchReports = {};
        me.batchReports.open = true;

        me.batchSchedule = {};
        me.batchSchedule.open = false;

        me.availableReports = [];
        me.selectedReportIndex = -1;
        me.selectedReport = {};
        me.reportFiltersInitialized = true;

        me.loadReportDetails = function (batchReportEntryId, index) {

            me.selectedReportIndex = index;
            me.batchReportEntryId = batchReportEntryId;
            me.reportFiltersInitialized = false;
            var promise = me.batchReportSvc.loadReportDetails(batchReportEntryId);
            promise.then(function (response) {
                me.selectedReport = response.data;

                // clean the filters
                cleanUpReportFilters();

                if (me.selectedReport.selectedFilters !== undefined)
                    updateFiltersWithCriteria();



                me.reportFiltersInitialized = true;
            });
        };

        // gets categories and subcategories of reports for addition
        //me.batchReportSvc.initializeReportOptions();
        me.saveSelectedReportEntry = function () {
            cleanUpFiltersForSave();
            me.alertsSvc.clearAndSaving();

            me.reportFiltersInitialized = false;

            var saveSelectedReportEntryPromise = me.batchReportSvc.saveSelectedReportEntry(me.selectedReport);
            saveSelectedReportEntryPromise.then(function (response) {
                if (response.successful) {

                    var promise = me.batchReportSvc.loadReportDetails(me.batchReportEntryId);
                    promise.then(function (response) {
                        me.selectedReport = response.data;

                        // clean the filters
                        cleanUpReportFilters();

                        if (me.selectedReport.selectedFilters !== undefined)
                            updateFiltersWithCriteria();

                        me.alertsSvc.clearAndSuccess("Report");
                        me.reportFiltersInitialized = true;

                    });

                }
            });
        }

        me.saveBatchReport = function () {
            me.alertsSvc.clearAndSaving();

            var isValid = me.batchReportSvc.validationContext.isValid();
            if (!isValid) {
                me.batchReportSvc.validationContext.persistTabErrors = true;

                me.alertsSvc.clearAndError("", "Missing fields");
                $scope.$broadcast("manualValidation", true);
                return;
            }

            var persistBatchReport = me.batchReportSvc.persistBatchReport();
            persistBatchReport.then(function (response) {
                if (response.successful) {
                    //me.alertsSvc.clearAndSuccess("Batch");
                    if (batchReportId == 0) {
                        me.alertsSvc.clearAndSuccess("Batch");
                        $state.go($state.current, { id: response.createdIds[0] }, { reload: true });
                    } else
                        if (angular.isDefined(me.schedule.event)) {
                            me.saveSchedule();
                        }
                        else {
                            me.alertsSvc.clearAndSuccess("Batch");
                        }
                }
            });
        }

        me.addNewReports = function (index) {
            me.selectedReportIndex = index;
            me.reportFiltersInitialized = false;

            var dataPromise = me.batchReportSvc.getAllReports();
            me.datasourcePromise = dataPromise;
            me.datasourcePromise.then(function (response) {
                me.availableReports = response.data;
                me.reportFiltersInitialized = true;
            });
        };

        //  REPORT ENTRIES 
        me.addSelected = function () {

            if (me.batchReportId == 0) {
                me.alertsSvc.clearAlerts();
                me.alertsSvc.addNew("error", null, "Save the batch before adding reports");
                return;
            }

            me.alertsSvc.clearAlerts();
            me.alertsSvc.addNew("saving",
                "",
                "Adding " + $scope.selectedRows.rows.length + " reports. ");
            var addPromises = [];
            $scope.selectedRows.rows.forEach(function (row) {
                var addPromise = me.batchReportSvc.addReportToBatch(batchReportId, row.reportCode);
                addPromises.push(addPromise);
            });

            $q.all(addPromises)
                .then(function (results) {
                    me.alertsSvc.clearAlerts();
                    var addedCount = 0;
                    var errors = 0;
                    results.forEach(function (result) {
                        if (result.data.successful) {
                            if (result.data.messages.length > 0)
                                me.alertsSvc.addNew("success", "", result.data.messages[0]);
                            else
                                addedCount += 1;
                        }
                        else {
                            errors += 1;
                        }
                    });

                    if (errors !== 0) {
                        me.alertsSvc.addNew("error", "", "Failed to add all reports. ");
                    } else if (addedCount > 0) {
                        me.alertsSvc.addNew("saved", "", "Added " + addedCount + " successfully. ");
                    }

                    me.initializeBatchDetails();
                    //$state.go($state.current, batchReportId, { reload: true });

                });
        };

        me.removeFromBatch = function () {
            $confirm({ text: 'Remove report from batch?' }, { size: 'sm' })
                .then(function () {
                    me.alertsSvc.clearAlerts();
                    me.alertsSvc.addNew("saving", "", "Removing report. ");
                    var removePromise = me.batchReportSvc.deleteReportFromBatch(batchReportId, me.selectedReport.reportCode);

                    removePromise.then(function (result) {
                        me.alertsSvc.clearAlerts();
                        if (result.data.successful) {
                            me.alertsSvc.addNew("saved", "", "Removed successfully. ");
                        } else {
                            me.alertsSvc.addNew("error", "", "Failed to remove report. ");
                        }

                        me.initializeBatchDetails();
                        //$state.go($state.current, batchReportId, { reload: true });

                    });
                });
        };

        $scope.selectedRows = { rows: [] };
        me.listName = "Reports";

        me.columnDefs = [
            { field: "name", displayName: "REPORT NAME", visible: true, enableColumnMenu: false, minWidth: 400 },
            { field: "category", displayName: "CATEGORY", visible: true, enableColumnMenu: false, filter: { type: "select" } },
            { field: "subCategory", displayName: "SUBCATEGORY", visible: true, enableColumnMenu: false, filter: { type: "select" } },
        ];

        $scope.$watch("selectedRows.rows", function () {
            me.actionList.forEach(function (item) {
                item.disabled = $scope.selectedRows.rows.length < 1;
            });
        });

        me.actionList = [
            {
                displayName: "Add Selected",
                action: me.addSelected,
                disabled: true
            }
        ];

        //SCHEDULE
        function initializeSchedule() {
            me.schedule = {
                id: 0,
                batchReportId: batchReportId,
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

            if (!angular.isDefined(me.schedule.scheduleName)) {
                initializeSchedule();
                me.isNewSchedule = true;
            }

            // string dates to Date
            if (angular.isDefined(me.schedule.event)) {
                me.schedule.event.sRunTime = new Date(me.schedule.event.sRunTime);
                me.schedule.event.fRunTime = new Date(me.schedule.event.fRunTime);


                if (angular.isDefined(me.schedule.event.weekDays)) {
                    me.schedule.event.weekDays = _.map(me.schedule.event.weekDays.split(",").clean(),
                        function (n) {
                            return n.toLowerCase().capitalize();
                        });

                }
            }
        }

        me.loadSchedule = function () {
            // selectedBatch.hasSchedule = true;
            //selectedBatch.id = id;
            me.isNewSchedule = (batchReportId === 0);

            if (batchReportId > 0) {
                var optionsPromise = me.batchReportSvc.getScheduleOptionsForBatch(batchReportId);
                optionsPromise.then(function (response) {
                    me.options.frequencies = response.frequencies;
                    me.options.periodTypes = response.periodTypes;
                    me.scheduleInitialized = true;
                });

                var promise = me.batchReportSvc.getScheduleForBatch(batchReportId);
                promise.then(function (response) {
                    scheduleFromResponse(response);
                    // me.batchSchedule.open = !me.isNewSchedule;
                    me.scheduleInitialized = true;
                });

                me.batchSchedule.open = true;
            }
            else {
                initializeSchedule();
                me.isNewSchedule = true;
                me.scheduleInitialized = true;
                me.batchSchedule.open = false;
            }


        };

        me.loadSchedule();

        me.suspendSchedule = function () {
            doActionOnSchedule(me.batchReportSvc.suspendBatchSchedule, me.schedule, "Suspending batch schedule", "Batch schedule suspended");
            me.schedule.state = 'Suspended';
        };

        me.resumeSchedule = function () {
            doActionOnSchedule(me.batchReportSvc.resumeBatchSchedule, me.schedule, "Resuming batch schedule", "Batch schedule resumed");
            me.schedule.state = 'Active';
        };

        me.scheduleBatch = function () {
            doActionOnSchedule(me.batchReportSvc.scheduleBatch, me.schedule, "Scheduling batch", "Batch scheduled successfully");
        };

        me.saveSchedule = function () {
            // if (me.isNewSchedule)

            doActionOnSchedule(me.batchReportSvc.persistSchedule,
                me.schedule,
                "Saving schedule...",
                "Batch saved successfully");
            // else
            //  doActionOnSchedule(me.batchReportSvc.persistSchedule, me.schedule, "Updating schedule...", "Batch schedule saved successfully");
        };

        me.isScheduleValid = function () {
            if (me.schedule.scheduleName.length === 0) return false;
        };

        function doActionOnSchedule(action, obj, actionMessage, successMessage) {

            if (angular.isDefined(obj.event)) {
                me.alertsSvc.clearAlerts();
                // me.alertsSvc.clearAndSaving();

                me.alertsSvc.addNew("info", "", actionMessage);

                if (obj.event.frequencyType === 4 && //soft check for strings or number
                    obj.event.weekDays !== null &&
                    obj.event.weekDays.length > 0) {
                    obj.event.weekDays = obj.event.weekDays.join(",").toUpperCase();
                }
                obj.reportBatchId = batchReportId;
                switch (obj.periodSelection) {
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
                    me.alertsSvc.clearAlerts();
                    me.alertsSvc.addNew("saved", "", successMessage);
                    // handle errors gracefully
                });
            }

        }


        // VALIDATION
        $scope.$watch('adminForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                me.batchReportSvc.validationContext.adminForm = value;

                //Force the field validation
                if (me.batchReportSvc.validationContext.persistTabErrors) {
                    me.validationSvc.setFormDirty($scope.generalForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            me.validationSvc.setFormDirty($scope.generalForm);
        });

        function updateFiltersWithCriteria() {

            var filterSelections = me.selectedReport.selectedFilters;
            if (filterSelections.filters === undefined || filterSelections.filters.length === 0) {
                return;
            }

            // should do this strip in the server side. (or when saving criterias, don't save empty)
            filterSelections.filters = _.filter(filterSelections.filters, function (filter) {
                return filter.reportFilterItems.length > 0;
            });

            _.map(me.selectedReport.filters.filters,
                function (filter) {
                    var criteriaFilter = _.find(filterSelections.filters,
                        function (item) {
                            return item.filterName === filter.filterName && item.filterType === filter.filterType;
                        });

                    if (criteriaFilter === undefined || criteriaFilter === null) {
                        if (filter.filterType !== "DateRange")
                            filter.selectedFilterItems = [];
                        return filter;
                    }
                    //var newFilter = filter;
                    var criteriaFilterItems = criteriaFilter.reportFilterItems;
                    if (filter.filterType === "DateRange") {
                        filter.reportFilterItems = [
                            { value: new Date(criteriaFilterItems[0].value) },
                            { value: new Date(criteriaFilterItems[1].value) }
                        ];
                    }
                    else if (filter.filterType === "Checkbox") {
                        filter.selectedFilterItems = criteriaFilterItems[0] && criteriaFilterItems[0].value ? criteriaFilterItems[0].value.toLowerCase() === "true" : false;
                    }
                    else if (filter.filterType === "Text") {
                        filter.selectedFilterItems = criteriaFilterItems[0].value;
                    }
                    else if (filter.filterType === "DropDown" || filter.filterType === "RadioList") {
                        filter.selectedFilterItems = [];
                        var dropDownItems = _.filter(filter.reportFilterItems,
                            function (item) {
                                //return item.id === criteriaFilterItems[0].id &&
                                //    item.value === criteriaFilterItems[0].value;
                                return item.isSelected;
                            })[0];
                        if (dropDownItems !== undefined) filter.selectedFilterItems = dropDownItems;

                    } else if (filter.filterType === "SearchAndAdd") {
                        filter.selectedFilterItems = criteriaFilter.reportFilterItems;
                    }
                    else {
                        filter.selectedFilterItems = criteriaFilterItems;
                    }
                    return filter;
                });


        }

        function cleanUpReportFilters() {
            _.each(me.selectedReport.filters.filters,
                function (filter) {
                    var selectedFilterItems = [];
                    _.each(filter.reportFilterItems,
                        function (fItem) {
                            if (fItem.isSelected) {
                                selectedFilterItems.push(fItem);
                            }
                        });

                    filter.selectedFilterItems = selectedFilterItems;
                });
        }

        function cleanUpFiltersForSave() {
            me.selectedReport.filters.filters = me.reportSvc.replaceAndFilterSelected(me.selectedReport.filters.filters);
        }
    }

})();