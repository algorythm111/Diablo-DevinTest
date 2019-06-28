(function () {
    'use strict';

    angular.module('settings.securities').controller('settingsSecuritiesBlackoutPeriodsController', controllerFn);

    controllerFn.$inject = ["securitySvc", "$uibModal", "uiAlertsService", "$scope", "$confirm", "$state", "$q"];

    function controllerFn(securitySvc, $uibModal, uiAlertsService, $scope, $confirm, $state, $q) {
        var me = this;
        me.securityService = securitySvc;
        me.securityService.isInitialized.initialized = true;

        me.securityService.validationContext.activeForm = "BlackoutPeriods";

        // data to be passed into the list page directive
        me.datasource = { data: [] };
        me.spinnerStatus = { active: true };

        // name of the page to be passed into the list page directive
        me.pageName = "Blackout Periods";

        $scope.selectedBlackoutPeriods = { rows: [] };

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'name', displayName: 'NAME', visible: true, enableColumnMenu: false },
            { field: 'blackoutStart', displayName: 'BLACKOUT BEGIN', visible: true, enableColumnMenu: false },
            { field: 'blackoutEnd', displayName: 'BLACKOUT END', visible: true, enableColumnMenu: false }
        ];

        me.refresh = function () {
            $state.reload();
        }

        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };

        me.addBlackoutPeriod = function () {
            uiAlertsService.clearAlerts();
            me.period = {};
            me.period.blackoutAssignment = {};
            me.period.blackoutMethods = [];
            me.period.participantGroups = [];
            me.period.blackoutAssignment.allEquityHolders = true;
            var modalInstance = $uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/Securities/settings.securities.tmpl.blackoutperiodgroups.html",
                controller: "blackoutPeriodGroupsController",
                controllerAs: 'ctrl',
                size: 'lg',
                resolve: {
                    blackoutPeriod: function () {
                        var blackoutPeriod = me.period;
                        blackoutPeriod.ignorexxx = { value: blackoutPeriod.ignoreTerminationNonSection16Insiders }
                        return blackoutPeriod;
                    }
                }
            });
            modalInstance.result.then(function (period) {
                uiAlertsService.clearAlerts();
                me.spinnerStatus.active = true;
                var promise = me.securityService.createBlackoutPeriod(period, me.securityService.securityId);
                promise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.createSavedAlert();
                        me.refresh();
                    }
                });
                promise.catch(function (result) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(result);
                });
                promise.finally(function () {
                    me.spinnerStatus.active = false;
                });
            });
        }

        me.editBlackoutPeriod = function (period) {
            var modalInstance = $uibModal.open({
                templateUrl: "/em/Areas/Settings/Angular/Securities/settings.securities.tmpl.blackoutperiodgroups.html",
                controller: "blackoutPeriodGroupsController",
                controllerAs: 'ctrl',
                size: 'lg',
                resolve: {
                    blackoutPeriod: function () {
                        var blackoutPeriod = period;
                        blackoutPeriod.ignorexxx = { value: blackoutPeriod.ignoreTerminationNonSection16Insiders }
                        return blackoutPeriod;
                    }
                }
            });
            modalInstance.result.then(function (period) {
                uiAlertsService.clearAlerts();
                me.spinnerStatus.active = true;
                var promise = me.securityService.createBlackoutPeriod(period, me.securityService.securityId);
                promise.then(function (result) {
                    if (result.successful) {
                        uiAlertsService.createSavedAlert();
                        me.refresh();
                    }
                });
                promise.catch(function (result) {
                    uiAlertsService.clearAlerts();
                    uiAlertsService.createErrorAlert(result);
                });
                promise.finally(function () {
                    me.spinnerStatus.active = false;
                });
            });
        }

        me.deleteBlackoutPeriods = function () {
            var blackoutCount = $scope.selectedBlackoutPeriods.rows.length > 1 ? "blackout periods" : "blackout period";
            if ($scope.selectedBlackoutPeriods.rows.length === 0) {
                return;
            }
            $confirm({ text: "Deleting the selected " + blackoutCount + " cannot be reversed. Continue?" }, { size: "sm" }).then(function () {
                uiAlertsService.clearAlerts();
                me.spinnerStatus.active = true;

                var alert = {
                    type: "info",
                    message: "Deleting " + $scope.selectedBlackoutPeriods.rows.length + " " + blackoutCount
                }
                uiAlertsService.addNewAlert(alert);

                var promises = [];
                $scope.selectedBlackoutPeriods.rows.forEach(function (blackoutPeriod) {
                    promises.push(me.securityService.deleteBlackoutPeriod(me.securityService.securityId, blackoutPeriod.id));
                });

                $q.all(promises).then(function (results) {
                    var successfulCount = 0;

                    results.forEach(function (result) {
                        if (result.successful) successfulCount++;
                    });

                    if (successfulCount === $scope.selectedBlackoutPeriods.rows.length) {
                        alert.type = "success";
                        alert.message = "Deleted " + successfulCount + " " + blackoutCount;
                    }
                    else {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete all ' + blackoutCount;
                    }
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);

                    me.refreshAfterDelDirFn();
                    me.spinnerStatus.active = false;
                })
            });
        }

        // action list to be passed into the list page directive
        me.actionList = [
            {
                displayName: 'Add Blackout Period',
                action: me.addBlackoutPeriod
            },
            {
                displayName: 'Delete Selected',
                action: me.deleteBlackoutPeriods
            }
        ];

        // Data load
        var dataPromise = me.securityService.getBlackoutPeriods(me.securityService.securityId);
        me.datasourcepromise = dataPromise;

        $scope.$watch('selectedBlackoutPeriods.rows',
            function () {
                var action;
                if ($scope.selectedBlackoutPeriods.rows.length === 0) {
                    action = _.where(me.actionList, {
                        displayName: 'DELETE SELECTED'
                    });
                    if (action && action.length === 1) action[0].disabled = true;
                } else {
                    action = _.where(me.actionList, {
                        displayName: 'DELETE SELECTED'
                    });
                    if (action && action.length === 1) action[0].disabled = false;
                }
            });
    }

})();