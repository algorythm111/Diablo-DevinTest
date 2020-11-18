(function () {
    "use strict";

    angular.module("admin.transactions").controller("adminTransactionsLongSharesDetailController", ctrlFn);
    ctrlFn.$inject = ["transactionSvc", "$state", "$stateParams", "uiAlertsService", "validationService", "$scope", "$localStorage", "$q"];

    function ctrlFn(transactionSvc, $state, $stateParams, uiAlertsService, validationService, $scope, $localStorage, $q) {

        const vm = this;
        vm.lotId = Number($stateParams.id);
        vm.transactionSvc = transactionSvc;
        vm.transactionSvc.isInitialized.initialized = false;
        vm.isLongSharesTransactionsLoaded = false;
        vm.longSharesLotDetail = { open: true };
        vm.transactionsDetail  = { open: true };
        vm.toggleAllText = "Collapse All";
        uiAlertsService.clearAlerts();

        function loadLongSharesLotDetail() {
            vm.transactionSvc.isInitialized.initialized = false;
            const dataPromise = vm.transactionSvc.getLongSharesLotDetails(vm.lotId);
            dataPromise.then(function (result) {
                vm.longsharesdetail = result;
            });
            dataPromise.catch(function (response) {
                uiAlertsService.createErrorAlert(response);
            });
            dataPromise.finally(function () {
                vm.transactionSvc.isInitialized.initialized = true;
            });
        };

        if (vm.lotId) {
            loadLongSharesLotDetail();
        }
        vm.toggleAll = function () {
            if (vm.toggleAllText === "Collapse All") {
                vm.longSharesLotDetail.open = vm.transactionsDetail.open = false;
                vm.toggleAllText = "Expand All";
            } else {
                vm.longSharesLotDetail.open = vm.transactionsDetail.open = true;
                vm.toggleAllText = "Collapse All";
            }
        };

        vm.txnSelectedRows = [];
        vm.txnSpinnerStatus = { active: false };
        vm.txnColumnDefs = [
            { field: "lotid",             displayName: "LOT ID",            visible: false },
            { field: "transactionid",     displayName: "TRANSACTION ID",    visible: false },
            { field: "fixorderid",        displayName: "ORDER ID",          visible: true },
            { field: "transactiontype",   displayName: "TRANSACTION TYPE",  visible: true },
            { field: "transactionshares", displayName: "SHARES SOLD",       visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: vm.transactionSvc.formatShareNumber() },
            { field: "transactiondate",   displayName: "SALE DATE",         visible: true, cellClass: 'grid-align-center',       headerCellClass: 'grid-align-center',              cellFilter: "date:'MM/dd/yyyy'", type: 'date' },
            { field: "marketprice",       displayName: "SALE PRICE",        visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
            { field: "status",            displayName: "STATUS",            visible: true }
        ];

        vm.dataTransformer = function (data) {
            const newData = [];
            data.forEach(function (row) {
                newData.push(row);
            });
            return newData;
        };

        if (vm.lotId) {
            vm.isLongSharesTransactionsLoaded = false;
            const dataPromise = vm.transactionSvc.getLongSharesTransactions(vm.lotId);
            vm.txnDatasourcePromise = dataPromise;
            vm.txnDatasourcePromise.then(function (response) {
                vm.longsharestransactions = response.data;
                vm.isLongSharesTransactionsLoaded = true;
            });
        }

        vm.txnActionList = [];
    }
})();