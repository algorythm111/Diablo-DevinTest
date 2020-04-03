"use strict";
var devops;
(function (devops) {
    var tfsdashboard;
    (function (tfsdashboard) {
        (function () {
            "use strict";
            angular.module("tfsdashboard").controller("tfsDashboardOverviewController", ctrlFn);
            ctrlFn.$inject = ["$stateParams", "tfsDataService", "$q", "$timeout"];
            function ctrlFn($stateParams, tfsDataService, $q, $timeout) {
                var me = this;
                me.dataService = tfsDataService;
                me.dataService.getWorkItemsBasedOnProjectIterationAndState();
                me.ready = false;
                me.data = [];
                me.teams = {
                    0: "Integration Team",
                    1: "Admin and Portal Team",
                    2: "Reporting Team"
                };
                var pathArray = window.location.href.split('/');
                me.currentTeam = me.teams[pathArray.pop()];
                function getAllItemStatus() {
                    var promises = {};
                    promises.closed = me.dataService.getWorkItemsBasedOnProjectIterationAndState(me.currentTeam, 'Sprint 17.0', 'Closed');
                    promises.new = me.dataService.getWorkItemsBasedOnProjectIterationAndState(me.currentTeam, 'Sprint 17.0', 'New');
                    promises.active = me.dataService.getWorkItemsBasedOnProjectIterationAndState(me.currentTeam, 'Sprint 17.0', 'Active');
                    $q.all(promises)
                        .then(function (results) {
                        var closedObj = {};
                        closedObj.key = "Closed";
                        closedObj.y = results.closed.workItems.length;
                        me.data.push(closedObj);
                        var newObj = {};
                        newObj.key = "New";
                        newObj.y = results.new.workItems.length;
                        me.data.push(newObj);
                        var activeObj = {};
                        activeObj.key = "Active";
                        activeObj.y = results.active.workItems.length;
                        me.data.push(activeObj);
                        $timeout(function () {
                            me.ready = true;
                        }, 1000);
                    });
                }
                //var a = me.dataService.getWorkItemsBasedOnProjectIterationAndState("Admin and Portal Team", 'Sprint 17.0', 'Closed');
                //a.then(function (result) {
                //    me.ready = true;
                //    var dataObj = {};
                //    dataObj.key = "Closed";
                //    dataObj.y = result.workItems.length;
                //    me.data.push(dataObj);
                //});
                getAllItemStatus();
                me.options = {
                    chart: {
                        type: 'pieChart',
                        height: 500,
                        x: function (d) { return d.key; },
                        y: function (d) { return d.y; },
                        showLabels: true,
                        duration: 500,
                        labelThreshold: 0.01,
                        labelSunbeamLayout: true,
                        legend: {
                            margin: {
                                top: 5,
                                right: 35,
                                bottom: 5,
                                left: 0
                            }
                        }
                    }
                };
            }
        })();
    })(tfsdashboard = devops.tfsdashboard || (devops.tfsdashboard = {}));
})(devops || (devops = {}));
//# sourceMappingURL=devops.tfsdashboard.ctrl.overview.js.map