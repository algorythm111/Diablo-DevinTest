(function() {
    
    angular.module('settings.accounting').controller('settingsAcctStatVolatilityCalcController', controllerFn);

    controllerFn.$inject = ["accountingSvc", "modalAlertService", "accountingGatewaySvc", "$q", "$uibModal", "$uibModalInstance", "securityId", "asOfDate", "$localStorage", "$scope"];

    function controllerFn(accountingSvc, modalAlertService, accountingGatewaySvc, $q, $uibModal, $uibModalInstance, securityId, asOfDate, $localStorage, $scope) {
        var vm = this;
        vm.calculating = false;
        vm.values = {
            yearsBeforeAsOfDate: 0,
            beginDate: angular.copy(asOfDate)
    };
        vm.selectedDates = [];
        vm.fromDate = null;
        vm.toDate = null;
        vm.sdDeviation = null;
        vm.effectiveDateStr = asOfDate.toLocaleDateString();

        vm.gridOptions = {
            columnDefs:
            [
                { field: 'fromDate', enableColumnMenu: false, displayName: 'From', filterCellFiltered: true, cellFilter: 'date:"MM/dd/yyyy"'},
                { field: 'toDate', enableColumnMenu: false, displayName: 'To', filterCellFiltered: true, cellFilter: 'date:"MM/dd/yyyy"'}
            ]
        };
        vm.gridOptions.selectionRowHeaderWidth = 80;
        vm.gridOptions.enableRowSelection = true;
        vm.gridOptions.enableSelectAll = true;

        vm.gridOptions.onRegisterApi = function (gridApi) {
            $scope.gridApi = gridApi;

            gridApi.selection.on.rowSelectionChanged($scope,
                function () {
                    vm.selectedDates = gridApi.selection.getSelectedRows();
                });

            gridApi.selection.on.rowSelectionChangedBatch($scope,
                function () {
                    vm.selectedDates = gridApi.selection.getSelectedRows();
                });
        };

        vm.safeForReadOnly = $localStorage.userProfileLocal.securityLevel >= 2;
        vm.calculate = function () {

            var blackOutDaysList = [];
            vm.gridOptions.data.forEach(function(dateRange) {
                var days = (((dateRange.toDate - dateRange.fromDate) / 86400000));
                for (var i = 0; i <= days; i++) {
                    var date = angular.copy(dateRange.fromDate);
                    date.setDate(date.getDate() + i);
                    blackOutDaysList.push(date);
                }
            });

            var values = {
                asOfDate: asOfDate,
                beginDate: vm.values.beginDate,
                blackOutDates: blackOutDaysList,
                securityId: securityId,
                yearsBeforeAsOfDate: vm.values.yearsBeforeAsOfDate
            }
            var calculateStatisticalVolatilityPromise = accountingSvc.calculateStatisticalVolatility(values);
            calculateStatisticalVolatilityPromise.then(function (data) {
                vm.averagePrice = data.averagePrice;
                vm.calculatedValue = data.calculatedValue;
                vm.numberOfPricesConsidered = data.numberOfPricesConsidered;
                vm.pricingDetails = data.pricingDetails;
                    vm.fromDate = vm.values.beginDate;
                    vm.toDate = asOfDate;
            });
        }

        vm.calculateBeginDate = function () {
            if (angular.isDefined(vm.values.yearsBeforeAsOfDate)) {
                var effectiveDate = angular.copy(asOfDate);
                var lookbackValue = vm.values.yearsBeforeAsOfDate * 365.25; // 365.25 is a year
                if (!vm.values.beginDate) {
                    vm.values.beginDate = angular.copy(asOfDate);
                }
                var newDate = new Date(effectiveDate.setDate(effectiveDate.getDate() - Math.round(lookbackValue)));
                vm.values.beginDate = newDate;
            }
        }

        vm.addBlackOutDateRange = function () {

            // validation
            if (!(angular.isDefined(vm.values.fromBlackOutDate) && angular.isDefined(vm.values.toBlackOutDate))) {

                modalAlertService.clearAlerts();
                modalAlertService.createErrorAlert("Date ranges required.");
                return;
            }

            vm.values.fromBlackOutDate.setHours(0, 0, 0, 0);
            vm.values.toBlackOutDate.setHours(0, 0, 0, 0);
            var fromTime = vm.values.fromBlackOutDate.getTime();
            var toTime = vm.values.toBlackOutDate.getTime();

            if (fromTime > toTime) {
                modalAlertService.clearAlerts();
                modalAlertService.createErrorAlert("Invalid date ranges.");
                return;
            }

            // check duplicate
            for (var i = 0, m = vm.gridOptions.data.length; i < m; i++) {
                vm.gridOptions.data[i].fromDate.setHours(0, 0, 0, 0);
                vm.gridOptions.data[i].toDate.setHours(0, 0, 0, 0);
                var curFromTime = vm.gridOptions.data[i].fromDate.getTime();
                var curToTime = vm.gridOptions.data[i].toDate.getTime();
                if (fromTime === curFromTime && toTime === curToTime) {
                    modalAlertService.clearAlerts();
                    modalAlertService.createErrorAlert("Date ranges already exists.");
                    return;
                }
            }

            // add date range
            var dateObject = {
                fromDate: vm.values.fromBlackOutDate,
                toDate: vm.values.toBlackOutDate
            }
            vm.gridOptions.data.push(dateObject);

            // change grid height
            var num = Number(vm.dateRangeGridHeight.match(/\d+/g)[0]); //ex. "33vh".match(/\d+/g) returns ["33"]
            if (num < 24) {
                vm.dateRangeGridHeight = vm.gridOptions.data.length * 4 + "vh";
            }
        }

        vm.removeSelectedDate = function () {
            var index = 0;
            var originalList = angular.copy(vm.gridOptions.data);
            for (var i = 0, m = vm.gridOptions.data.length; i < m; i++) {
                var row = vm.gridOptions.data[i];
                row.fromDate.setHours(0, 0, 0, 0);
                row.toDate.setHours(0, 0, 0, 0);
                var curFromTime = row.fromDate.getTime();
                var curToTime = row.toDate.getTime();

                for (var j = 0, n = vm.selectedDates.length; j < n; j++) {
                    var item = vm.selectedDates[j];
                    item.fromDate.setHours(0, 0, 0, 0);
                    item.toDate.setHours(0, 0, 0, 0);
                    var fromTime = item.fromDate.getTime();
                    var toTime = item.toDate.getTime();

                    if (curFromTime === fromTime && curToTime === toTime) {
                        originalList.splice(index, 1);
                        index--;
                    }
                }
                index++;
            }

            vm.gridOptions.data = originalList;

            if (vm.gridOptions.data.length === 0) {
                $scope.gridApi.selection.clearSelectedRows();
            }

        }

        vm.UseCalculatedValue = function() {
            var result = {};
            result.calculatedValue = vm.calculatedValue;
            return $uibModalInstance.close(result);
        }

        vm.cancel = function() {
            $uibModalInstance.dismiss('cancel');
        }
        vm.downloadPricingDetails = function () {
            var csvContent = "PRICEDATE,PRICE,PREVPRICE,PECENT_DIFFERENCE\n";
            vm.pricingDetails.forEach(function(pricing, index) {
                var dataString = pricing["priceDate"] + "," + pricing["price"] + "," + pricing["previousPrice"] + "," + pricing["percentDifference"];

                csvContent += index < vm.pricingDetails.length ? dataString + "\n" : dataString;
            });
            var blob = new Blob([csvContent], { type: "text/csv;charset=utf-8;" });

            if (navigator.msSaveBlob) { // IE 10+
                navigator.msSaveBlob(blob, "csvname.csv")
            } else {
                var link = document.createElement("a");
                if (link.download !== undefined) { // feature detection
                    // Browsers that support HTML5 download attribute
                    var url = URL.createObjectURL(blob);
                    link.setAttribute("href", url);
                    link.setAttribute("download", "input.csv");
                    link.style = "visibility:hidden";
                    document.body.appendChild(link);
                    link.click();
                    document.body.removeChild(link);
                }
            }
        }
    }
})()
