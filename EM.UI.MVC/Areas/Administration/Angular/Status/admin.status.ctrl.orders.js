(function () {
    'use strict';

    angular.module("admin.status").controller("statusOrdersyController", orderCtrl);

    orderCtrl.$inject = ["statusGateway", "$uibModal", "$scope", "$location", "$localStorage"];
    function orderCtrl(statusGateway, $uibModal, $scope, $location, $localStorage) {
        var me = this;
        me.gateway = statusGateway;
        me.sharePrecision = $localStorage.userProfileLocal.sharePrecision;
        me.formatShareNumber = function () {
            return 'formatNumberLocale:' + me.sharePrecision;
        }
        me.spinner = {
            active: true
        };

        // data to be passed into the list page directive
        me.datasource = { data: [] };

        // name of the page to be passed into the list page directive
        me.pageName = "Orders";

        me.actionList = [];

        // column definitions to be passed into the list page directive
        me.columnDefs = [
            { field: 'orderSequenceNumber', displayName: 'ORDER SEQ NUM', visible: true },
            { field: 'fixOrderId', displayName: 'FIX ORDER ID', visible: true },
            { field: 'exerciseSequenceNumber', displayName: 'EXERCISE SEQ NUM', visible: true },
            { field: 'participantName', displayName: 'NAME', visible: true },
            { field: 'participantCode', displayName: 'PARTICIPANT ID', visible: true },
            { field: 'exerciseDate', displayName: 'EXERCISE DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'exercisedShares', displayName: 'SHARES EXERCISED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.formatShareNumber() },
            { field: 'requestedShares', displayName: 'SHARES REQUESTED', visible: true, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: me.formatShareNumber() },
            { field: 'orderActionType', displayName: 'ORDER ACTION TYPE', visible: true, filter: { type: 'select' } },
            { field: 'orderStatus', displayName: 'ORDER STATUS', visible: true, filter: { type: 'select' } },
            { field: 'exerciseStatus', displayName: 'EXERCISE STATUS', visible: true, filter: { type: 'select' } },
            { field: 'lastOrderStatusUpdate', displayName: 'LAST STATUS UPDATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: true, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'orderCancellationReason', displayName: 'ORDER CANCELLATION REASON', visible: true, filter: { type: 'select' } },

            { field: 'brokerNameAtOrder', displayName: 'BROKER', visible: false },
            { field: 'brokerOrderId', displayName: 'BROKER ORDER ID', visible: false },
            { field: 'brokerStatus', displayName: 'BROKER STATUS', visible: false },
            { field: 'statusMessage', displayName: 'STATUS MESSAGE', visible: false },
            { field: 'orderSubmission', displayName: 'ORDER SUBMISSION', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'orderExpiration', displayName: 'ORDER EXPIRATION', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' },
            { field: 'advisorNameAtOrder ', displayName: 'ADVISOR', visible: false },
            { field: 'ticker', displayName: 'TICKER', visible: false },
            { field: 'requestedLimitPrice', displayName: 'REQUESTED LIMIT PRICE', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
            { field: 'filledQuantity', displayName: 'FILLED QUANTITY', visible: false, type: 'number' },
            { field: 'filledPrice', displayName: 'FILLED PRICE', visible: false, type: 'number', cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
            { field: 'form10B51Filed', displayName: 'FORM 10B-51 FILED', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
            { field: 'form144Filed', displayName: 'FORM 144 FILED', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
            { field: 'transactionType', displayName: 'TRANSACTION TYPE', visible: false, filter: { type: 'select' } },
            { field: 'orderCancellationRejected', displayName: 'ORDER CANCELLATION REJECTED', visible: false, filter: { type: 'select' }, cellFilter: 'friendlyBoolFilter', filterCellFiltered: true },
            { field: 'awardPaymentMethod', displayName: 'GRANT PAYMENT METHOD', visible: false, filter: { type: 'select' } },
            { field: 'taxPaymentMethod', displayName: 'TAX PAYMENT METHOD', visible: false, filter: { type: 'select' } },
            { field: 'shareElectionMethod', displayName: 'SHARE ELECTION METHOD', visible: false, filter: { type: 'select' } },
            { field: 'destinationAccountNumber', displayName: 'ACCOUNT NUMBER', visible: false },
            { field: 'orderComments', displayName: 'ORDER COMMENTS', visible: false },
            { field: 'clientExerciseId', displayName: 'CLIENT EXERCISE ID', visible: false },
            { field: 'systemEntryDate', displayName: 'ORDER CREATION DATE', cellFilter: 'date:"MM/dd/yyyy"', type: 'date', filterCellFiltered: true, visible: false, cellClass: 'grid-align-center', headerCellClass: 'grid-align-center' }
        ];

        // transforms the list page data after it has been received by the list page directive
        me.dataTransformer = function (origData) {
            var newData = [];
            origData.forEach(function (item) {
                if (item.exerciseErrorMessage) {
                    item.fixOrderId = item.exerciseErrorMessage;
                }
                if (item.orderSubmission) {
                    item.orderSubmission = new Date(item.orderSubmission);
                }
                if (item.orderExpiration) {
                    item.orderExpiration = new Date(item.orderExpiration);
                }
                if (item.lastOrderStatusUpdate) {
                    item.lastOrderStatusUpdate = new Date(item.lastOrderStatusUpdate);
                }
                if (item.systemEntryDate) {
                    item.systemEntryDate = new Date(item.systemEntryDate);
                }
                if (item.exerciseDate) {
                    item.exerciseDate = new Date(item.exerciseDate);
                }
                if (item.firstElectedSaveDate) {
                    item.firstElectedSaveDate = new Date(item.firstElectedSaveDate);
                }
                if (item.lastUpdate) {
                    item.lastUpdate = new Date(item.lastUpdate);
                }
                if (item.filledPrice === 0) {
                    item.filledPrice = null;
                }
                item.destinationAccountNumber = "*******";
                newData.push(item);
            });
            return newData;
        }

        // template locator
        var protocol = $location.protocol();
        var host = $location.host();
        var detailTemplate = protocol + "://" + host + "/em/Areas/Administration/Angular/Status/admin.status.modal.orderdetail.html";

        // the grid will use this function to fire on-click
        me.onclickfunc = function(row) {
            var modalInstance = $uibModal.open({
                templateUrl: detailTemplate,
                controller: 'statusOrderModalController',
                controllerAs: 'ctrl',
                size: 'bulk-edit',
                scope: $scope,
                // feed these into the controller
                resolve: {
                    order: row
                }
            });
            modalInstance.result.then(function(result) {
                return;
            });
        }

        // Data load
        var dataPromise = me.gateway.getOrders();
        me.datasourcePromise = dataPromise;
    }

})();