"use strict";
(function () {
    'use strict';
    angular.module("developeroperations").controller("developerOperationsHrpcActivityController", ctrlFn);
    ctrlFn.$inject = ["developeroperationsService", "$scope", "$q", "$timeout"];
    function ctrlFn(developeroperationsService, $scope, $q, $timeout) {
        var me = this;
        var developerOperationsService = developeroperationsService;
        me.actionList = [];
        me.getNewData = function () {
            me.getData();
        };
        me.endDate = new Date();
        me.startDate = new Date();
        me.startDate = new Date(me.startDate.setDate(me.startDate.getDate() - 7));
        me.xValues = ["12:00", "12:05", "12:10", "12:15", "12:20", "12:25", "12:30", "12:35", "12:40", "12:45", "12:50", "12:55", "13:00", "13:05", "13:10", "13:15", "13:20", "13:25", "13:30", "13:35", "13:40", "13:45", "13:50", "13:55", "14:00", "14:05", "14:10", "14:15", "14:20", "14:25", "14:30", "14:35", "14:40", "14:45", "14:50", "14:55", "15:00", "15:05", "15:10", "15:15", "15:20", "15:25", "15:30", "15:35", "15:40", "15:45", "15:50", "15:55", "16:00", "16:05", "16:10", "16:15", "16:20", "16:25", "16:30", "16:35", "16:40", "16:45", "16:50", "16:55", "17:00", "17:05", "17:10", "17:15", "17:20", "17:25", "17:30", "17:35", "17:40", "17:45", "17:50", "17:55", "18:00", "18:05", "18:10", "18:15", "18:20", "18:25", "18:30", "18:35", "18:40", "18:45", "18:50", "18:55", "19:00", "19:05", "19:10", "19:15", "19:20", "19:25", "19:30", "19:35", "19:40", "19:45", "19:50", "19:55", "20:00"];
        me.initializeData = function () {
            me.data = [];
            var issuerData = {
                key: "All Issuer",
                values: []
            };
            me.xValues.forEach(function (timeSegment, index) {
                issuerData.values.push({
                    timeSegment: timeSegment,
                    x: index,
                    y: 0
                });
            });
            me.data.push(issuerData);
        };
        me.inProgress = false;
        me.getData = function () {
            me.inProgress = true;
            me.initializeData();
            var dataPromiseHrpcActivity = developerOperationsService.getHrpcActivity(1, me.startDate, me.endDate);
            dataPromiseHrpcActivity.then(function (result) {
                result.data.forEach(function (detail) {
                    // DEBT: explicit any, unknown
                    var issuerData = _.findWhere(me.data, { key: "All Issuer" });
                    if (issuerData) {
                        var timeSegment = detail.timeSegment.slice(11, 16);
                        if (me.xValues.indexOf(timeSegment) >= 0) {
                            issuerData.values[me.xValues.indexOf(timeSegment)].y += detail.queueLength;
                            issuerData.values[me.xValues.indexOf(timeSegment)].display = {
                                y: issuerData.values[me.xValues.indexOf(timeSegment).y]
                            };
                        }
                    }
                });
            });
            dataPromiseHrpcActivity.finally(function () {
                me.inProgress = false;
            });
        };
        me.getData();
        me.options = {
            chart: {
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
//# sourceMappingURL=developerOperations.ctrl.hrpcActivity.js.map