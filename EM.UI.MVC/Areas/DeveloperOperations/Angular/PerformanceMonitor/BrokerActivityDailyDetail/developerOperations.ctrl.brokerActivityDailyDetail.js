"use strict";
(function () {
    'use strict';
    angular.module("developeroperations").controller("developerOperationsBrokerActivityDailyDetailController", ctrlFn);
    ctrlFn.$inject = ["developeroperationsService", "$scope", "$q", "$timeout"];
    function ctrlFn(developeroperationsService, $scope, $q, $timeout) {
        var me = this;
        var developerOperationsService = developeroperationsService;
        me.date1 = (new Date());
        me.date2 = new Date((new Date()).setDate((new Date()).getDate() - 1));
        me.date3 = new Date((new Date()).setDate((new Date()).getDate() - 2));
        me.date4 = new Date((new Date()).setDate((new Date()).getDate() - 3));
        me.date5 = new Date((new Date()).setDate((new Date()).getDate() - 4));
        me.selectedBrokerNames = ["UBS"];
        me.brokerNames = [];
        me.getBrokerNames = function () {
            var brokerNamesfromDB = developerOperationsService.getBrokerNames();
            brokerNamesfromDB.then(function (result) {
                me.brokerNames = Object.values(result.data);
            });
        };
        me.getFormattedDate = function (date) {
            var year = date.getFullYear();
            var month = (1 + date.getMonth()).toString();
            month = month.length > 1 ? month : '0' + month;
            var day = date.getDate().toString();
            day = day.length > 1 ? day : '0' + day;
            return month + '/' + day + '/' + year;
        };
        me.getFormattedDateToDisplay = function (date) {
            var monthNames = [
                "Jan", "Feb", "Mar",
                "Apr", "May", "June", "July",
                "Aug", "Sept", "Oct",
                "Nov", "Dec"
            ];
            var day = date.getDate();
            var monthIndex = date.getMonth();
            var year = date.getFullYear();
            return day + ' ' + monthNames[monthIndex] + ' ' + year;
        };
        me.initializeDatesArray = function () {
            me.dates = [];
            me.selectedDates.forEach(function (selectedDates) {
                if (selectedDates != null) {
                    var displayNameData = {
                        displayName: me.getFormattedDateToDisplay(selectedDates),
                        dataName: me.getFormattedDate(selectedDates),
                    };
                    me.dates.push(displayNameData);
                }
            });
        };
        me.xValues = ["14:00", "14:05", "14:10", "14:15", "14:20", "14:25", "14:30", "14:35", "14:40", "14:45", "14:50", "14:55", "15:00", "15:05", "15:10", "15:15", "15:20", "15:25", "15:30", "15:35", "15:40", "15:45", "15:50", "15:55", "16:00", "16:05", "16:10", "16:15", "16:20", "16:25", "16:30", "16:35", "16:40", "16:45", "16:50", "16:55", "17:00", "17:05", "17:10", "17:15", "17:20", "17:25", "17:30", "17:35", "17:40", "17:45", "17:50", "17:55", "18:00", "18:05", "18:10", "18:15", "18:20", "18:25", "18:30", "18:35", "18:40", "18:45", "18:50", "18:55", "19:00", "19:05", "19:10", "19:15", "19:20", "19:25", "19:30", "19:35", "19:40", "19:45", "19:50", "19:55", "20:00"];
        me.dailySummary = [];
        me.initializeData = function () {
            me.data = [];
            me.dates.forEach(function (dates) {
                var datesData = {
                    key: dates.displayName,
                    secretKey: dates.dataName,
                    values: []
                };
                me.xValues.forEach(function (timeSegment, index) {
                    datesData.values.push({
                        timeSegment: timeSegment,
                        x: index,
                        y: 0
                    });
                });
                me.data.push(datesData);
            });
        };
        me.inProgress = false;
        me.getData = function () {
            me.selectedDates = [me.date1, me.date2, me.date3, me.date4, me.date5];
            me.initializeDatesArray();
            me.inProgress = true;
            me.initializeData();
            var dataPromiseBrokerActivityDailyDetail = developerOperationsService.getBrokerActivityDailyDetail(1, me.selectedBrokerNames, me.selectedDates);
            dataPromiseBrokerActivityDailyDetail.then(function (result) {
                result.data.forEach(function (detail) {
                    var detailTimeSegment = detail.timeSegment.slice(0, 10);
                    // DEBT: explicit any, unknown
                    var datesData = _.findWhere(me.data, { secretKey: detailTimeSegment });
                    if (datesData) {
                        var timeSegment = detail.timeSegment.slice(11, 16);
                        if (me.xValues.indexOf(timeSegment) >= 0) {
                            datesData.values[me.xValues.indexOf(timeSegment)].y = detail.queueLength;
                            datesData.values[me.xValues.indexOf(timeSegment)].display = {
                                y: datesData.values[me.xValues.indexOf(timeSegment).y]
                            };
                        }
                    }
                });
            });
            dataPromiseBrokerActivityDailyDetail.finally(function () {
                me.inProgress = false;
            });
        };
        me.getBrokerNames();
        me.getData();
        var colors = ["#E74C3C", "#3498DB", "#2ECC71", "#F39C12", "#7F8C8D"];
        me.options = {
            chart: {
                color: function (d, i) {
                    return (d.data && d.data.color) || colors[i % colors.length];
                },
                type: "lineChart",
                height: 600,
                margin: {
                    top: 20,
                    right: 20,
                    bottom: 50,
                    left: 65
                },
                x: function (d) { return d.x; },
                y: function (d) { return d.y; },
                duration: 300,
                useInteractiveGuideline: true,
                clipVoronoi: false,
                xAxis: {
                    axisLabel: 'Time',
                    tickFormat: function (d) {
                        return me.xValues[d];
                    }
                },
                yAxis: {
                    axisLabel: 'Queue Length'
                }
            }
        };
    }
})();
//# sourceMappingURL=developerOperations.ctrl.brokerActivityDailyDetail.js.map