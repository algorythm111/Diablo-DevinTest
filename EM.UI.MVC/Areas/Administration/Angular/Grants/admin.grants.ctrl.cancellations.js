(function () {
    angular.module('admin.grants').controller('adminGrantsCancellationsController', ctrlFn);

    ctrlFn.$inject = ["grantService", "grantValidationService", "$uibModal", "uiAlertsService", "$scope", "$localStorage", "$state"];
    function ctrlFn(grantService, grantValidationService, $uibModal, uiAlertsService, $scope, $localStorage, $state) {
        var vm = this;
        vm.grantService = grantService;
        vm.baseType = function () {
            if (['ISO', 'NQSO', 'SSAR', 'CSAR', 'PNQ'].indexOf(vm.grantService.grant.awardType) >= 0) {
                return 'option';
            } else if (['RSA', 'RSP', 'RSU', 'CRSU'].indexOf(vm.grantService.grant.awardType) >= 0) {
                return 'award';
            } else if (['PSSB', 'PSUB', 'CPSUB', 'PSSM', 'PSUM', 'CPSUM'].indexOf(vm.grantService.grant.awardType) >= 0) {
                return 'performance';
            } else {
                return 'unknown';
            }
        };
        // grid variables
        vm.grantOptions = {};

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.precision = $localStorage.userProfileLocal.deuPrecision;
        vm.deuCashPrecision = 2;

        // accordion contorls
        vm.infoSection = { open: true };
        vm.detailSection = { open: true };

        vm.toggleAllText = "Collapse All";

        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.infoSection.open = vm.detailSection.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.infoSection.open = vm.detailSection.open = true;
                vm.toggleAllText = "Collapse All";
            }
        };

        vm.deleteCancellation = function(index) {
            vm.grantService.grant.cancellations.splice(index, 1);
        };


        var openCancellationInput = function() {
            uiAlertsService.clearAlerts();

            if (['unknown'].indexOf(vm.baseType()) > -1) {
                var modalInstance = $uibModal.open({
                    templateUrl:
                        "/em/Areas/Administration/Angular/Grants/admin.grants.tmpl.createGrantCancellation.html",
                    controller: "adminCreateGrantsCancellationsController",
                    controllerAs: 'ctrl',
                    size: 'sm',
                    resolve: {
                        cancellationInfo: function () {
                            return {
                                id: vm.grantService.grant.id,
                                baseType: vm.baseType()
                            };
                        }
                    }
                });

                modalInstance.result.then(function (cancellation) {
                    vm.grantService.isInitialized.initialized = false;
                    var alert = {
                        type: "info",
                        message: "Cancelling grant..."
                    };
                    uiAlertsService.addNewAlert(alert);

                    var cancelPromise = {};
                    if (['ISO', 'NQSO', 'SSAR', 'CSAR'].indexOf(vm.grantService.grant.awardType) >= 0) {
                        cancelPromise =
                            vm.grantService.cancelOptions(grantService.grant.id, cancellation.cancellationDate);
                    } else if (['RSU', 'RSA', 'RSP', 'CRSU'].indexOf(vm.grantService.grant.awardType) >= 0) {
                        cancelPromise = vm.grantService.cancelRestrictedAwards(vm.grantService.grant.id,
                            cancellation.sharesCancelled,
                            cancellation.cancellationDate);

                    } else if (['PSUM', 'PSUB', 'PSSB', 'PSSM', 'CPSUB', 'CPSUM'].indexOf(vm.grantService.grant
                        .awardType) >=
                        0) {
                        cancelPromise = vm.grantService.cancelPerformanceAwards(vm.grantService.grant.id,
                            cancellation.sharesCancelled,
                            cancellation.cancellationDate);
                    } else if (['PNQ'].indexOf(vm.grantService.grant.awardType) >= 0) {
                        cancelPromise =
                            vm.grantService.cancelPerformanceOptions(vm.grantService.grant.id,
                                cancellation.cancellationDate);
                    }

                    cancelPromise.then(function (resp) {
                        uiAlertsService.clearAlerts();
                        if (!resp.successful) {
                            uiAlertsService.createErrorAlert(resp.errors[0]);
                            return;
                        }

                        alert = {
                            type: "success",
                            message: "Grant cancellation successful ..."
                        };
                        uiAlertsService.addNewAlert(alert);

                        $scope.$emit('finishUpdatingInGrantsIndependentTab', true);
                    });

                    cancelPromise.catch(function (err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                        vm.grantService.isInitialized.initialized = true;
                    });
                });
            } else {
                $state.go("Cancellations.NewCancellation");
            }
        };

        vm.createNewCancellation = function () {
            if (vm.baseType() === 'option' && vm.grantService.grant.awardType === 'ISO') {
                vm.grantService.isInitialized.initialized = false;
                var isValidPromise = vm.grantService.validateIso422d(vm.grantService.grant.id);
                isValidPromise.then(function (result) {
                    uiAlertsService.clearAlerts();
                    if (result) {
                        if (result.value) {
                            vm.showWarningForIso422NonCompliance();
                        } else {
                            vm.grantService.isInitialized.initialized = true;
                            openCancellationInput();
                        }
                    }
                });
                isValidPromise.catch(function(err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                isValidPromise.finally(function() {
                    vm.grantService.isInitialized.initialized = true;
                });
            } else {
                openCancellationInput();
            }
        };

        vm.showWarningForIso422NonCompliance = function () {
            if (vm.baseType() === 'option' && vm.grantService.grant.awardType === 'ISO') {
                $uibModal.open({
                    templateUrl:
                        '/em/Areas/Administration/Angular/Grants/admin.grants.modal.warningForIso422Cancellation.html',
                    controller: 'adminGrantsIso4ddValidationCancellationWarningCtrl',
                    controllerAs: 'ctrl',
                    size: 'sm'
                });
            }
        };

        var initializeCancellationDetails = function () {
            if (!angular.isUndefined(vm.grantService.grant.cancellations) && vm.grantService.grant.cancellations.length > 0) {
                if (vm.baseType() === 'award') {
                    vm.grantService.grant.cancellations.forEach(function(item) {
                        var segments = [];

                        vm.grantService.grant.vestingSchedules.forEach(function(schedule) {
                            schedule.vestingSegments.forEach(function(segment) {
                                segments.push(segment);
                            });
                        });
                        item.isEventTrue = segments.filter(function(segment) {
                                return segment.processed && segment.vestDate === item.vestDateForCancelledShares;
                            }).length >
                            0;
                    });
                } else if (vm.baseType() === 'performance' || (vm.baseType() === 'option' && vm.grantService.grant.awardType === 'PNQ')) {
                    var cycles;
                    if (['PSSB', 'PSUB', 'CPSUB', 'PNQ'].indexOf(vm.grantService.grant.awardType) >= 0) {
                        cycles = [];
                        vm.grantService.grant.performanceCycleSegments.forEach(function(cycle) {
                            var segments = cycle.performanceMetricSegments.filter(function(seg) {
                                return seg.processedDate && seg.processedDate !== null && seg.metricCancelledShares && seg.metricCancelledShares > 0;
                            });

                            if (segments && segments.length > 0) {
                                segments.forEach(function(seg) {
                                    cycles.push({
                                        cycleNumber: cycle.cycleNumber,
                                        metricNumber: seg.metricNumber,
                                        systemEntryDate: new Date(seg.processedDate).toTimeString(),
                                        processed: false
                                    });
                                });
                            }
                        });

                        vm.grantService.grant.cancellations.forEach(function (item) {
                            item.isEventTrue = false;
                            cycles.forEach(function(cycle) {
                                if (!item.isEventTrue) {
                                    if (cycle.systemEntryDate === item.systemEntryDate.toTimeString() && !cycle.processed) {
                                        cycle.processed = true;
                                        item.isEventTrue = true;
                                    }
                                }
                            });
                        });
                    } else {
                        vm.grantService.grant.cancellations.forEach(function (item) {
                            cycles = [];
                            vm.grantService.grant.performanceCycleSegments.filter(function (cycle) {
                                cycles.push({
                                    vestDate: cycle.vestDate,
                                    processed: cycle.performanceMetricSegments.filter(function (seg) {
                                            return seg.processedDate && seg.processedDate !== null;
                                        }).length >
                                        0
                                });
                            });

                            item.isEventTrue = cycles.filter(function (cycle) {
                                    return cycle.processed && cycle.vestDate === item.vestDateForCancelledShares;
                                }).length >
                                0;
                        });
                    }
                }
            }
        };

        initializeCancellationDetails();

        $scope.$on('grantDataReady', function () {
            initializeCancellationDetails();
        });
    }
})();