(function () {
    angular.module("reports.batch").controller("batchReportDetailsCtrl", ctrlFn);

    ctrlFn.$inject = ["batchReportSvc", "$state", "$q", "$scope", "validationService", "uiAlertsService", "batchReportId", "reportSvc", "$localStorage", "$timeout", "$confirm"];
    function ctrlFn(batchReportSvc, $state, $q, $scope, validationService, uiAlertsService, batchReportId, reportSvc, $localStorage, $timeout, $confirm) {
        var vm = this;
        vm.batchReportId = batchReportId;
        vm.selectedReportIndex = 0;
        vm.reportSvc = reportSvc;
        vm.batchReportSvc = batchReportSvc;
        vm.omitFilterFromBatch = ["MonthQuarter", "ReportDateRange", "ReportType"];

        vm.initializeBatchDetails = function () {
            vm.batchReportSvc.isInitialized.isInitialized = false;

            if (batchReportId != 0) {
                var getBatchReportPromise = vm.batchReportSvc.getBatchReportDetails(batchReportId);
                getBatchReportPromise.then(function (response) {
                    if (response.data !== null) {
                        vm.batchReportSvc.batchReport = response.data;
                        vm.batchReportSvc.isInitialized.initialized = true;
                        $timeout(function () {
                            vm.addNewReports(vm.batchReportSvc.batchReport.reports.length + 1);
                        });
                    }
                });
            } else {
                vm.batchReportSvc.initializeNewBatchReport();
            }
        };

        vm.initializeBatchDetails();

        //Schedule init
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

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;

        vm.validationSvc = validationService;
        vm.batchReportSvc.validationContext.activeForm = "Admin";

        vm.alertsSvc = uiAlertsService;

        vm.alertsSvc.clearAlerts();

        vm.batchReports = {};
        vm.batchReports.open = true;

        vm.batchSchedule = {};
        vm.batchSchedule.open = false;

        vm.availableReports = [];
        vm.selectedReportIndex = -1;
        vm.selectedReport = {};
        vm.reportFiltersInitialized = true;

        vm.batchReportsTypes = {};

        vm.loadReportDetails = function (batchReportEntryId, index) {

            vm.selectedReportIndex = index;
            vm.batchReportEntryId = batchReportEntryId;
            vm.reportFiltersInitialized = false;
            var promise = vm.batchReportSvc.loadReportDetails(batchReportEntryId);
            promise.then(function (response) {
                vm.selectedReport = response.data;

                // clean the filters
                cleanUpReportFilters();

                if (vm.selectedReport.selectedFilters !== undefined)
                    updateFiltersWithCriteria();



                vm.reportFiltersInitialized = true;
            });
        };

        // gets categories and subcategories of reports for addition
        //vm.batchReportSvc.initializeReportOptions();
        vm.saveSelectedReportEntry = function () {
            cleanUpFiltersForSave();
            vm.alertsSvc.clearAndSaving();

            vm.reportFiltersInitialized = false;

            var saveSelectedReportEntryPromise = vm.batchReportSvc.saveSelectedReportEntry(vm.selectedReport);
            saveSelectedReportEntryPromise.then(function (response) {
                if (response.successful) {

                    var promise = vm.batchReportSvc.loadReportDetails(vm.batchReportEntryId);
                    promise.then(function (response) {
                        vm.selectedReport = response.data;

                        // clean the filters
                        cleanUpReportFilters();

                        if (vm.selectedReport.selectedFilters !== undefined)
                            updateFiltersWithCriteria();

                        vm.alertsSvc.clearAndSuccess("Report");
                        vm.reportFiltersInitialized = true;

                    });

                }
            });
        }

        vm.saveBatchReport = function () {
            vm.alertsSvc.clearAndSaving();

            var isValid = vm.batchReportSvc.validationContext.isValid();
            if (!isValid) {
                vm.batchReportSvc.validationContext.persistTabErrors = true;

                vm.alertsSvc.clearAndError("", "Missing fields");
                $scope.$broadcast("manualValidation", true);
                return;
            }

            var persistBatchReport = vm.batchReportSvc.persistBatchReport();
            persistBatchReport.then(function (response) {
                if (response.successful) {
                    //vm.alertsSvc.clearAndSuccess("Batch");
                    if (batchReportId == 0) {
                        vm.alertsSvc.clearAndSuccess("Batch");
                        $state.go($state.current, { id: response.createdIds[0] }, { reload: true });
                    } else
                        if (angular.isDefined(vm.schedule.event)) {
                            vm.saveSchedule();
                        }
                        else {
                            vm.alertsSvc.clearAndSuccess("Batch");
                        }
                }
            });
        }

        vm.addNewReports = function (index) {
            vm.selectedReportIndex = index;
            vm.reportFiltersInitialized = false;

            var dataPromise = vm.batchReportSvc.getAllReports();
            vm.datasourcePromise = dataPromise;
            vm.datasourcePromise.then(function (response) {
                vm.availableReports = response.data;
                vm.reportFiltersInitialized = true;
            });
        };

        //  REPORT ENTRIES 
        vm.addSelected = function () {

            if (vm.batchReportId == 0) {
                vm.alertsSvc.clearAlerts();
                vm.alertsSvc.addNew("error", null, "Save the batch before adding reports");
                return;
            }

            vm.alertsSvc.clearAlerts();
            vm.alertsSvc.addNew("saving",
                "",
                "Adding " + $scope.selectedRows.rows.length + " reports. ");
            var addPromises = [];
            $scope.selectedRows.rows.forEach(function (row) {
                var addPromise = vm.batchReportSvc.addReportToBatch(batchReportId, row.reportCode);
                addPromises.push(addPromise);
            });

            $q.all(addPromises)
                .then(function (results) {
                    vm.alertsSvc.clearAlerts();
                    var addedCount = 0;
                    var errors = 0;
                    results.forEach(function (result) {
                        if (result.data.successful) {
                            if (result.data.messages.length > 0)
                                vm.alertsSvc.addNew("success", "", result.data.messages[0]);
                            else
                                addedCount += 1;
                        }
                        else {
                            errors += 1;
                        }
                    });

                    if (errors !== 0) {
                        vm.alertsSvc.addNew("error", "", "Failed to add all reports. ");
                    } else if (addedCount > 0) {
                        vm.alertsSvc.addNew("saved", "", "Added " + addedCount + " successfully. ");
                    }

                    vm.initializeBatchDetails();
                    //$state.go($state.current, batchReportId, { reload: true });

                });
        };

        vm.removeFromBatch = function () {
            $confirm({ text: 'Remove report from batch?' }, { size: 'sm' })
                .then(function () {
                    vm.alertsSvc.clearAlerts();
                    vm.alertsSvc.addNew("saving", "", "Removing report. ");
                    var removePromise = vm.batchReportSvc.deleteReportFromBatch(batchReportId, vm.selectedReport.reportCode);

                    removePromise.then(function (result) {
                        vm.alertsSvc.clearAlerts();
                        if (result.data.successful) {
                            vm.alertsSvc.addNew("saved", "", "Removed successfully. ");
                        } else {
                            vm.alertsSvc.addNew("error", "", "Failed to remove report. ");
                        }

                        vm.initializeBatchDetails();
                        //$state.go($state.current, batchReportId, { reload: true });

                    });
                });
        };

        vm.saveBatchReportTypes = function() {
          $confirm({ text: 'Set types for all batch reports. Are you sure?'}, { size: 'sm'})
              .then(function() {
                  vm.alertsSvc.clearAlerts();
                  vm.alertsSvc.addNew("saving", "", "Saving report types");
                  var setTypesPromise = vm.batchReportSvc.saveBatchReportTypes(batchReportId, vm.batchReportsTypes);
                  setTypesPromise.then(function(result) {
                      vm.alertsSvc.clearAlerts();
                      if (result.successful) {
                          vm.alertsSvc.addNew("saved", "", "Saved successfully");

                          if(vm.selectedReport) {
                              vm.selectedReport.createCSV = vm.batchReportsTypes.createCSV;
                              vm.selectedReport.createCCSV = vm.batchReportsTypes.createCCSV;
                              vm.selectedReport.createPDF = vm.batchReportsTypes.createPDF;
                              vm.selectedReport.createXLSX = vm.batchReportsTypes.createXLSX;
                              vm.selectedReport.createHTML = vm.batchReportsTypes.createHTML;
                              vm.selectedReport.createTSV = vm.batchReportsTypes.createTSV;
                          }
                      } else {
                          vm.alertsSvc.addNew("error", "", "Failed to save report types");
                      }
                  });
              });
        };

        $scope.selectedRows = { rows: [] };
        vm.listName = "Reports";

        vm.columnDefs = [
            { field: "name", displayName: "REPORT NAME", visible: true, enableColumnMenu: false, minWidth: 400 },
            { field: "category", displayName: "CATEGORY", visible: true, enableColumnMenu: false, filter: { type: "select" } },
            { field: "subCategory", displayName: "SUBCATEGORY", visible: true, enableColumnMenu: false, filter: { type: "select" } },
        ];

        $scope.$watch("selectedRows.rows", function () {
            var addSelectedItem = _.find(vm.actionList, { displayName: "ADD SELECTED" });
            if (addSelectedItem) {
                addSelectedItem.disabled = $scope.selectedRows.rows.length < 1;
            }
        });

        vm.actionList = [
            {
                displayName: "ADD SELECTED",
                action: vm.addSelected,
                disabled: true
            }
        ];

        //SCHEDULE
        function initializeSchedule() {
            vm.schedule = {
                id: 0,
                batchReportId: batchReportId,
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

            // for some reason angular can set default radio just with string ng-model value
            if (vm.schedule?.event?.frequencyType) {
                vm.schedule.event.frequencyType = vm.schedule.event.frequencyType.toString();
            }

            vm.schedule.periodSelection =
                (vm.schedule.periodType > 0 && vm.schedule.periodType < 12 || vm.schedule.periodType == 15) ? "Period"
                : vm.schedule.periodType == 12 ? "Days"
                : vm.schedule.periodType == 13 ? "Weeks"
                : vm.schedule.periodType == 14 ? "Months"
                : "";

            vm.schedule.specificPeriodType =
                (vm.schedule.periodType > 0 && vm.schedule.periodType < 12 || vm.schedule.periodType == 15)
                ? vm.schedule.periodType
                : null;

            if (!angular.isDefined(vm.schedule.scheduleName)) {
                initializeSchedule();
                vm.isNewSchedule = true;
            }

            // string dates to Date
            if (angular.isDefined(vm.schedule.event)) {
                vm.schedule.event.sRunTime = new Date(vm.schedule.event.sRunTime);
                vm.schedule.event.fRunTime = new Date(vm.schedule.event.fRunTime);


                if (angular.isDefined(vm.schedule.event.weekDays)) {
                    vm.schedule.event.weekDays = _.map(vm.schedule.event.weekDays.split(",").clean(),
                        function (n) {
                            return n.toLowerCase().capitalize();
                        });

                }
            }
        }

        vm.loadSchedule = function () {
            // selectedBatch.hasSchedule = true;
            //selectedBatch.id = id;
            vm.isNewSchedule = (batchReportId === 0);

            if (batchReportId > 0) {
                var optionsPromise = vm.batchReportSvc.getScheduleOptionsForBatch(batchReportId);
                optionsPromise.then(function (response) {
                    vm.options.frequencies = response.frequencies;
                    vm.options.periodTypes = response.periodTypes;
                    vm.scheduleInitialized = true;
                });

                var promise = vm.batchReportSvc.getScheduleForBatch(batchReportId);
                promise.then(function (response) {
                    scheduleFromResponse(response);
                    // vm.batchSchedule.open = !vm.isNewSchedule;
                    vm.scheduleInitialized = true;
                });

                vm.batchSchedule.open = true;
            }
            else {
                initializeSchedule();
                vm.isNewSchedule = true;
                vm.scheduleInitialized = true;
                vm.batchSchedule.open = false;
            }


        };

        vm.loadSchedule();

        vm.suspendSchedule = function () {
            doActionOnSchedule(vm.batchReportSvc.suspendBatchSchedule, vm.schedule, "Suspending batch schedule", "Batch schedule suspended");
            vm.schedule.state = 'Suspended';
        };

        vm.resumeSchedule = function () {
            doActionOnSchedule(vm.batchReportSvc.resumeBatchSchedule, vm.schedule, "Resuming batch schedule", "Batch schedule resumed");
            vm.schedule.state = 'Active';
        };

        vm.scheduleBatch = function () {
            doActionOnSchedule(vm.batchReportSvc.scheduleBatch, vm.schedule, "Scheduling batch", "Batch scheduled successfully");
        };

        vm.saveSchedule = function () {
            // if (vm.isNewSchedule)

            doActionOnSchedule(vm.batchReportSvc.persistSchedule,
                vm.schedule,
                "Saving schedule...",
                "Batch saved successfully");
            // else
            //  doActionOnSchedule(vm.batchReportSvc.persistSchedule, vm.schedule, "Updating schedule...", "Batch schedule saved successfully");
        };

        vm.isScheduleValid = function () {
            if (vm.schedule.scheduleName.length === 0) return false;
        };

        vm.hasSchedule = function () {
            return angular.isDefined(vm.schedule.scheduleName) && vm.schedule.scheduleName.length > 0 || angular.isDefined(vm.schedule.event);
        };

        function doActionOnSchedule(action, obj, actionMessage, successMessage) {

            if (angular.isDefined(obj.event)) {
                vm.alertsSvc.clearAlerts();
                // vm.alertsSvc.clearAndSaving();

                vm.alertsSvc.addNew("info", "", actionMessage);

                if (Array.isArray(obj.event.weekDays)) {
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
                    case "Period":
                        obj.periodType = obj.specificPeriodType;
                        break;
                    default:
                        obj.periodType = null;
                        break;
                }

                var promise = action(obj);
                promise.then(function (response) {
                    if (response.successful === false) {
                        vm.alertsSvc.clearAndError("Batch Schedule", null);
                    } else {
                        vm.alertsSvc.clearAlerts();
                        vm.alertsSvc.addNew("saved", "", successMessage);
                    }
                }).catch(function (response) {
                    vm.alertsSvc.clearAndError("Batch Schedule", null);
                });
            }

        }


        // VALIDATION
        $scope.$watch('adminForm.$valid', function (value) {
            if (!angular.isUndefined(value)) {
                vm.batchReportSvc.validationContext.adminForm = value;

                //Force the field validation
                if (vm.batchReportSvc.validationContext.persistTabErrors) {
                    vm.validationSvc.setFormDirty($scope.adminForm);
                }
            }
        });

        $scope.$on("manualValidation", function (event, data) {
            vm.validationSvc.setFormDirty($scope.adminForm);
        });

        function updateFiltersWithCriteria() {

            var filterSelections = vm.selectedReport.selectedFilters;
            if (filterSelections.filters === undefined || filterSelections.filters.length === 0) {
                return;
            }

            // should do this strip in the server side. (or when saving criterias, don't save empty)
            filterSelections.filters = _.filter(filterSelections.filters, function (filter) {
                return filter.reportFilterItems.length > 0;
            });

            _.map(vm.selectedReport.filters.filters,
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
            _.each(vm.selectedReport.filters.filters,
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
            vm.selectedReport.filters.filters = vm.reportSvc.replaceAndFilterSelected(vm.selectedReport.filters.filters);
        }
    }

})();
