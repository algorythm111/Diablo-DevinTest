(function() {

    angular.module("admin.status").controller("statusPreclearanceController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "statusGateway", "uiAlertsService", "$q", "$state", "$uibModal", "$localStorage", "$location"];
    function headerControlFunction($scope, statusGateway, uiAlertsService, $q,$state,  $uibModal, $localStorage, $location) {
        var currentDate = new Date();
        currentDate.setHours(0);
        currentDate.setMinutes(0);
        currentDate.setSeconds(0);
        currentDate.setMilliseconds(0);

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
                .then(function (res) {
                    var resp = res[0];
                    var successful = resp && resp.successful;
                    uiAlertsService.clearAlerts();
                    me.spinner.active = false;
                    if (successful) {
                        alert.type = 'success';
                        alert.message = 'Update Successful';
                        uiAlertsService.addNewAlert(alert);
                        $state.reload();
                    } else if (resp && resp.errors) {
                        resp.errors.forEach(function (error) {
                            uiAlertsService.addNewAlert({ type: 'danger', message: error });
                        });
                    }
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
            { field: 'title', displayName: 'TITLE', visible: false, filter: { type: 'select' } },
            { field: 'grantLotId', displayName: 'GRANT/LOT ID', visible: false, enableSorting: false },
            { field: 'securityType', displayName: 'TYPE/SOURCE', visible: false, filter: { type: 'select' } },
            { field: 'status', displayName: 'REQUEST STATUS', visible: true, filter: { type: 'select' } },
            {
                field: 'preclearancEndDate',
                displayName: 'PRECLEARANCE END DATE',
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
                headerCellClass: 'grid-align-number-left-header',
                cellFilter: me.formatShareNumber()
            },
            { 
                field: 'price',
                displayName: 'PRICE',
                visible: true,
                type: 'number',
                cellClass: 'grid-align-number-right-18',
                headerCellClass: 'grid-align-number-left-header',
                cellFilter: me.formatShareNumber(),
                minWidth: '62',
                maxWidth: '62'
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
                            ng-disabled="row.entity.shouldDeny || row.entity.status === 'Approved'"
                            ng-click="grid.appScope.onApproveClick(row, $event)">
                        <label for="{{row.uid}}-approve">
                        </label>
                    </div>`,
                cellClass: 'grid-align-number-right-18',
                headerCellClass: 'grid-align-number-right-18',
                minWidth: '85',
                maxWidth: '85'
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
                            ng-disabled="row.entity.shouldApprove || row.entity.status === 'Denied'"
                            ng-click="grid.appScope.onDenyClick(row, $event)">
                        <label for="{{row.uid}}-deny">
                        </label>
                    </div>`,
                cellClass: 'grid-align-number-right-18',
                headerCellClass: 'grid-align-number-right-18',
                minWidth: '62',
                maxWidth: '62'
            },
            {
                field: 'approvedEndDate',
                displayName: 'APPROVED END DATE',
                visible: true,
                enableCellEdit: true,
                cellTemplate: `
                    <div class="form form-group" ng-if="row.entity.status === 'Pending' || row.entity.status === 'Approved'" style="padding: 0 8px">
                        <date-picker-input input-id="{{row.uid}}-approvedEndDate" input-name="{{row.uid}}-approvedEndDate"
                            date-model="row.entity.approvedEndDate"
                            is-readonly="row.entity.status !== 'Pending' || !row.entity.shouldApprove"
                            validation-min="grid.appScope.getMinApproveEndDate(row)"
                            validation-max="grid.appScope.getMaxApproveEndDate(row)"
                            min-date="grid.appScope.getMinApproveEndDate(row)"
                            max-date="grid.appScope.getMaxApproveEndDate(row)"
                            no-button="true">
                        </date-picker-input>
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
                enableSorting: false,
                cellTemplate: `
                    <div class="input input-primary" ng-if="row.entity.status === 'Pending' || row.entity.status === 'Approved'" style="padding: 0 8px" >
                        <input id="{{row.uid}}-sharesApproved"
                            class="form-control"
                            type="number"
                            ng-model="row.entity.sharesApproved"
                            ng-disabled="row.entity.status !== 'Pending' || !row.entity.shouldApprove"
                            ng-min="0"
                            ng-max="row.entity.sharesRequested">
                    </div>`,
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
            {
                field: 'approverComments',
                displayName: 'COMMENTS',
                visible: true,
                enableCellEdit: true,
                enableSorting: false,
                cellTemplate: `
                    <div class="text-center" >
                        <a class="btn btn-small"
                            ng-click="grid.appScope.onApproverCommentsClick(row.entity)"
                            ng-if="row.entity.status === 'Pending' && grid.appScope.rowIsSelected(row)">
                            {{ row.entity.approverComments ? 'Edit' : 'Add' }}
                        </a>
                        <a class="btn btn-small"
                            ng-click="grid.appScope.onApproverCommentsClick(row.entity)"
                            ng-if="(row.entity.status === 'Approved' || row.entity.status === 'Denied') && row.entity.approverComments.length">
                            {{ 'Details' }}
                        </a>
                    </div>`,
                cellClass: 'grid-align-center',
                headerCellClass: 'grid-align-center'
            },
        ];

        me.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                item.grantLotId = item.grantId || item.lotId;
                var approvedEndDate = Date.parse(item.approvedEndDate);
                item.approvedEndDate = isNaN(approvedEndDate) ? null : new Date(approvedEndDate);
                item.shouldApprove = item.status === 'Approved';
                item.shouldDeny = item.status === 'Denied';
                newData.push(item);
            });
            newData.sort(function(a, b) {
                var statusAVal = a.status === 'Pending' ? 1 : 0;
                var statusBVal = b.status === 'Pending' ? 1 : 0;

                var preclearancEndDateValA = Date.parse(a.preclearancEndDate) || 0;
                var preclearancEndDateValB = Date.parse(b.preclearancEndDate) || 0;

                var sortValA = statusAVal.toString() + preclearancEndDateValA.toString();
                var sortValB = statusBVal.toString() + preclearancEndDateValB.toString();

                return sortValB.localeCompare(sortValA);
            });
            return newData;
        }

        // Data load        
        var dataPromise = me.gateway.getPreclearanceRequests();
        me.datasourcePromise = dataPromise;

        var protocol = $location.protocol();
        var host = $location.host();
        var editCommentTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.editComment.html";


        me.appScopeProvider = {
            onApproverCommentsClick: function (entity) {
                uiAlertsService.clearAlerts();
                var editModal = $uibModal.open({
                    templateUrl: editCommentTemplate,
                    controller: 'editCommentController',
                    controllerAs: 'ctrl',
                    size: 'sm',
                    resolve: {
                        action: function () {
                            return entity.status === 'Pending'
                                ? entity.approverComments ? 'EDIT' : 'ADD'
                                : 'VIEW';
                        },
                        selectedData: function () {
                            return angular.copy(entity);
                        }
                    }
                });

                editModal.result.then(function (result) {
                    entity.approverComments = result.approverComments;
                });
            },
            onApproveClick: function(row, $event) {
                if (!row.entity.shouldApprove) {
                    row.entity.approvedEndDate = null;
                    row.entity.sharesApproved = null;
                    row.entity.approverComments = null;
                }
                else {
                    row.entity.approvedEndDate = new Date(row.entity.preclearancEndDate);
                    row.entity.sharesApproved = row.entity.sharesRequested;
                    row.entity.approverComments = null;
                }
                me.appScopeProvider.toggleRowSelection(row, $event);
            },
            onDenyClick: function(row, $event) {
                me.appScopeProvider.toggleRowSelection(row, $event);
            },
            toggleRowSelection: function (row, $event) {
                var shouldBeSelected = row.entity.shouldApprove || row.entity.shouldDeny;
                var shouldBeUnSelected = !row.entity.shouldApprove && !row.entity.shouldDeny;
                if ((shouldBeSelected && $scope.selectedEvents.indexOf(row.entity) === -1) || shouldBeUnSelected) {
                    row.grid.api.selection.toggleRowSelection(row.entity, $event);
                }
            },
            rowIsSelected: function(row) {
                var selected = $scope.selectedEvents.indexOf(row.entity) > -1;
                return selected;
            },
            getMinApproveEndDate: function(row) {
                return currentDate.toISOString().substr(0, 10);
            },
            getMaxApproveEndDate: function(row) {
                if (!row.hasOwnProperty('_maxApproveEndDate')) {
                    var preclearanceEndDateRaw = row && row.entity.preclearancEndDate;
                    if (preclearanceEndDateRaw) {
                        var dateVal = Date.parse(preclearanceEndDateRaw);
                        var maxApproveEndDate = isNaN(dateVal) ? currentDate : new Date(dateVal);
                        row._maxApproveEndDate = maxApproveEndDate.toISOString().substr(0, 10);
                    }
                }
                return row._maxApproveEndDate;
            }
        }
    }
})();
