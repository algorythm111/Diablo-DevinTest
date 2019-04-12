(function() {
    angular.module("admin.transactions").controller("adminTransactionsDividendsDetailListController", ctrlFn);

    ctrlFn.$inject = ["$q", "dividendsService", "$localStorage"];

    function ctrlFn($q, dividendsService, $localStorage) {
        var vm = this;
        vm.dividendsService = dividendsService;
        var precision = $localStorage.userProfileLocal.deuPrecision;
        vm.spinnerStatus = {
            active: true
        }
        vm.columnDefs = [
                { field: "name", displayName: "NAME", enableColumnMenu: false, minWidth: 150, visible: true },
                { field: "equityHolderCode", displayName: "PARTICIPANT ID", enableColumnMenu: false, minWidth: 150 , visible: true },
                { field: "awardDate", displayName: "GRANT DATE", enableColumnMenu: false, cellFilter: "date:'MM/dd/yyyy'", filterCellFiltered: true, type: 'date', cellClass: 'grid-align-center', headerCellClass: 'grid-align-center', minWidth: 150 , visible: true },
                { field: "awardNumber", displayName: "GRANT NUMBER", enableColumnMenu: false, minWidth: 150 , visible: true },
                { field: "sequenceNumber", displayName: "SEQUENCE NUMBER", enableColumnMenu: false, minWidth: 150 , visible: true },
                { field: "sharesHeld", displayName: "SHARES/UNITS HELD", enableColumnMenu: false, minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', type: "number", cellFilter: formatNumber(), visible: true },
                { field: "totalPayment", displayName: "CASH VALUE", enableColumnMenu: false, type: "number", cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: 'customCurrency', minWidth: 150 , visible: true },
                { field: "sharesPaid", displayName: "DIV/DE SHARES", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: formatNumber() , visible: true },
                { field: "vestedUnits", displayName: "VESTED DE SHARES", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: formatNumber() , visible: true },
                { field: "unvestedUnits", displayName: "UNVESTED DE SHARES", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: formatNumber(), visible: true },
                { field: "cancelledShares", displayName: "CANCELLED DE SHARES", enableColumnMenu: false, type: "number", minWidth: 150, cellClass: 'grid-align-number-right', headerCellClass: 'grid-align-number-right-header', cellFilter: formatNumber(), visible: true }
        ];
        function formatNumber() {
            return 'formatNumberLocale:' +precision;
        }
        vm.actionList = [];
        vm.dataPager = function (pageSize, pageNum) {
            var deferredValue = $q.defer();
            var dividendTransactionsPromise = vm.dividendsService.getDividendTransactions(pageSize, pageNum);
            var divEquivPromise = vm.dividendsService.getDividendEquivalentTransactions(pageSize, pageNum);
            $q.all([dividendTransactionsPromise, divEquivPromise]).then(function (values) {
                var combined = { data: [], totalResults: 0 };
                var datas = _.union(values[0].data, values[1].data);
                combined.data = datas;
                combined.totalResults = values[0].totalResults + values[1].totalResults;
                combined.data.forEach(function (divItem) {
                    if (angular.isDefined(divItem.totalPayment)) {
                        divItem.totalPayment = parseFloat(divItem.totalPayment.toString().match(/^-?\d+(?:\.\d{0,2})?/)[0]);
                    }
                });
                deferredValue.resolve(combined);
            }, function () {

            });
            return deferredValue.promise;
        }
    }
})();