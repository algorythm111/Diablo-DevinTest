(function () {
    "use strict";
    angular.module("settings.securities")
        .controller("settingsSecurityListController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["securitySvc", "uiAlertsService", "$confirm", "$scope", "$q", "$state", "$window", "profileState", "uiGridConstants", "roleEnum", "securityTypeEnum"];
    function ctrlFn(securitySvc, uiAlertsService, $confirm, $scope, $q, $state, $window, profileState, uiGridConstants, roleEnum, securityTypeEnum) {
        var me = this;
        me.$state = $state;
        me.securityService = securitySvc;
        me.showErrorMsg = false;
        me.profile = profileState.storage;
        me.roleId = me.profile.roleId;

        // data to be passed into the list page directive
        me.datasource = { data: [] };
        me.spinnerStatus = { active: true };

        setTimeout(function () { currentContext.set("SETTINGS.SECURITIES") }, 10);

        // name of the page to be passed into the list page directive
        me.pageName = "Securities";

        $scope.selectedSecurities = { rows:[] };

        me.deleteSecurities = function () {
            var securityCount = $scope.selectedSecurities.rows.length > 1 ? "securities" : "security";

            $confirm({ text: "Deleting the selected " + securityCount + " cannot be reversed. Continue?" }, { size: "sm" }).then(function () {
                uiAlertsService.clearAlerts();
                me.spinnerStatus.active = true;

                var alert = {
                    type    : "info",
                    message : "Deleting " + $scope.selectedSecurities.rows.length + " " + securityCount
                }
                uiAlertsService.addNewAlert(alert);
                
                var promises = [];
                $scope.selectedSecurities.rows.forEach(function (security) {
                    promises.push(me.securityService.deleteSecurity(security.id));
                });

                $q.all(promises).then(function(results) {
                    var successfulCount = 0;

                    results.forEach(function(result) {
                        if (result.successful) successfulCount++;
                    });

                    if (successfulCount === $scope.selectedSecurities.rows.length) {
                        alert.type = "success";
                        alert.message = "Deleted " + successfulCount + " " + securityCount;
                    } else {
                        alert.type = "warning";
                        alert.message = "Unable to delete all " + securityCount;
                    }
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);

                    me.refreshAfterDelDirFn();
                    me.spinnerStatus.active = false;
                });
            });
        }

        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: "sequenceNumber", displayName: "ID NUMBER", visible: true, enableColumnMenu: false, defaultSort: { direction: uiGridConstants.ASC, priority: 0 }, type: "number" },
            { field: "displaySecurityName", displayName: "SECURITY NAME", visible: true, enableColumnMenu: false },
            { field: "tickerSymbol", displayName: "TICKER SYMBOL", visible: true, enableColumnMenu: false },
            { field: "dateCreated", displayName: "DATE CREATED", visible: true, enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: "date", cellClass: "grid-align-center", headerCellClass: "grid-align-center" },
            { field: "currentAuthorizedShares", displayName: "AUTHORIZED SHARES", visible: true, enableColumnMenu: false, cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", cellFilter: me.securityService.formatShareNumber() },
            { field: "totalOutstandingShares", displayName: "OUTSTANDING SHARES", visible: true, enableColumnMenu: false, cellClass: "grid-align-number-right", headerCellClass: "grid-align-number-right-header", cellFilter: me.securityService.formatShareNumber() }
        ];

        // functions MUST appear above the action list due to hoisting issues
        me.newSecurity = function () {
            // redirect to the MVC controller
            $window.location.href = "/em/Settings/Securities/Detail";
        }

        // action list to be passed into the list page directive
        me.actionList = [];
        //new security should not be available for role ESPP Plan Admin and ESPP Plan Admin AS    
        if (me.roleId !== roleEnum.ESPP_Plan_Admin && me.roleId !== roleEnum.ESPP_Plan_Admin_AS){
            me.actionList.push({
                action: me.newSecurity,
                displayName: "NEW SECURITY",
                safeForReadOnly: false
            });
        
        }
        if (me.roleId === "4") {
            me.actionList.push({
                action: me.deleteSecurities,
                disabled: true,
                displayName: "DELETE SELECTED",
                safeForReadOnly: false
            });
        }

        // Data load
        me.datasourcePromise = me.securityService.getAllSecuritiesList(me.roleId);

        /**
         * Handles the click event on any ui-grid row.
         * @param {any} row The data object associated with the row that was clicked.
         */
        me.onRowClick = function(row) {
            var isSeedCapital = row.hasOwnProperty("securityTypeId") &&
                (row.securityTypeId === securityTypeEnum.ConvertibleDebt ||
                    row.securityTypeId === securityTypeEnum.Safe),
                path = isSeedCapital ? me.$state.href("SeedCapital") : "",
                newLocation = "/em/Settings/Securities/Detail/" + row.id + path;

            $window.location.href = newLocation;
        };

        $scope.$watch("selectedSecurities.rows",
            function() {
                var action;
                if ($scope.selectedSecurities.rows.length === 0) {
                    action = _.where(me.actionList, {
                        displayName: "DELETE SELECTED"
                    });
                    if (action && action.length === 1) action[0].disabled = true;
                } else {
                    action = _.where(me.actionList, {
                        displayName: "DELETE SELECTED"
                    });
                    if (action && action.length === 1) action[0].disabled = false;
                }
            });
    }
})();