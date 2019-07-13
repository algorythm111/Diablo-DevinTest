(function () {
    "use strict";
    angular.module("admin.transactions").controller("adminTransactionsLongSharesController", ctrlFn);

    ctrlFn.$inject = ["$state", "transactionSvc", "uiAlertsService", "$confirm", "$q", "$scope", "$uibModal"];
    function ctrlFn($state, transactionSvc, uiAlertsService, $confirm, $q, $scope, $uibModal) {

        var vm = this;
        vm.pageName = "Long Shares";
        vm.transactionSvc = transactionSvc;
        vm.selectedLongShares = [];
        vm.spinnerStatus = { active: false };
        vm.transactionSvc.isInitialized.initialized = false;
        vm.columnDefs = [
            { field: "lotid",                   displayName: "LSID",                 visible: false },
            { field: "equityholdercode",        displayName: "PARTICIPANT ID",       visible: true },
            { field: "name",                    displayName: "NAME",                 visible: true },
            { field: "numberofshares",          displayName: "SHARES HELD",          visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: "number" },
            { field: "sharessold",              displayName: "SHARES SOLD",          visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: "number" },
            { field: "availableshares",         displayName: "SHARES OUTSTANDING",   visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: "number" },
            { field: "costbasis",               displayName: "COST BASIS",           visible: true, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency' },
            { field: "lotdate",                 displayName: "ISSUE DATE",           visible: true, cellClass: 'grid-align-center',       headerCellClass: 'grid-align-center',              cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date' },
            { field: "status",                  displayName: "STATUS",               visible: true },
            { field: "sourceevent",             displayName: "SOURCE TYPE",          visible: true },
            { field: "sourceid",                displayName: "SOURCE ID",            visible: true },
            { field: "granttype",               displayName: "GRANT TYPE",           visible: true },
            { field: "taxpaymentmethod",        displayName: "TAX PAYMENT METHOD",   visible: true },
            { field: "grantpricepaymentmethod", displayName: "GRANT PAYMENT METHOD", visible: true },
            { field: "securityname",            displayName: "UNDERLYING SECURITY",  visible: false }            
        ];

        vm.actionList = [];
        vm.onclickfunc = function (rowEntity) {
            $state.go("Transactions.LongShares.Details", { id: rowEntity.lotid });
        };

        vm.dataTransformer = function (data) {
            var newData = [];
            data.forEach(function (row) {
                newData.push(row);
            });
            return newData;
        };

        var dataPromise = vm.transactionSvc.getLongSharesList();
        vm.datasourcePromise = dataPromise;
        vm.datasourcePromise.then(function (response) {
            vm.transactionSvc.isInitialized.initialized = true;
        });

        $scope.$watch(function () {
            return vm.selectedRows;
        }, function () {

            //vm.actionList[0].disabled = vm.selectedRows.length === 0;
        });
    }
})();