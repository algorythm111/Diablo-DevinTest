(function () {
    'use strict';

    angular.module("admin.status").controller("statusExerApprovalsController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "statusGateway", "uiAlertsService", "$q", "$state", "$localStorage"];
    function headerControlFunction($scope, statusGateway, uiAlertsService, $q, $state, $localStorage) {
        var me = this;
        me.gateway = statusGateway;
        me.spinner = {
            active: true
        };
        me.sharePrecision = $localStorage.userProfileLocal.sharePrecision;
        me.formatShareNumber = function () {
            return 'formatNumberLocale:' + me.sharePrecision;
        }

        // name of the page to be passed into the list page directive
        me.pageName = "Exercise Approvals";

        me.processApprovals = function () {
            if ($scope.selectedEvents.length === 0) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("No exercises selected.");
                return;
            }

            var promises = [];
            var missingAction = false;

            // verify each selected item has approve/deny checked
            $scope.selectedEvents.forEach(function (item) {
                if (!item.shouldApprove && !item.shouldDeny) {
                    missingAction = true;
                }
            });

            if (missingAction) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("Please elect to Approve or Deny each selected exercise.");
                return;
            }

            // push promises now that error checking complete
            $scope.selectedEvents.forEach(function (item) {
                if (item.shouldApprove || item.shouldDeny) {
                    promises.push(me.gateway.updateExerApproval(item.exerciseId, item.shouldApprove ? true : false));
                } 
            });
            
            if (promises.length === 0) {
                return;
            }

            uiAlertsService.clearAlerts();
            me.spinner.active = true;
            var alert = {
                type: 'info',
                message: 'Updating Approvals...'
            }
            uiAlertsService.addNewAlert(alert);


            $q.all(promises)
                .then(function() {
                        alert.type = 'success';
                        alert.message = 'Update Successful';
                        uiAlertsService.clearAlerts();
                        uiAlertsService.addNewAlert(alert);
                        me.spinner.active = false;
                        me.refreshAfterDelDirFn();                                                
                    },
                    function(err) {
                        uiAlertsService.clearAlerts(alert);
                        uiAlertsService.createErrorAlert(err);
                        me.spinner.active = false;
                    });
        }


        me.actionList = [
            {
                displayName: 'Process Approvals',
                action: me.processApprovals,
                safeForReadOnly: false
            }
        ];

        $scope.selectedEvents = [];

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'participant', displayName: 'PARTICIPANT', visible: true },
            { field: 'grantNumber', displayName: 'GRANT NUMBER', visible: true },
            {
                field: 'exerciseDate',
                displayName: 'EXERCISE DATE',
                cellFilter: 'date:"MM/dd/yyyy"',
                type: 'date',
                filterCellFiltered: true,
                visible: true,
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
            { field: 'sharesExercised', displayName: 'SHARES EXERCISED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.formatShareNumber() },
            { field: 'sameDaySaleShares', displayName: 'SAME DAY SALES SHARES', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.formatShareNumber() },
            { field: 'clientExerciseId', displayName: 'EXERCISE ID', visible: false },
            { field: 'netProceeds', displayName: 'NET PROCEEDS', visible: false, type: 'number' },
            {
                field: 'shouldApprove',
                displayName: 'APPROVE',
                visible: true,
                enableCellEdit: true,
                cellTemplate:
                    '<div class="checkbox checkbox-primary">' +
                        '<input id="{{row.uid}}-approve" type="checkbox" ng-model="row.entity.shouldApprove" ng-disabled="row.entity.shouldDeny" ng-click="grid.appScope.toggleRowSelection(row, $event)">' +
                        '<label for="{{row.uid}}-approve">' +
                        '</label>' +
                    '</div>',
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
            {
                field: 'shouldDeny',
                displayName: 'DENY',
                visible: true,
                enableCellEdit: true,
                cellTemplate:
                    '<div class="checkbox checkbox-primary">' +
                        '<input id="{{row.uid}}-deny" type="checkbox" ng-model="row.entity.shouldDeny" ng-disabled="row.entity.shouldApprove" ng-click="grid.appScope.toggleRowSelection(row, $event)">' +
                        '<label for="{{row.uid}}-deny">' +
                        '</label>' +
                    '</div>',
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            }
        ];

        // transforms the list page data after it has been received by the list page directive
        me.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                if (item.exerciseDate) {
                    item.exerciseDate = new Date(item.exerciseDate);
                }
                newData.push(item);
            });
            return newData;
        }

        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };

        // Data load        
        var dataPromise = me.gateway.getPendingExerciseApprovals();
        me.datasourcePromise = dataPromise;
    }

})();