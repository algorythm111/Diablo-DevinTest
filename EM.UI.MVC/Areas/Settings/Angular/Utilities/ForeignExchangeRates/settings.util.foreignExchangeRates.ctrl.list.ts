(function () {
  angular.module("settings.util").controller("settingsUtilitiesForeignExchangeRatesListController", ctrlFn);

  ctrlFn.$inject = ["utilitiesMainSvc", "currencyExchangeRatesGateway", "$scope", "$q", "$localStorage"];

  function ctrlFn(utilitiesMainSvc, currencyExchangeRatesGateway, $scope, $q, $localStorage) {

    var vm = this;

    var userProfile = $localStorage["userProfileLocal"] || {};
    vm.foreignExchangeRateEnabled = userProfile.foreignExchangeRateEnabled;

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

      { field: 'date', displayName: 'DATE', type: "date", visible: true, enableColumnMenu: false, filterCellFiltered: true, cellFilter: "date:'MM/dd/yyyy'", filter: { type: "date" }},
      { field: 'currencySymbol', displayName: 'CURRENCY SYMBOL', visible: true, enableColumnMenu: false },
      { field: 'currencyName', displayName: 'CURRENCY NAME', visible: true, enableColumnMenu: false },
      { field: 'closingRate', displayName: 'CLOSING RATE', type: 'number', visible: true, enableColumnMenu: false },
    ];

    vm.datasource = { data: [] };

    var rowsCount = 1;
    vm.dataPager = function (pageSize, pageNum, asOfDate, filters, sort) {

      if (angular.isUndefined(filters)) {
        filters = {}
      }

      var deferredValue = $q.defer();

      var dateFrom = new Date();
      dateFrom.setMonth(dateFrom.getMonth() - pageNum);
      var dateTo = new Date();
      dateTo.setMonth(dateTo.getMonth() - (pageNum - 1));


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

        //rowsCount += data.length;
        rowsCount += 100;

        deferredValue.resolve({
          data: data,
          totalResults: rowsCount,
          totalRecords: rowsCount
        });
      });
      return deferredValue.promise;
    }

  }
})();