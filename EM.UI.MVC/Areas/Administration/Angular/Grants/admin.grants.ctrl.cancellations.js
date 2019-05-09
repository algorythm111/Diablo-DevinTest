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

        me.createNewCancellation = function () {
            uiAlertsService.clearAlerts();

            if (['option', 'unknown'].indexOf(me.baseType()) > -1) {
                var modalInstance = $uibModal.open({
                    templateUrl:
                        "/em/Areas/Administration/Angular/Grants/admin.grants.tmpl.createGrantCancellation.html",
                    controller: "adminCreateGrantsCancellationsController",
                    controllerAs: 'ctrl',
                    size: 'sm',
                    resolve: {
                        cancellationInfo: function() {
                            return {
                                id: me.grantService.grant.id,
                                baseType: me.baseType()
                            };
                        }
                    }
                });

                modalInstance.result.then(function(cancellation) {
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

                    cancelPromise.then(function(resp) {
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

                    cancelPromise.catch(function(err) {
                        uiAlertsService.clearAlerts();
                        uiAlertsService.createErrorAlert(err);
                        me.grantService.isInitialized.initialized = true;
                    });
                });
            } else {
                $state.go("Cancellations.NewCancellation");
            }
        };

        var initializeCancellationDetails = function() {
            if (!angular.isUndefined(me.grantService.grant.cancellations) && me.grantService.grant.cancellations.length > 0) {
                me.grantService.grant.cancellations.forEach(function (item) {
                    if (me.baseType() === 'award') {
                        var segments = [];
                        me.grantService.grant.vestingSchedules.forEach(function (schedule) {
                            schedule.vestingSegments.forEach(function (segment) {
                                segments.push(segment);
                            });
                        });
                        item.isEventTrue = segments.filter(function (segment) {
                                return segment.processed && segment.vestDate === item.vestDateForCancelledShares;
                            }).length >
                            0;
                    } else if (me.baseType() === 'performance') {
                        var cycles = [];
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
                    } else {
                        item.isEventTrue = false;
                    }
                });
            }
        };

        initializeCancellationDetails();

        $scope.$on('grantDataReady', function () {
            initializeCancellationDetails();
        });
    }
})();