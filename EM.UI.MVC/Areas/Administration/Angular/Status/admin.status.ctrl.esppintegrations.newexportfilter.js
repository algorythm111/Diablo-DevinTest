(function () {
    'use strict';
    angular.module("admin.status").controller("newEsppExportFilterController", ctrl);


    ctrl.$inject = ["$scope", "statusGateway", "$uibModalInstance", "$q", "$location", "uiAlertsService", "$window", "$state", "$stateParams", "modalAlertService", "filterConfig", "modalPageName", "defaultConfiguration"];
    function ctrl($scope, statusGateway, $uibModalInstance, $q, $location, uiAlertsService, $window, $state, $stateParams, modalAlertService, filterConfig, modalPageName, defaultConfiguration) {
        const semiMonthlyId = "Semimonthly";

        modalAlertService.clearAlerts();

        var me = this;
        me.lists = {};
        me.filtersChecked = [];
        me.initialized = true;
        me.gateway = statusGateway;
        me.connectorCompanyId = 0;
        me.modalPageName = modalPageName;
        me.exportFileStartRange = null;
        me.exportFileEndRange = null;
        me.dayLabel = 'DAY';
        me.dayLabel2 = null;

        me.save = function () {
            modalAlertService.clearAlerts();
            var alert = { type: "danger", message: "There are missing fields required for save. See field(s) indicated below." };

            // validate before saving
            var activeForm = $scope.esppConfigForm;
            if (activeForm.$invalid) {
                modalAlertService.addNewAlert(alert);
                return;
            }

            if (me.filterConfig.startTime == null) {
                modalAlertService.addNewAlert({ type: "danger", message: "Start Time is a required field." });
                return;
            }

            if (me.filterConfig.useDateRangeLookback && (me.filterConfig.lookBackDate == null || me.filterConfig.lookBackTime == null)) {
                modalAlertService.addNewAlert({ type: "danger", message: "Lookback Date & Time is required when you have 'Use Date Range Lookback' checked." });
                return;
            }

            if (me.exportFileStartRange != null && me.exportFileEndRange != null) {
                var setTime = moment(moment(me.filterConfig.startTime).format("hh:mm a"), "hh:mm a");
                var beforeTime = moment(moment(me.exportFileStartRange).format("hh:mm a"), "hh:mm a");
                var afterTime = moment(moment(me.exportFileEndRange).format("hh:mm a"), "hh:mm a");
                if (setTime.isBefore(beforeTime) || setTime.isAfter(afterTime)) {
                    modalAlertService.addNewAlert({ type: "danger", message: "Start Time should be between " + moment(me.exportFileStartRange).format("hh:mm a") + " and " + moment(me.exportFileEndRange).format("hh:mm a") });
                    return;
                }
            } else {
                modalAlertService.addNewAlert({ type: "danger", message: "There is no export schedule configured for the connector nor the connector company." });
                return;
            }

            var saveItem = me.translateFilterConfigForSave(me.filterConfig);
            $uibModalInstance.close(saveItem);
        };

        me.cancel = function () {
            $uibModalInstance.dismiss();
        }

        me.translateFilterConfigForSave = function (saveItem) {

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

            saveItem.scheduleType = me.filterConfig.scheduleType.id;
            saveItem.scheduleDay = me.filterConfig.scheduleDay.id + ';' + me.filterConfig.scheduleDay2.id;

            return saveItem;
        };

        me.checkFilter = function () {
            // Enforce which filters can be checked together.
            // 'E' cannot be combined with any other filter
            // 'Z' cannot be combined with any other filter
            // 'C', 'R', 'S' can be combined in any combination.
            // me.filterConfig.filter contains the current filters checked in the multiselect.
            // me.filtersChecked contains the filters from the last time this function was called.
            if (me.filterConfig.filter.length > 1) {
                var justChecked = me.filterConfig.filter.filter(function (f) { return me.filtersChecked.indexOf(f) < 0; });
                if (justChecked.length > 0) {
                    if (justChecked.some(function (f) { return f.id === 'E'; })) {
                        me.filterConfig.filter = justChecked.filter(function (f) { return f.id === 'E'; });
                    }
                    else if (justChecked.some(function (f) { return f.id === 'Z'; })) {
                        me.filterConfig.filter = justChecked.filter(function (f) { return f.id === 'Z'; });
                    }
                    else {
                        me.filterConfig.filter = me.filterConfig.filter.filter(function (f) { return f.id !== 'E' && f.id !== 'Z'; });
                    }
                }
            }
            me.filtersChecked = me.filterConfig.filter.slice();
        }

        me.onScheduleTypeChange = function () {
            me.lists.scheduleDayList = me.buildScheduleDayList(me.filterConfig.scheduleType);
        };

        // only TXT is avail for Type I && S, Type II has both TXT & CSV formats avail
        me.onFilterTypeChange = function () {
            //if (me.filterConfig.type === "I" || me.filterConfig.type === "S") {
            if (me.filterConfig.type === "S") {
                me.lists.formatList = [
                    { id: "TXT", label: "TXT" }
                ];
                me.filterConfig.format = "TXT";
            } else {
                me.lists.formatList = [
                    { id: "TXT", label: "TXT" },
                    { id: "CSV", label: "CSV" }
                ];
            }
        }

        // builds the correct list to show for the Day based on Schedule type selected
        me.buildScheduleDayList = function (scheduleType) {
            var dayList = [];
            me.dayLabel = '';
            me.dayLabel2 = '';

            if (!scheduleType) {
                return dayList;
            }

            if (scheduleType && (scheduleType === "Weekly" || scheduleType === "Bi-weekly")) {
                me.dayLabel = 'DAY';
                dayList = [
                    { id: "Sunday", label: "Sunday" },
                    { id: "Monday", label: "Monday" },
                    { id: "Tuesday", label: "Tuesday" },
                    { id: "Wednesday", label: "Wednesday" },
                    { id: "Thursday", label: "Thursday" },
                    { id: "Friday", label: "Friday" },
                    { id: "Saturday", label: "Saturday" }
                ];
            } else if (scheduleType && ("Monthly" === scheduleType || "Quarterly" === scheduleType)) {
                me.dayLabel = 'DAY';
                dayList.push({ id: 'First|weekday', label: 'First Weekday' });
                dayList.push({ id: 'Last|day', label: 'Last Day' });
                dayList.push({ id: 'Last|weekday', label: 'Last Weekday' });
                for (var i = 1; i < 32; i++) {
                    dayList.push({ id: i.toString(), label: i });
                }
            } else if (scheduleType && "Daily" === scheduleType) {
                me.dayLabel = 'DAYS';
                dayList = [
                    { id: "Every day", label: "Everyday" },
                    { id: "Weekdays", label: "Weekdays" }
                ];
            } else if (scheduleType && "Prior to Purchase Date" === scheduleType) {
                me.dayLabel = 'BUSINESS DAYS';
                for (var i = 1; i < 21; i++) {
                    dayList.push({ id: i.toString(), label: i });
                }
            } else if (scheduleType === semiMonthlyId) {
                me.dayLabel = "DAY 1";
                me.dayLabel2 = "DAY 2";
                dayList = [
                    { id: "First|weekday", label: "First Weekday" },
                    { id: "Last|weekday", label: "Last Weekday" },
                    { id: "First|day", label: "First Day" },
                    { id: "Last|day", label: "Last Day" }
                ];
                for (var i = 1; i < 32; i++) {
                    dayList.push({ id: i.toString(), label: i });
                }
            }

            return dayList;
        }

        // define the ids in the DDLs
        me.lists.typeList = [
            { id: "I", label: "Enrollment Type I" },
            { id: "II", label: "Enrollment Type II" },
            { id: "S", label: "Standard" }
        ];

        me.lists.filterList = [
            { id: "E", label: "Active Enrollments" },
            { id: "Z", label: "New Enrollments" },
            { id: "S", label: "Changed Elections" },
            { id: "C", label: "Withdraw with Purchase" },
            { id: "R", label: "Withdraw with Refund" }
        ];

        me.lists.siteIDList = [];

        me.lists.formatList = [
            { id: "TXT", label: "TXT" },
            { id: "CSV", label: "CSV" }
        ];

        me.lists.scheduleTypeList = [
            { id: "Daily", label: "Daily" },
            { id: "Weekly", label: "Weekly" },
            { id: "Bi-weekly", label: "Bi-weekly" },
            { id: semiMonthlyId, label: "Bi-Monthly" },
            { id: "Monthly", label: "Monthly" },
            { id: "Quarterly", label: "Quarterly" },
            { id: "Enrollment Window Close", label: "Enrollment Window Close" },
            { id: "Prior to Purchase Date", label: "Prior to Purchase Date" }
        ];

        me.getScheduleTypeList_Daily = function () {
            return {
                id: "Daily",
                label: "Daily",
                dayLabel1: "DAYS",
                dayLabel2: null,
                valueRequired: true,
                values: [
                    { id: "Every day", label: "Everyday" },
                    { id: "Weekdays", label: "Weekdays" }
                ]
            };
        };

        me.getScheduleTypeList_Weekly = function () {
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
                ]
            };
        };

        me.getScheduleTypeList_BiWeekly = function () {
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
                ]
            };
        };

        me.getScheduleTypeList_BiMonthly = function () {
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
                ]
            };

            for (var i = 1; i < 32; i++) {
                dayList.values.push({ id: i.toString(), label: i });
            }

            return dayList;
        };

        me.getScheduleTypeList_Monthly = function () {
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
                ]
            };

            for (var i = 1; i < 32; i++) {
                dayList.values.push({ id: i.toString(), label: i });
            }

            return dayList;
        };

        me.getScheduleTypeList_Quartlery = function () {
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
                ]
            };

            for (var i = 1; i < 32; i++) {
                dayList.values.push({ id: i.toString(), label: i });
            }

            return dayList;
        };

        me.getScheduleTypeList_EnrollmentWindowClose = function () {
            return {
                id: "Enrollment Window Close",
                label: "Enrollment Window Close",
                dayLabel1: null,
                dayLabel2: null,
                valueRequired: false,
                values: null
            };
        };

        me.getScheduleTypeList_PriorToPurchaseDate = function () {
            var dayList = {
                id: "Prior to Purchase Date",
                label: "Prior to Purchase Date",
                dayLabel1: "BUSINESS DAYS",
                dayLabel2: null,
                valueRequired: true,
                values: []
            };

            for (var i = 1; i < 21; i++) {
                dayList.values.push({ id: i.toString(), label: i });
            }

            return dayList;
        };

        // Set scheduleTypeListImp property
        me.lists.scheduleTypeListImp = function () {
            var schedules = [];
            schedules.push(me.getScheduleTypeList_Daily());
            schedules.push(me.getScheduleTypeList_Weekly());
            schedules.push(me.getScheduleTypeList_BiWeekly());
            schedules.push(me.getScheduleTypeList_BiMonthly());
            schedules.push(me.getScheduleTypeList_Monthly());
            schedules.push(me.getScheduleTypeList_Quartlery());
            schedules.push(me.getScheduleTypeList_EnrollmentWindowClose());
            schedules.push(me.getScheduleTypeList_PriorToPurchaseDate());
            return schedules;
        }();

        me.lists.scheduleDayList = [];

        me.lists.holidayProcessingList = [
            { id: "P", label: "Deliver on Previous Business Day" },
            { id: "N", label: "Deliver on Next Business Day" }
        ];

        // load the default data
        me.filterConfig = function (filterConfig, defaultConfiguration) {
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
                me.exportFileStartRange = defaultConfiguration.fileStartRange;
                me.exportFileEndRange = defaultConfiguration.fileEndRange;
                if (defaultConfiguration.allowedSiteIds) {
                    for (var k = 0; k < defaultConfiguration.allowedSiteIds.length; k++) {
                        me.lists.siteIDList.push({ id: defaultConfiguration.allowedSiteIds[k], label: "Payroll Site " + defaultConfiguration.allowedSiteIds[k] });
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
            filterConfig.scheduleType = me.lists.scheduleTypeListImp
                .filter(l => l.id === filterConfig.scheduleType)[0];

            // Set values from values array, if any are defined
            if (filterConfig.scheduleType !== undefined && filterConfig.scheduleType.values) {
                var values = filterConfig.scheduleDay.split(';');

                filterConfig.scheduleDay = filterConfig.scheduleType
                    .values.filter(v => v.id === values[0])[0];

                if (values[1] !== undefined && values[1]) {
                    filterConfig.scheduleDay2 = filterConfig.scheduleType
                        .values.filter(v => v.id === values[1])[0];
                }
            }

            return filterConfig;
        }(filterConfig, defaultConfiguration);

        me.onScheduleTypeChange();
        me.onFilterTypeChange();
    }
})();