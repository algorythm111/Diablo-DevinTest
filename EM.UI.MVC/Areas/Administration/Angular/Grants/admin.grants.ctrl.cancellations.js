(function () {
    angular.module('admin.grants').controller('adminGrantsCancellationsController', ctrlFn);

    ctrlFn.$inject = ["grantService", "grantValidationService", "$uibModal", "uiAlertsService", "$scope", "$localStorage", "$state"];
    function ctrlFn(grantService, grantValidationService, $uibModal, uiAlertsService, $scope, $localStorage, $state) {
        var me = this;
        me.grantService = grantService;
        me.baseType = function () {
            if (['ISO', 'NQSO', 'SSAR', 'CSAR', 'PNQ'].indexOf(me.grantService.grant.awardType) >= 0) {
                return 'option';
            } else if (['RSA', 'RSP', 'RSU', 'CRSU'].indexOf(me.grantService.grant.awardType) >= 0) {
                return 'award';
            } else if (['PSSB', 'PSUB', 'CPSUB', 'PSSM', 'PSUM', 'CPSUM'].indexOf(me.grantService.grant.awardType) >= 0) {
                return 'performance';
            } else {
                return 'unknown';
            }
        };
        // grid variables
        me.grantOptions = {};

        me.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        me.precision = $localStorage.userProfileLocal.deuPrecision;

        // accordion contorls
        me.infoSection = { open: true };
        me.detailSection = { open: true };

        me.toggleAllText = "Collapse All";

        me.toggleAll = function () {
            if (me.toggleAllText === "Collapse All") {
                me.infoSection.open = me.detailSection.open = false;
                me.toggleAllText = "Expand All";
            } else {
                me.infoSection.open = me.detailSection.open = true;
                me.toggleAllText = "Collapse All";
            }
        };

        me.deleteCancellation = function(index) {
            me.grantService.grant.cancellations.splice(index, 1);
        };


        var openCancellationInput = function() {
            uiAlertsService.clearAlerts();

            if (['option', 'unknown'].indexOf(me.baseType()) > -1) {
                var modalInstance = $uibModal.open({
                    templateUrl:
                        "/em/Areas/Administration/Angular/Grants/admin.grants.tmpl.createGrantCancellation.html",
                    controller: "adminCreateGrantsCancellationsController",
                    controllerAs: 'ctrl',
                    size: 'sm',
                    resolve: {
                        cancellationInfo: function () {
                            return {
                                id: me.grantService.grant.id,
                                baseType: me.baseType()
                            };
                        }
                    }
                });

                modalInstance.result.then(function (cancellation) {
                    me.grantService.isInitialized.initialized = false;
                    var alert = {
                        type: "info",
                        message: "Cancelling grant..."
                    };
                    uiAlertsService.addNewAlert(alert);

                    var cancelPromise = {};
                    if (['ISO', 'NQSO', 'SSAR', 'CSAR'].indexOf(me.grantService.grant.awardType) >= 0) {
                        cancelPromise =
                            me.grantService.cancelOptions(grantService.grant.id, cancellation.cancellationDate);
                    } else if (['RSU', 'RSA', 'RSP', 'CRSU'].indexOf(me.grantService.grant.awardType) >= 0) {
                        cancelPromise = me.grantService.cancelRestrictedAwards(me.grantService.grant.id,
                            cancellation.sharesCancelled,
                            cancellation.cancellationDate);

                    } else if (['PSUM', 'PSUB', 'PSSB', 'PSSM', 'CPSUB', 'CPSUM'].indexOf(me.grantService.grant
                        .awardType) >=
                        0) {
                        cancelPromise = me.grantService.cancelPerformanceAwards(me.grantService.grant.id,
                            cancellation.sharesCancelled,
                            cancellation.cancellationDate);
                    } else if (['PNQ'].indexOf(me.grantService.grant.awardType) >= 0) {
                        cancelPromise =
                            me.grantService.cancelPerformanceOptions(me.grantService.grant.id,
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
                        me.grantService.isInitialized.initialized = true;
                    });
                });
            } else {
                $state.go("Cancellations.NewCancellation");
            }
        };

        me.createNewCancellation = function () {
            if (me.baseType() === 'option' && me.grantService.grant.awardType === 'ISO') {
                me.grantService.isInitialized.initialized = false;
                var isValidPromise = me.grantService.validateIso422d(me.grantService.grant.id);
                isValidPromise.then(function (result) {
                    uiAlertsService.clearAlerts();
                    if (result) {
                        if (result.value) {
                            me.showWarningForIso422NonCompliance();
                        } else {
                            me.grantService.isInitialized.initialized = true;
                            openCancellationInput();
                        }
                    }
                });
                isValidPromise.catch(function(err) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(err);
                });
                isValidPromise.finally(function() {
                    me.grantService.isInitialized.initialized = true;
                });
            } else {
                openCancellationInput();
            }
        };

        me.showWarningForIso422NonCompliance = function () {
            if (me.baseType() === 'option' && me.grantService.grant.awardType === 'ISO') {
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
            if (!angular.isUndefined(me.grantService.grant.cancellations) && me.grantService.grant.cancellations.length > 0) {
                if (me.baseType() === 'award') {
                    me.grantService.grant.cancellations.forEach(function(item) {
                        var segments = [];

                        me.grantService.grant.vestingSchedules.forEach(function(schedule) {
                            schedule.vestingSegments.forEach(function(segment) {
                                segments.push(segment);
                            });
                        });
                        item.isEventTrue = segments.filter(function(segment) {
                                return segment.processed && segment.vestDate === item.vestDateForCancelledShares;
                            }).length >
                            0;
                    });
                } else if (me.baseType() === 'performance' || (me.baseType() === 'option' && me.grantService.grant.awardType === 'PNQ')) {
                    var cycles;
                    if (['PSSB', 'PSUB', 'CPSUB', 'PNQ'].indexOf(me.grantService.grant.awardType) >= 0) {
                        cycles = [];
                        me.grantService.grant.performanceCycleSegments.forEach(function(cycle) {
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

                        me.grantService.grant.cancellations.forEach(function (item) {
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
                        me.grantService.grant.cancellations.forEach(function (item) {
                            cycles = [];
                            me.grantService.grant.performanceCycleSegments.filter(function (cycle) {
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