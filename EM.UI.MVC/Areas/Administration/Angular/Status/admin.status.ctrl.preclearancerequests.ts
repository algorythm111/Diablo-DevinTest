(function() {

    angular.module("admin.status").controller("statusPreclearanceController", headerControlFunction);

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
        me.pageName = "Preclearance Requests";

        me.processPreclearanceRequests = function () {
            if ($scope.selectedEvents.length === 0) {
                uiAlertsService.clearAlerts();
                uiAlertsService.createErrorAlert("No Preclearance Requests selected.");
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
                uiAlertsService.createErrorAlert("Please select to Approve or Deny each selected Preclearance Request.");
                return;
            }

            // push promises now that error checking complete
            $scope.selectedEvents.forEach(function (item) {
                if (item.shouldApprove || item.shouldDeny) {
                    promises.push(me.gateway.processPreclearanceRequest(item.preclearanceId, item));
                }
            });

            if (promises.length === 0) {
                return;
            }

            uiAlertsService.clearAlerts();
            me.spinner.active = true;
            var alert = {
                type: 'info',
                message: 'Updating Preclearance Requests...'
            }
            uiAlertsService.addNewAlert(alert);


            $q.all(promises)
                .then(function () {
                    alert.type = 'success';
                    alert.message = 'Update Successful';
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);
                    me.spinner.active = false;
                    me.refreshAfterDelDirFn();
                },
                    function (err) {
                        uiAlertsService.clearAlerts(alert);
                        uiAlertsService.createErrorAlert(err);
                        me.spinner.active = false;
                    });
        }

        me.actionList = [
            {
                displayName: 'Process Requests',
                action: me.processPreclearanceRequests,
                safeForReadOnly: false
            }
        ];

        $scope.selectedEvents = [];

        me.columnDefs = [
            { field: 'participantName', displayName: 'PARTICIPANT', visible: true },
            { field: 'title', displayName: 'TITLE', visible: false },
            { field: 'grantLotId', displayName: 'GRANT/LOT ID', visible: true },
            { field: 'securityType', displayName: 'SECURITY TYPE', visible: true },
            { field: 'status', displayName: 'REQUEST STATUS', visible: true },
            {
                field: 'preclearancEndDate',
                displayName: 'REQUEST DATE',
                cellFilter: 'date:"MM/dd/yyyy"',
                type: 'date',
                filterCellFiltered: true,
                visible: true,
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
            { 
                field: 'sharesRequested',
                displayName: 'SHARES REQUESTED',
                visible: true,
                type: 'number',
                cellClass: 'grid-align-number-right',
                headerCellClass: 'grid-align-number-right-header',
                cellFilter: me.formatShareNumber()
            },
            { 
                field: 'price',
                displayName: 'PRICE',
                visible: true,
                type: 'number',
                cellClass: 'grid-align-number-right',
                headerCellClass: 'grid-align-number-right-header',
                cellFilter: me.formatShareNumber()
            },
            {
                field: 'shouldApprove',
                displayName: 'APPROVE',
                visible: true,
                enableCellEdit: true,
                cellTemplate:
                    `<div class="checkbox checkbox-primary" ng-if="row.entity.status === 'Pending'" >
                        <input id="{{row.uid}}-approve" type="checkbox"
                            ng-model="row.entity.shouldApprove"
                            ng-disabled="row.entity.shouldDeny"
                            ng-click="grid.appScope.toggleRowSelection(row, $event)">
                        <label for="{{row.uid}}-approve">
                        </label>
                    </div>`,
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
            {
                field: 'shouldDeny',
                displayName: 'DENY',
                visible: true,
                enableCellEdit: true,
                cellTemplate:
                    `<div class="checkbox checkbox-primary" ng-if="row.entity.status === 'Pending'" >
                        <input id="{{row.uid}}-deny" type="checkbox"
                            ng-model="row.entity.shouldDeny"
                            ng-disabled="row.entity.shouldApprove"
                            ng-click="grid.appScope.toggleRowSelection(row, $event)">
                        <label for="{{row.uid}}-deny">
                        </label>
                    </div>`,
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
            {
                field: 'approvedEndDate',
                displayName: 'APPROVED END DATE',
                visible: true,
                enableCellEdit: true,
                cellTemplate: `
                    <div class="form form-group" ng-if="row.entity.status === 'Pending' || row.entity.status === 'Approved'">
                        <date-picker-input input-id="{{row.uid}}-deny" input-name="{{row.uid}}-deny"
                            date-model="row.entity.approvedEndDate"
                            is-readonly="row.entity.status !== 'Pending' || !row.entity.shouldApprove">
                        </date-picker-input>
                        <label for="{{row.uid}}-deny">
                        </label>
                    </div>
                `,
                minHeight: 60,
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
            {
                field: 'sharesApproved',
                displayName: 'APPROVED SHARES',
                visible: true,
                enableCellEdit: true,
                cellTemplate: `
                    <div class="input input-primary text-right" ng-if="row.entity.status === 'Pending' || row.entity.status === 'Approved'" >
                        <input id="{{row.uid}}-deny" type="number"
                            ng-model="row.entity.sharesApproved"
                            ng-disabled="row.entity.status !== 'Pending' || !row.entity.shouldApprove">
                        <label for="{{row.uid}}-deny">
                        </label>
                    </div>`,
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
            {
                field: 'approverComments',
                displayName: 'COMMENTS',
                visible: true,
                enableCellEdit: true,
                cellTemplate: `
                    <div class="text-center" ng-if="row.entity.status === 'Pending'" >
                        <a class="btn btn-small">
                            {{ row.entity.approverComments ? 'Edit' : 'Add' }}
                        </a>
                    </div>`,
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
        ];

        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };

        me.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                item.grantLotId = item.grantId || item.lotId;
                var approvedEndDate = Date.parse(item.approvedEndDate);
                item.approvedEndDate = isNaN(approvedEndDate) ? null : new Date(approvedEndDate);
                newData.push(item);
            });
            return newData;
        }

        // Data load        
        var dataPromise = me.gateway.getPreclearanceRequests();
        me.datasourcePromise = dataPromise;
    }
})();
