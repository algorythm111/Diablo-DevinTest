"use strict";
(function () {
    'use strict';
    angular.module("developeroperations").controller("developerOperationsBrokerActivityDateRangeController", ctrlFn);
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
        me.brokers = [
            {
                name: "Fidelity Investments Corporate Account",
                displayName: "Fidelity"
            },
            {
                name: "Morgan Stanley",
                displayName: "Morgan Stanley"
            },
            {
                name: "TD Ameritrade",
                displayName: "TDA"
            },
            {
                name: "UBS",
                displayName: "UBS"
            }
        ];
        me.xValues = ["14:00", "14:05", "14:10", "14:15", "14:20", "14:25", "14:30", "14:35", "14:40", "14:45", "14:50", "14:55", "15:00", "15:05", "15:10", "15:15", "15:20", "15:25", "15:30", "15:35", "15:40", "15:45", "15:50", "15:55", "16:00", "16:05", "16:10", "16:15", "16:20", "16:25", "16:30", "16:35", "16:40", "16:45", "16:50", "16:55", "17:00", "17:05", "17:10", "17:15", "17:20", "17:25", "17:30", "17:35", "17:40", "17:45", "17:50", "17:55", "18:00", "18:05", "18:10", "18:15", "18:20", "18:25", "18:30", "18:35", "18:40", "18:45", "18:50", "18:55", "19:00"];
        me.dailyDetail = [];
        me.initializeData = function () {
            me.data = [];
            me.brokers.forEach(function (broker) {
                var bokerData = {
                    key: broker.displayName,
                    secretKey: broker.name,
                    values: []
                };
                me.xValues.forEach(function (timeSegment, index) {
                    bokerData.values.push({
                        timeSegment: timeSegment,
                        x: index + 1,
                        y: 0
                    });
                });
                me.data.push(bokerData);
            });
        };
        me.inProgress = false;
        me.getData = function () {
            me.inProgress = true;
            me.initializeData();
            var dataPromiseDailyDetail = developerOperationsService.getDailyDetail(1, me.startDate, me.endDate);
            dataPromiseDailyDetail.then(function (result) {
                result.data.forEach(function (detail) {
                    // DEBT: explicit any, unknown
                    var brokerData = _.findWhere(me.data, { secretKey: detail.connectorName });
                    if (brokerData) {
                        var timeSegment = detail.timeSegment.slice(11, 16);
                        if (me.xValues.indexOf(timeSegment) >= 0) {
                            brokerData.values[me.xValues.indexOf(timeSegment)].y += 1;
                            brokerData.values[me.xValues.indexOf(timeSegment)].display = {
                                y: brokerData.values[me.xValues.indexOf(timeSegment).y]
                            };
                        }
                    }
                });
            });
            dataPromiseDailyDetail.finally(function () {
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
//# sourceMappingURL=developerOperations.ctrl.brokerActivityDateRange.js.map