(function () {
  angular.module("settings.util").controller("settingsUtilitiesForeignExchangeRatesListController", ctrlFn);

  ctrlFn.$inject = ["utilitiesMainSvc", "currencyExchangeRatesGateway", "$scope", "$q"];

  function ctrlFn(utilitiesMainSvc, currencyExchangeRatesGateway, $scope, $q) {

    var vm = this;

    vm.pagesLoaded = 1;
    vm.pageSize = 100;
    vm.utilitiesMainService = utilitiesMainSvc;
    vm.utilitiesMainService.isInitialized.intialized = true;

    vm.spinner = {
      active: false
    };

    vm.pageName = "Foreign Exchange Rates";
    vm.columnDefs = [
      { field: 'timeStamp', displayName: 'TIME STAMP', visible: false, enableColumnMenu: false },
      { field: 'openingRate', displayName: 'OPENING RATE', visible: false, enableColumnMenu: false },
      { field: 'highRate', displayName: 'HIGH RATE', visible: false, enableColumnMenu: false },
      { field: 'lowRate', displayName: 'LOW RATE', visible: false, enableColumnMenu: false },
      { field: 'averageRate', displayName: 'AVERAGE RATE', visible: false, enableColumnMenu: false },

      { field: 'date', displayName: 'DATE', type: "date", visible: true, enableColumnMenu: false, cellFilter: 'date:"MM/dd/yyyy hh:mm a"', filterCellFiltered: true, },
      { field: 'currencySymbol', displayName: 'CURRENCY SYMBOL', visible: true, enableColumnMenu: false },
      { field: 'currencyName', displayName: 'CURRENCY NAME', visible: true, enableColumnMenu: false },
      { field: 'closingRate', displayName: 'CLOSING RATE', type: 'number', visible: true, enableColumnMenu: false },
    ];

    vm.datasource = { data: [] };

    $scope.selectedUsers = { rows: [] };

    var dateFrom = new Date();
    dateFrom.setDate(dateFrom.getDate() - 30);
    var dateTo = new Date();
    var defer = $q.defer();
    var filterOptionsObj = [];
    var filter1 = { id: 'dateFrom', value: dateFrom };
    var filter2 = { id: 'dateTo', value: dateTo };
    filterOptionsObj.push(filter1);
    filterOptionsObj.push(filter2);
    defer.resolve(filterOptionsObj);
    vm.serverFilters = defer.promise;

    vm.actionList = [
    ];

    vm.dataPager = function (pageSize, pageNum, asOfDate, filters, sort) {

      if (angular.isUndefined(filters)) {
        filters = {}
      }

      var deferredValue = $q.defer();

      var promise = currencyExchangeRatesGateway.getCurrencyRateByDateRange(dateFrom.toISOString().substr(0, 10), dateTo.toISOString().substr(0, 10), filters, sort);
      
      promise.then(function (result) {

        var data = [];
        result.response.forEach(function (item) {
          item.data.forEach(function(rate) {
            data.push({
              timeStamp: rate.createDate,
              openingRate: rate.openRate,
              highRate: rate.highRate,
              lowRate: rate.lowRate,
              averageRate: rate.averageRate,
              date: rate.asOfDate,
              currencySymbol: item.targetCurrency,
              currencyName: null,
              closingRate: rate.closeRate
            })
          });
        });

        vm.pagesLoaded = 1;
        vm.pageSize = data.length;

        deferredValue.resolve({
          data: data,
          totalResults: data.length,
          totalRecords: data.length
        });
      });
      return deferredValue.promise;
    }

  }
})();