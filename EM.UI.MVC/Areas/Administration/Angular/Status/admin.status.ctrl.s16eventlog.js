(function () {
    'use strict';

    angular.module("admin.status").controller("statusS16EventLogController", headerControlFunction);

    headerControlFunction.$inject = ["$scope", "statusGateway", "$confirm", "uiAlertsService", "$q", "$uibModal", "$location", "$localStorage"];
    function headerControlFunction($scope, statusGateway, $confirm, uiAlertsService, $q, $uibModal, $location, $localStorage) {
        var me = this;
        me.gateway = statusGateway;
        me.spinner = {
            active: true
        };
        me.refreshAfterDelDirFn = null;
        me.sharePrecision = $localStorage.userProfileLocal.sharePrecision;
        me.formatShareNumber = function () {
            return 'formatNumberLocale:' + me.sharePrecision;
        }

        //delete event - up here due to hoisting problems 
        me.deleteEvent = function () {

            $confirm({ text: 'Delete the selected event(s)? This cannot be reversed.' }, { size: 'sm' }).then(function () {
                uiAlertsService.clearAlerts();
                me.spinner.active = true;

                var alert = {
                    type: 'info',
                    message: 'Deleting ' + $scope.selectedEvents.length + ' event(s).'
                }
                uiAlertsService.addNewAlert(alert);

                var promises = [];
                $scope.selectedEvents.forEach(function (ev) {

                    promises.push(me.gateway.deleteS16Event(ev.id));
                });

                $q.all(promises).then(function (results) {
                    var successfulCount = 0;

                    results.forEach(function (result) {
                        if (result.successful) successfulCount++;
                    });

                    if (successfulCount === $scope.selectedEvents.length) {
                        alert.type = 'success';
                        alert.message = 'Deleted ' + successfulCount + ' event(s).';
                    }
                    else {
                        alert.type = 'warning';
                        alert.message = 'Unable to delete all event(s).';
                    }
                    uiAlertsService.clearAlerts();
                    uiAlertsService.addNewAlert(alert);

                    me.refreshAfterDelDirFn();

                    me.spinner.active = false;

                }, function (err) {
                    uiAlertsService.clearAlerts(alert);
                    uiAlertsService.createErrorAlert(err);
                    me.spinner.active = false;

                });
            });
        }

        // template locator
        var protocol = $location.protocol();
        var host = $location.host();
        var detailTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.s16filing.html";

        me.updatefiling = function() {
            var modalInstance = $uibModal.open({
                templateUrl: detailTemplate,
                controller: 'statusS16ModalController',
                controllerAs: 'ctrl',               
                scope: $scope
            });
            modalInstance.result.then(function(result) {
                if (result) {
                    uiAlertsService.clearAlerts();
                    me.spinner.active = true;
                    var alert = {
                        type: 'info',
                        message: 'Updating ' + $scope.selectedEvents.length + ' event filing dates.'
                    }
                    uiAlertsService.addNewAlert(alert);

                    var promises = [];
                    $scope.selectedEvents.forEach(function(ev) {
                        ev.filingDate = result;
                        promises.push(me.gateway.updateS16FilingDate(ev.id, result));
                    });

                    $q.all(promises)
                        .then(function(results) {
                                var successfulCount = 0;

                                results.forEach(function(result) {
                                    if (result.successful) successfulCount++;
                                });

                                if (successfulCount === $scope.selectedEvents.length) {
                                    alert.type = 'success';
                                    alert.message = 'Updated ' + successfulCount + ' event(s).';
                                } else {
                                    alert.type = 'warning';
                                    alert.message = 'Unable to update all event(s).';
                                }
                                uiAlertsService.clearAlerts();
                                uiAlertsService.addNewAlert(alert);

                                me.spinner.active = false;
                            },
                            function(err) {
                                uiAlertsService.clearAlerts(alert);
                                uiAlertsService.createErrorAlert(err);
                                me.spinner.active = false;

                            });
                }
            });
        }

        // data to be passed into the list page directive
        me.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        me.pageName = "Section 16 Event Log";

        me.actionList = [{
            displayName: 'Delete Selected',
            action: me.deleteEvent,
            safeForReadOnly: false
        }, {
            displayName: 'Update Filing For Selected',
            action: me.updatefiling,
            safeForReadOnly: false
        }];

        $scope.selectedEvents = [];

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'participant', displayName: 'PARTICIPANT', visible: true },
            { field: 'formType', displayName: 'FORM TYPE', visible: true, filter: { type: 'select' } },
            { field: 'transactionDate', displayName: 'TRANSACTION DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'transactionType', displayName: 'TRANSACTION TYPE', visible: true, filter: { type: 'select' } },
            { field: 'transactionId', displayName: 'TRANSACTION ID', visible: true },
            { field: 'sharesTransacted', displayName: 'SHARES TRANSACTED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.formatShareNumber() },
            { field: 'transactionPrice', displayName: 'TRANSACTION PRICE', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
            { field: 'filingDate', displayName: 'FILING DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
        ];

        // transforms the list page data after it has been received by the list page directive
        me.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                if (item.transactionDate) {
                    item.transactionDate = new Date(item.transactionDate);
                }
                if (item.filingDate) {
                    item.filingDate = new Date(item.filingDate);
                }
                newData.push(item);
            });
            return newData;
        }

        me.setRefreshAfterDelFn = function (directiveFn) {
            me.refreshAfterDelDirFn = directiveFn;
        };

        // Data load
        var dataPromise = me.gateway.getS16Events();
        me.datasourcePromise = dataPromise;

       

    }

})();