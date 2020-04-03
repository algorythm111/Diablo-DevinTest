"use strict";
(function () {
    'use strict';
    angular.module("developeroperations").controller("developerOperationsDailyGraphsController", ctrlFn);
    ctrlFn.$inject = ["developeroperationsService", "$scope", "$q", "$timeout"];
    function ctrlFn(developeroperationsService, $scope, $q, $timeout) {
        var me = this;
        var developerOperationsService = developeroperationsService;
        var datesList = [];
        var selectedDates = [];
        // DEBT: union type, dynamic assignment
        var rbtEventTypeValue = 1;
        var rbtTimesegmentValue = "date";
        var chbAggrValue = false;
        me.actionList = [];
        me.datesList = [];
        me.selectedDates = [];
        me.endDate = null;
        me.selectedCompanyNames = ["UBS"];
        me.companyNames = [];
        me.getNewData = function () {
            me.getData();
        };
        me.getCompanyNames = function (rbtEventTypeValue) {
            me.selectedCompanyNames.length = 0;
            var companyNamesfromDB = developerOperationsService.getCompanyNames(rbtEventTypeValue);
            companyNamesfromDB.then(function (result) {
                me.companyNames = Object.values(result.data).sort();
                me.selectedCompanyNames.push(me.companyNames[0]);
            });
        };
        me.getFormattedDate = function (date) {
            var mm = date.getMonth() + 1;
            mm = (mm < 10) ? '0' + mm : mm;
            var dd = date.getDate();
            dd = (dd < 10) ? '0' + dd : dd;
            var yyyy = date.getFullYear();
            return mm + '/' + dd + '/' + yyyy;
        };
        var startdate = new Date((new Date()).setDate((new Date()).getDate() - 60));
        var fstartdate = me.getFormattedDate(startdate);
        me.selectedDates.push(startdate);
        me.datesList.push(fstartdate);
        me.datesListTextArea = me.datesList[0];
        me.addDate = function (date) {
            rbtTimesegmentValue = document.querySelector('input[name="rbt_timeSegment"]:checked').value;
            var sdate = me.getFormattedDate(me.date);
            if (me.datesList.indexOf(sdate) === -1) {
                selectedDates.push(me.date);
                datesList.push(sdate);
                var len = datesList.length;
            }
            if (len >= 2 && rbtTimesegmentValue === 'range') {
                me.datesList.length = 0;
                me.selectedDates.length = 0;
                me.endDate = null;
                if (datesList[0] < datesList[1]) {
                    me.datesList.push(datesList[0]);
                    me.datesListTextArea = 'StartDate:  ' + datesList[0] + '\n' + 'EndDate:    ' + datesList[1];
                    me.selectedDates.push(selectedDates[0]);
                    me.endDate = selectedDates[1];
                }
                else {
                    me.datesList.push(datesList[1]);
                    me.datesListTextArea = 'StartDate:  ' + datesList[1] + '\n' + 'EndDate:    ' + datesList[0];
                    me.selectedDates.push(selectedDates[1]);
                    me.endDate = selectedDates[0];
                }
            }
            else {
                me.datesList = datesList.slice(-len);
                me.datesListTextArea = (datesList.slice(-len)).join(',\t ');
                me.selectedDates = selectedDates.slice(-len);
            }
            if (len > 15) {
                alert("You selected " + len + " dates.\nA large amount of data reduces the visuality of the graph.");
            }
        };
        me.clearDatesList = function () {
            me.datesList = [];
            me.selectedDates = [];
            me.datesListTextArea = [];
            datesList = [];
            selectedDates = [];
            me.selectedDates = [];
            me.endDate = null;
        };
        me.changeEventType = function () {
            me.clearDatesList();
            me.selectedCompanyNames.length = 0;
            rbtEventTypeValue = document.querySelector('input[name="rbt_eventType"]:checked').value;
            me.getCompanyNames(rbtEventTypeValue);
            if (rbtEventTypeValue === "1") {
                document.getElementById("eventType").textContent = "BROKER NAME";
                document.getElementById("rbt_timeSegment0").disabled = false;
                document.getElementById("chb_aggr").checked = false;
                document.getElementById("chb_aggr").disabled = false;
            }
            else {
                document.getElementById("eventType").textContent = "ISSUER NAME";
                document.getElementById("chb_aggr").checked = true;
                document.getElementById("chb_aggr").disabled = true;
                document.getElementById("rbt_timeSegment1").checked = true;
                document.getElementById("rbt_timeSegment0").disabled = true;
                document.getElementById("timesegmentType").textContent = "SELECTED RANGE:";
            }
            me.changechbAggrValue();
        };
        me.changeTimesegmentType = function () {
            me.clearDatesList();
            document.getElementById("chb_aggr").disabled = false;
            document.getElementById("chb_aggr").checked = false;
            rbtTimesegmentValue = document.querySelector('input[name="rbt_timeSegment"]:checked').value;
            if (rbtTimesegmentValue === 'date') {
                document.getElementById("timesegmentType").textContent = 'SELECTED DATES:';
                document.getElementById("chb_aggr").disabled = false;
            }
            else {
                document.getElementById("timesegmentType").textContent = 'SELECTED RANGE:';
            }
            me.changechbAggrValue();
        };
        me.changechbAggrValue = function () {
            chbAggrValue = $("#chb_aggr").prop("checked");
        };
        me.createTimeRange = function (from, to) {
            var times = [];
            var min_hh = parseInt(from);
            var max_hh = parseInt(to);
            for (var i = 0; i <= max_hh; i++) {
                // DEBT: union type, dynamic assignment
                var hh = i;
                if (hh < 10) {
                    hh = "0" + hh;
                }
                for (var j = 0; j < 12; j++) {
                    // DEBT: union type, dynamic assignment
                    var mm = j * 5;
                    if (mm < 10) {
                        mm = "0" + mm;
                    }
                    times.push(hh + ':' + mm);
                }
            }
            return times.slice(times.indexOf(from), times.indexOf(to) + 1);
        };
        me.legendArrayCompanyNames = function () {
            me.legendArray = [];
            me.selectedCompanyNames.forEach(function (company) {
                if (company !== null) {
                    var displayNameData = {
                        displayName: company,
                        dataName: company,
                    };
                    me.legendArray.push(displayNameData);
                }
            });
            return me.legendArray;
        };
        me.legendArrayDatesList = function () {
            me.legendArray = [];
            me.datesList.forEach(function (date) {
                if (date !== null) {
                    var displayNameData = {
                        displayName: date,
                        dataName: date,
                    };
                    me.legendArray.push(displayNameData);
                }
            });
            return me.legendArray;
        };
        me.initializeLegendArray = function () {
            if ((rbtEventTypeValue === 1 && rbtTimesegmentValue == 'range') || (rbtEventTypeValue === 1 && rbtTimesegmentValue == 'date' && chbAggrValue)) {
                me.legendArrayCompanyNames();
            }
            else {
                me.legendArrayDatesList();
            }
        };
        me.initializeData = function () {
            me.timeRangeFrom = document.getElementById('appt-time-from').value;
            me.timeRangeTo = document.getElementById('appt-time-to').value;
            me.xValues = me.createTimeRange(me.timeRangeFrom, me.timeRangeTo);
            me.data = [];
            me.legendArray.forEach(function (item) {
                var legendList = {};
                if (rbtTimesegmentValue === 'range' && chbAggrValue) {
                    legendList = {
                        key: 'Total Value',
                        secretKey: 'Total Value',
                        values: []
                    };
                }
                else {
                    legendList = {
                        key: item.displayName,
                        secretKey: item.dataName,
                        values: []
                    };
                }
                me.xValues.forEach(function (timeSegment, index) {
                    legendList.values.push({
                        timeSegment: timeSegment,
                        x: index,
                        y: 0
                    });
                });
                me.data.push(legendList);
            });
            me.data = _.uniq(me.data, 'key');
        };
        me.inProgress = false;
        me.getData = function () {
            me.inProgress = true;
            me.initializeLegendArray();
            me.initializeData();
            me.selectedCompanyNames = me.selectedCompanyNames.slice(0, 40);
            var timeFrom = parseInt(me.timeRangeFrom);
            var timeTo = parseInt(me.timeRangeTo);
            var dataPromiseDailyDetailForCompanies = developerOperationsService.getDailyDetailForCompaniesOnSelectedDays(1, timeFrom, timeTo, me.selectedCompanyNames, me.selectedDates, me.endDate);
            dataPromiseDailyDetailForCompanies.then(function (result) {
                result.data.forEach(function (detail) {
                    var detailSecretKey = null;
                    var datesData = null;
                    var timeSegment = null;
                    if (chbAggrValue) {
                        if (rbtTimesegmentValue === 'range') {
                            detailSecretKey = 'Total Value';
                        }
                        else {
                            detailSecretKey = Object.values(detail)[1];
                        }
                    }
                    else {
                        if (rbtTimesegmentValue === 'range') {
                            detailSecretKey = Object.values(detail)[1];
                        }
                        else {
                            detailSecretKey = detail.timeSegment.slice(0, 10);
                        }
                    }
                    datesData = _.findWhere(me.data, { secretKey: detailSecretKey });
                    if (datesData) {
                        timeSegment = detail.timeSegment.slice(11, 16);
                        if (me.xValues.indexOf(timeSegment) >= 0) {
                            datesData.values[me.xValues.indexOf(timeSegment)].y += detail.queueLength;
                            datesData.values[me.xValues.indexOf(timeSegment)].display = {
                                y: datesData.values[me.xValues.indexOf(timeSegment).y]
                            };
                        }
                    }
                });
            });
            dataPromiseDailyDetailForCompanies.finally(function () {
                me.inProgress = false;
            });
        };
        me.getCompanyNames(rbtEventTypeValue);
        me.getData();
        me.options = {
            chart: {
                type: 'lineChart',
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
//# sourceMappingURL=developerOperations.ctrl.dailyGraphs.js.map