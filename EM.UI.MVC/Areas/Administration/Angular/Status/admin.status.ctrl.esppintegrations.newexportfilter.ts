(function () {
    angular.module("admin.status").controller("newEsppExportFilterController", ctrl);


    ctrl.$inject = ["$scope", "statusGateway", "$uibModalInstance", "$q", "$location", "uiAlertsService", "$window", "$state", "$stateParams", "modalAlertService", "filterConfig", "modalPageName", "defaultConfiguration"];
    function ctrl($scope, statusGateway, $uibModalInstance, $q, $location, uiAlertsService, $window, $state, $stateParams, modalAlertService, filterConfig, modalPageName, defaultConfiguration) {
        modalAlertService.clearAlerts();

        var vm = this;
        vm.lists = {};
        vm.filtersChecked = [];
        vm.initialized = true;
        vm.gateway = statusGateway;
        vm.connectorCompanyId = 0;
        vm.modalPageName = modalPageName;
        vm.exportFileStartRange = null;
        vm.exportFileEndRange = null;

        vm.save = function () {
            modalAlertService.clearAlerts();
            var alert = { type: "danger", message: "There are missing fields required for save. See field(s) indicated below." };

            // validate before saving
            var activeForm = $scope.esppConfigForm;
            if (activeForm.$invalid) {
                modalAlertService.addNewAlert(alert);
                return;
            }

            if (vm.filterConfig.startTime == null) {
                modalAlertService.addNewAlert({ type: "danger", message: "Start Time is a required field." });
                return;
            }

            if (vm.filterConfig.fileName && !vm.validateFileNameTemplate()) {
                modalAlertService.addNewAlert({ type: "danger", message: "File Name Template must include a name with an extension." });
                return;
            }

            if (vm.filterConfig.useDateRangeLookback && (vm.filterConfig.lookBackDate == null || vm.filterConfig.lookBackTime == null)) {
                modalAlertService.addNewAlert({ type: "danger", message: "Lookback Date & Time is required when you have 'Use Date Range Lookback' checked." });
                return;
            }

            if (vm.exportFileStartRange != null && vm.exportFileEndRange != null) {
                var setTime = moment(moment(vm.filterConfig.startTime).format("hh:mm a"), "hh:mm a");
                var beforeTime = moment(moment(vm.exportFileStartRange).format("hh:mm a"), "hh:mm a");
                var afterTime = moment(moment(vm.exportFileEndRange).format("hh:mm a"), "hh:mm a");
                if (setTime.isBefore(beforeTime) || setTime.isAfter(afterTime)) {
                    modalAlertService.addNewAlert({ type: "danger", message: "Start Time should be between " + moment(vm.exportFileStartRange).format("hh:mm a") + " and " + moment(vm.exportFileEndRange).format("hh:mm a") });
                    return;
                }
            } else {
                modalAlertService.addNewAlert({ type: "danger", message: "There is no export schedule configured for the connector nor the connector company." });
                return;
            }

            if (!vm.filterConfig.scheduleType.validateDateSelection(vm.filterConfig)) {
                modalAlertService.addNewAlert({ type: "danger", message: "The date selection is invalid for the selected schedule." });
                return;
            }

            var saveItem = vm.translateFilterConfigForSave(vm.filterConfig);
            $uibModalInstance.close(saveItem);
        };

        vm.cancel = function () {
            $uibModalInstance.dismiss();
        };

        vm.validateFileNameTemplate = function () {
            const regex = /^[^\\\/:*?"<>|]+\.[^\\\/:*?"<>|]+$/;
            const templateWithoutPlaceholders = vm.filterConfig.fileName.replace(/%[^%]+%/g, 'placeholder');
            return regex.test(templateWithoutPlaceholders);
        };

        vm.translateFilterConfigForSave = function (saveItem) {

            // siteID
            var translatedSiteId = [];
            saveItem.siteID.forEach(function (item) {
                if (item.id != undefined) {
                    translatedSiteId.push(item.id.toString());
                } else {
                    translatedSiteId.push(item.toString());
                }
            });
            saveItem.siteID = translatedSiteId;

            if (saveItem.scheduleType && saveItem.scheduleType === "Enrollment Window Close") {
                saveItem.scheduleDay = null;
            }

            saveItem.startDateTime = saveItem.startDate;
            saveItem.startDateTime.setHours(saveItem.startTime.getHours());
            saveItem.startDateTime.setMinutes(saveItem.startTime.getMinutes());
            saveItem.startDateTime = moment(saveItem.startDateTime);
            saveItem.startDateTime = saveItem.startDateTime.format("MMM DD YYYY HH:mm");
            saveItem.startDate = null;
            saveItem.startTime = null;

            // header/footer
            saveItem.headerFooter = saveItem.headerFooter ? "Y" : "N";

            if (saveItem.useDateRangeLookback && saveItem.lookBackDate && saveItem.lookBackTime) {
                saveItem.lookBackDateTime = saveItem.lookBackDate;
                saveItem.lookBackDateTime.setHours(saveItem.lookBackTime.getHours());
                saveItem.lookBackDateTime.setMinutes(saveItem.lookBackTime.getMinutes());
                saveItem.lookBackDateTime = moment(saveItem.lookBackDateTime);
                saveItem.lookBackDateTime = saveItem.lookBackDateTime.format("MMM DD YYYY HH:mm");
                saveItem.lookBackDate = null;
                saveItem.lookBackTime = null;
            } else {
                saveItem.lookBackDateTime = null;
            }

            saveItem.useDateRangeLookback = saveItem.useDateRangeLookback ? "Y" : "N";

            // Filter
            var translatedFilter = [];
            saveItem.filter.forEach(function (item) {
                if (item.id != undefined) {
                    translatedFilter.push(item.id.toString());
                } else {
                    translatedFilter.push(item.toString());
                }
            });
            saveItem.filter = translatedFilter;

            // Order matters here as the object vm is the same as
            // saveItem and setting saveItem.scheduleType before this
            // if block loses data about scheduleType properties.
            if (vm.filterConfig.scheduleType.dayLabel2 === null) {
                if (vm.filterConfig.scheduleDay === undefined || vm.filterConfig.scheduleDay === null) {
                    saveItem.scheduleDay = null;
                }
                else {
                    saveItem.scheduleDay = vm.filterConfig.scheduleDay.id;
                }
            }
            else {
                saveItem.scheduleDay = vm.filterConfig.scheduleDay.id + ';' + vm.filterConfig.scheduleDay2.id;
            }
            saveItem.scheduleType = vm.filterConfig.scheduleType.id;

            return saveItem;
        };

        vm.checkFilter = function () {
            // Enforce which filters can be checked together.
            // 'E' cannot be combined with any other filter except with 'I'
            // 'Z' cannot be combined with any other filter except with 'I'
            // 'C', 'R', 'S', 'I' can be combined in any combination.
            // 'K' cannot be combined with any other filter
            // vm.filterConfig.filter contains the current filters checked in the multiselect.
            // vm.filtersChecked contains the filters from the last time this function was called.
            if (vm.filterConfig.filter.length > 1) {
                var justChecked = vm.filterConfig.filter.filter(function (f) { return vm.filtersChecked.indexOf(f) < 0; });
                if (justChecked.length > 0) {
                    if (justChecked.some(function (f) { return f.id === 'K'; })) {
                        vm.filterConfig.filter = justChecked.filter(function (f) { return f.id === 'K'; });
                    }
                    else if (justChecked.some(function (f) { return f.id === 'I'; })) {
                        vm.filterConfig.filter = vm.getAllowedFilterCombinations(vm.filterConfig.filter, vm.filterConfig.filter);
                    }
                    else {
                        vm.filterConfig.filter = vm.getAllowedFilterCombinations(vm.filterConfig.filter, justChecked);
                    }
                }
            }
            vm.filtersChecked = vm.filterConfig.filter.slice();
        };

        vm.getAllowedFilterCombinations = function (currentFilters, filterToCheck) {
            var filterCombinations = currentFilters;
            if (filterToCheck.some(function (f) { return f.id === 'E'; })) {
                filterCombinations = currentFilters.filter(function (f) { return f.id === 'E' || f.id === 'I'; });
            }
            else if (filterToCheck.some(function (f) { return f.id === 'Z'; })) {
                filterCombinations = currentFilters.filter(function (f) { return f.id === 'Z' || f.id === 'I'; });
            }
            else {
                filterCombinations = currentFilters.filter(function (f) { return f.id !== 'E' && f.id !== 'Z' && f.id !== 'K'; });
            }
            return filterCombinations;
        };

        // only TXT is avail for S, Type I and II has both TXT & CSV formats avail
        vm.onFilterTypeChange = function () {
            if (vm.filterConfig.type === "S") {
                vm.lists.formatList = [
                    { id: "TXT", label: "TXT" }
                ];
                vm.filterConfig.format = "TXT";

                vm.lists.filterList = [
                    { id: "E", label: "Active Enrollments" },
                    { id: "Z", label: "New Enrollments" },
                    { id: "S", label: "Changed Elections" },
                    { id: "C", label: "Withdraw with Purchase" },
                    { id: "R", label: "Withdraw with Refund" },
                    { id: "I", label: "Ineligible Participants" },
                    { id: "K", label: "25K Limit Reached" }
                ];

            } else {
                vm.lists.formatList = [
                    { id: "TXT", label: "TXT" },
                    { id: "CSV", label: "CSV" }
                ];

                if (vm.filterConfig.type === "I") {
                    vm.lists.filterList = [
                        { id: "E", label: "Active Enrollments" },
                        { id: "Z", label: "New Enrollments" },
                        { id: "S", label: "Changed Elections" },
                        { id: "C", label: "Withdraw with Purchase" },
                        { id: "R", label: "Withdraw with Refund" }
                    ];
                } else {
                    vm.lists.filterList = [
                        { id: "E", label: "Active Enrollments" },
                        { id: "Z", label: "New Enrollments" },
                        { id: "S", label: "Changed Elections" },
                        { id: "C", label: "Withdraw with Purchase" },
                        { id: "R", label: "Withdraw with Refund" },
                        { id: "I", label: "Ineligible Participants" }
                    ];
                }
            }
        };

        // define the ids in the DDLs
        vm.lists.typeList = [
            { id: "I", label: "Enrollment Type I" },
            { id: "II", label: "Enrollment Type II" },
            { id: "S", label: "Standard" }
        ];

        vm.lists.filterList = [
            { id: "E", label: "Active Enrollments" },
            { id: "Z", label: "New Enrollments" },
            { id: "S", label: "Changed Elections" },
            { id: "C", label: "Withdraw with Purchase" },
            { id: "R", label: "Withdraw with Refund" },
            { id: "I", label: "Ineligible Participants" }
        ];

        vm.lists.siteIDList = [];

        vm.lists.formatList = [
            { id: "TXT", label: "TXT" },
            { id: "CSV", label: "CSV" }
        ];

        vm.noValidate = function (obj) { return true; };

        vm.getScheduleTypeList_Daily = function () {
            return {
                id: "Daily",
                label: "Daily",
                dayLabel1: "DAYS",
                dayLabel2: null,
                valueRequired: true,
                values: [
                    { id: "Every day", label: "Everyday" },
                    { id: "Weekdays", label: "Weekdays" }
                ],
                validateDateSelection: vm.noValidate
            };
        };

        vm.getScheduleTypeList_Weekly = function () {
            return {
                id: "Weekly",
                label: "Weekly",
                dayLabel1: "DAY",
                dayLabel2: null,
                valueRequired: true,
                values: [
                    { id: "Sunday", label: "Sunday" },
                    { id: "Monday", label: "Monday" },
                    { id: "Tuesday", label: "Tuesday" },
                    { id: "Wednesday", label: "Wednesday" },
                    { id: "Thursday", label: "Thursday" },
                    { id: "Friday", label: "Friday" },
                    { id: "Saturday", label: "Saturday" }
                ],
                validateDateSelection: vm.noValidate
            };
        };

        vm.getScheduleTypeList_BiWeekly = function () {
            return {
                id: "Bi-weekly",
                label: "Bi-weekly",
                dayLabel1: "DAY",
                dayLabel2: null,
                valueRequired: true,
                values: [
                    { id: "Sunday", label: "Sunday" },
                    { id: "Monday", label: "Monday" },
                    { id: "Tuesday", label: "Tuesday" },
                    { id: "Wednesday", label: "Wednesday" },
                    { id: "Thursday", label: "Thursday" },
                    { id: "Friday", label: "Friday" },
                    { id: "Saturday", label: "Saturday" }
                ],
                validateDateSelection: vm.noValidate
            };
        };

        vm.getScheduleTypeList_BiMonthly = function () {
            var dayList = {
                id: "Semimonthly",
                label: "Bi-Monthly",
                dayLabel1: "Day 1",
                dayLabel2: "Day 2",
                valueRequired: true,
                values: [
                    { id: "First|weekday", label: "First Weekday" },
                    { id: "Last|weekday", label: "Last Weekday" },
                    { id: "First|day", label: "First Day" },
                    { id: "Last|day", label: "Last Day" }
                ],
                validateDateSelection: function (filterConfig) {
                    return filterConfig.scheduleDay.id !== filterConfig.scheduleDay2.id;
                }
            };

            for (var i = 1; i < 32; i++) {
                dayList.values.push({ id: i.toString(), label: i.toString() });
            }

            return dayList;
        };

        vm.getScheduleTypeList_Monthly = function () {
            var dayList = {
                id: "Monthly",
                label: "Monthly",
                dayLabel1: "DAY",
                dayLabel2: null,
                valueRequired: true,
                values: [
                    { id: 'First|weekday', label: 'First Weekday' },
                    { id: 'Last|day', label: 'Last Day' },
                    { id: 'Last|weekday', label: 'Last Weekday' }
                ],
                validateDateSelection: vm.noValidate
            };

            for (var i = 1; i < 32; i++) {
                dayList.values.push({ id: i.toString(), label: i.toString() });
            }

            return dayList;
        };

        vm.getScheduleTypeList_Quartlery = function () {
            var dayList = {
                id: "Quarterly",
                label: "Quarterly",
                dayLabel1: "DAY",
                dayLabel2: null,
                valueRequired: false,
                values: [
                    { id: 'First|weekday', label: 'First Weekday' },
                    { id: 'Last|day', label: 'Last Day' },
                    { id: 'Last|weekday', label: 'Last Weekday' }
                ],
                validateDateSelection: vm.noValidate
            };

            for (var i = 1; i < 32; i++) {
                dayList.values.push({ id: i.toString(), label: i.toString() });
            }

            return dayList;
        };

        vm.getScheduleTypeList_EnrollmentWindowClose = function () {
            return {
                id: "Enrollment Window Close",
                label: "Enrollment Window Close",
                dayLabel1: null,
                dayLabel2: null,
                valueRequired: false,
                values: null,
                validateDateSelection: vm.noValidate
            };
        };

        vm.getScheduleTypeList_PriorToPurchaseDate = function () {
            var dayList = {
                id: "Prior to Purchase Date",
                label: "Prior to Purchase Date",
                dayLabel1: "BUSINESS DAYS",
                dayLabel2: null,
                valueRequired: true,
                values: [],
                validateDateSelection: vm.noValidate
            };

            for (var i = 1; i < 21; i++) {
                dayList.values.push({ id: i.toString(), label: i });
            }

            return dayList;
        };

        // Set scheduleTypeList property
        vm.lists.scheduleTypeList = function () {
            var schedules = [];
            schedules.push(vm.getScheduleTypeList_Daily());
            schedules.push(vm.getScheduleTypeList_Weekly());
            schedules.push(vm.getScheduleTypeList_BiWeekly());
            schedules.push(vm.getScheduleTypeList_BiMonthly());
            schedules.push(vm.getScheduleTypeList_Monthly());
            schedules.push(vm.getScheduleTypeList_Quartlery());
            schedules.push(vm.getScheduleTypeList_EnrollmentWindowClose());
            schedules.push(vm.getScheduleTypeList_PriorToPurchaseDate());
            return schedules;
        }();

        vm.lists.holidayProcessingList = [
            { id: "P", label: "Deliver on Previous Business Day" },
            { id: "N", label: "Deliver on Next Business Day" }
        ];

        // load the default data
        vm.filterConfig = function (filterConfig, defaultConfiguration) {
            var siteConvert = [];
            if (filterConfig && filterConfig.siteID) {
                for (var i = 0; i < filterConfig.siteID.length; i++) {
                    siteConvert.push({ id: filterConfig.siteID[i] });
                }
            }
            if (filterConfig && !filterConfig.startDateTime) {
                filterConfig.startDate = new Date();
                filterConfig.startTime = defaultConfiguration && defaultConfiguration.fileStartRange != null ? new Date(defaultConfiguration.fileStartRange) : filterConfig.startDate;
            }
            else if (filterConfig && filterConfig.startDateTime) {
                filterConfig.startDate = new Date(filterConfig.startDateTime);
                filterConfig.startTime = new Date(filterConfig.startDateTime);
            }

            if (filterConfig && filterConfig.lookBackDateTime) {
                filterConfig.lookBackDate = new Date(filterConfig.lookBackDateTime);
                filterConfig.lookBackTime = new Date(filterConfig.lookBackDateTime);
            }

            if (defaultConfiguration) {
                vm.exportFileStartRange = defaultConfiguration.fileStartRange;
                vm.exportFileEndRange = defaultConfiguration.fileEndRange;
                if (defaultConfiguration.allowedSiteIds) {
                    for (var k = 0; k < defaultConfiguration.allowedSiteIds.length; k++) {
                        vm.lists.siteIDList.push({ id: defaultConfiguration.allowedSiteIds[k], label: "Payroll Site " + defaultConfiguration.allowedSiteIds[k] });
                    }
                }

            }

            filterConfig.siteID = siteConvert;
            filterConfig.headerFooter = (filterConfig.headerFooter == "Y") ? true : false;
            filterConfig.useDateRangeLookback = (filterConfig.useDateRangeLookback == "Y") ? true : false;
            filterConfig.holidayProcessing = 'N'; // This does not seem to be used anywhere. Default to 'N' for now and hide it from the UI.

            var filterConvert = [];
            if (filterConfig && filterConfig.filter) {
                for (var j = 0; j < filterConfig.filter.length; j++) {
                    filterConvert.push({ id: filterConfig.filter[j] });
                }
            }
            filterConfig.filter = filterConvert;

            // Map schedule type to data model
            if (filterConfig.scheduleType !== undefined && filterConfig.scheduleType) {
                filterConfig.scheduleType = vm.lists.scheduleTypeList
                    .filter(function (l) { return l.id === filterConfig.scheduleType; })[0];
            }

            // Set values from values array, if any are defined
            if (filterConfig.scheduleType !== undefined && filterConfig.scheduleType.values) {
                var values = filterConfig.scheduleDay.split(';');

                // Set first day
                filterConfig.scheduleDay = filterConfig.scheduleType
                    .values
                    .filter(function (v) { return v.id === values[0]; })[0];

                // Set second day if defined
                if (values[1] !== undefined && values[1]) {
                    filterConfig.scheduleDay2 = filterConfig.scheduleType
                        .values
                        .filter(function (v) { return v.id === values[1]; })[0];
                }
            }

            return filterConfig;
        }(filterConfig, defaultConfiguration);

        vm.onFilterTypeChange();
    }
})();