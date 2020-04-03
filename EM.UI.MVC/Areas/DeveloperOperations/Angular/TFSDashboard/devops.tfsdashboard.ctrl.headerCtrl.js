"use strict";
var devops;
(function (devops) {
    var tfsdashboard;
    (function (tfsdashboard) {
        (function () {
            "use strict";
            angular.module("tfsdashboard").controller("tfsDashBoardHeaderController", ctrlFn);
            ctrlFn.$inject = ["tfsDataService", "$state", "$interval", "$q", "$timeout"];
            function ctrlFn(tfsDataService, $state, $interval, $q, $timeout) {
                var vm = this;
                vm.dataService = tfsDataService;
                vm.teams = [];
                vm.changeSetsLoaded = false;
                vm.changeSets = [];
                vm.release = {};
                vm.playing = true;
                vm.time = 10000;
                vm.initialOffset = 220;
                vm.data = [];
                var access = vm.dataService.getTfsTeams();
                access.then(function (result) {
                    vm.result = result;
                    if (result && result.value && result.value.length > 0) {
                        // DEBT: used filter when it should have been a for-each!
                        var arr = _.filter(result.value, function (item) {
                            if (['Integration Team', 'Admin and Portal Team', 'Reporting Team'].indexOf(item.name) >= 0) {
                                var team = { code: item.id, name: item.name, url: item.url };
                                vm.teams.push(team);
                            }
                            return true;
                        });
                    }
                });
                vm.options = {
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
                vm.teamNames = {
                    0: "Integration Team",
                    1: "Admin and Portal Team",
                    2: "Reporting Team"
                };
                //vm.teams = [
                //    {
                //        name: "Admin & Portal Team",
                //        code: 1
                //    },
                //    {
                //        name: "Integration Team",
                //        code: 2
                //    },
                //    {
                //        name: "Reporting Team",
                //        code: 3
                //    }
                //];
                vm.currentMasterSelectedItemIndex = 0;
                vm.loadTeam = function (code, index) {
                    vm.currentMasterSelectedItemIndex = index;
                    vm.currentTeam = vm.teamNames[index];
                    getAllItemStatus();
                };
                vm.loadTeam("", 0);
                function getAllItemStatus() {
                    vm.ready = false;
                    var promises = {};
                    promises.closed = vm.dataService.getWorkItemsBasedOnProjectIterationAndState(vm.currentTeam, 'Sprint 17.3', 'Closed');
                    promises.new = vm.dataService.getWorkItemsBasedOnProjectIterationAndState(vm.currentTeam, 'Sprint 17.3', 'New');
                    promises.active = vm.dataService.getWorkItemsBasedOnProjectIterationAndState(vm.currentTeam, 'Sprint 17.3', 'Active');
                    $q.all(promises)
                        .then(function (results) {
                        vm.data = [];
                        var closedObj = {};
                        closedObj.key = "Closed";
                        closedObj.y = results.closed.workItems.length;
                        vm.data.push(closedObj);
                        var newObj = {};
                        newObj.key = "New";
                        newObj.y = results.new.workItems.length;
                        vm.data.push(newObj);
                        var activeObj = {};
                        activeObj.key = "Active";
                        activeObj.y = results.active.workItems.length;
                        vm.data.push(activeObj);
                        $timeout(function () {
                            vm.ready = true;
                        }, 1000);
                    });
                }
                vm.getChangeSets = function () {
                    var promise = vm.dataService.getChangeSets();
                    promise.then(function (result) {
                        vm.changeSets.forEach(function (changeSet) {
                            changeSet.justAdded = false;
                        });
                        var newChanges = _.reject(result.value, function (changeSet) {
                            return vm.changeSets.some(function (c) {
                                return c.id === changeSet.changesetId;
                            });
                        });
                        newChanges.forEach(function (value) {
                            var changeSet = {
                                justAdded: true,
                                id: value.changesetId,
                                author: value.author.displayName,
                                imageUrl: value.author.imageUrl,
                                timeStamp: moment(value.createdDate).fromNow(),
                                time: new Date(value.createdDate),
                                comment: value.comment
                            };
                            if (vm.changeSetsLoaded) {
                                vm.changeSets.unshift(changeSet);
                            }
                            else {
                                vm.changeSets.push(changeSet);
                            }
                            vm.changeSetsLoaded = true;
                        });
                        console.log(vm.newChanges);
                        vm.changeSets = vm.changeSets.sort(function (a, b) {
                            return b.time.getTime() - a.time.getTime();
                        });
                    });
                };
                vm.getEnvironmentInformation = function () {
                    var promise = vm.dataService.getLatestRelease();
                    promise.then(function (result) {
                        if (result && result.value) {
                            var url = result.value[0].url;
                            var webUrl = result.value[0]._links.web.href;
                            var releasePromise = vm.dataService.getDataByUrl(url);
                            releasePromise.then(function (release) {
                                if (release) {
                                    vm.release = {
                                        releaseName: release.name,
                                        author: release.modifiedBy.displayName,
                                        imageUrl: release.modifiedBy.imageUrl,
                                        timeStamp: moment(release.createdOn).fromNow(),
                                        environments: [],
                                        url: webUrl
                                    };
                                    if (release.environments && release.environments.length > 0) {
                                        _.forEach(release.environments, function (item) {
                                            if (item.status === "notStarted") {
                                                item.status = "Not Started";
                                            }
                                            var environment = { name: item.name, status: item.status };
                                            vm.release.environments.push(environment);
                                        });
                                    }
                                }
                            });
                        }
                    });
                };
                vm.getChangeSets();
                vm.getEnvironmentInformation();
                vm.stop = $interval(function () {
                    vm.getChangeSets();
                    vm.getEnvironmentInformation();
                    vm.loadTeam("", (vm.currentMasterSelectedItemIndex + 1) % 3);
                    //vm.changeSets.unshift({
                    //    justAdded: true,
                    //    id: 123,
                    //    author: "test",
                    //    imageUrl: "foo",
                    //    timeStamp: new Date(),
                    //    comment: "comment"
                    //});
                }, vm.time);
                vm.stopInterval = function () {
                    vm.playing = !vm.playing;
                    $interval.cancel(vm.stop);
                    vm.stop = undefined;
                };
                vm.startInterval = function () {
                    vm.playing = !vm.playing;
                    vm.stop = $interval(function () {
                        vm.getChangeSets();
                        vm.getEnvironmentInformation();
                        vm.loadTeam("", (vm.currentMasterSelectedItemIndex + 1) % 3);
                        //vm.changeSets.unshift({
                        //    justAdded: true,
                        //    id: 123,
                        //    author: "test",
                        //    imageUrl: "foo",
                        //    timeStamp: new Date(),
                        //    comment: "comment"
                        //});
                    }, vm.time);
                };
            }
        })();
    })(tfsdashboard = devops.tfsdashboard || (devops.tfsdashboard = {}));
})(devops || (devops = {}));
//# sourceMappingURL=devops.tfsdashboard.ctrl.headerCtrl.js.map