"use strict";
(function () {
    "use strict";
    angular.module("settings.accounting").controller("settingsAccountingPeerGroupVolatilityDetailsController", ctrlFn);
    ctrlFn.$inject = ["accountingSvc", "peerGroupVolatility", "$http", "$location", "reportPopupSvc", "$uibModalInstance"];
    function ctrlFn(accountingSvc, peerGroupVolatility, $http, $location, reportPopupSvc, $uibModalInstance) {
        var vm = this;
        vm.pgv = peerGroupVolatility;
        vm.pgv.calculationStartDate = new Date(vm.pgv.calculationStartDate);
        vm.accountingSvc = accountingSvc;
        vm.downloadingPrices = false;
        vm.runningReport = false;
        var protocol = $location.protocol();
        var host = $location.host();
        var standardReportURL = protocol + "://" + host + "/em/Reports/StandardV1";
        var standardLaunchUrl = protocol + "://" + host + "/em/Reports/LauncherV1";
        vm.printSummary = function () {
            vm.runningReport = true;
            vm.reportFilterItems = {
                isSummary: false,
                reportCode: 'PeerGrp_Vol_Calc',
                isBirtReport: false,
                isCustomBirt: false,
                useLegacyReport: false,
                includeCsv: false,
                emailOnComplete: false,
                emailAddress: false,
                filters: [
                    {
                        filterType: "DropDown",
                        filterCode: "Security",
                        reportFilterItems: [
                            {
                                id: vm.pgv.id,
                                value: vm.pgv.id,
                                isSelected: false
                            }
                        ]
                    },
                    {
                        filterType: "DateRange",
                        filterCode: "ReportDateRange",
                        filterName: "Report Date Range:",
                        reportFilterItems: [
                            { value: vm.pgv.calculationStartDate },
                            { value: vm.pgv.calculationEndDate }
                        ]
                    }
                ]
            };
            $http.post(standardReportURL, vm.reportFilterItems)
                .then(function (data, textStatus, jqXhr) {
                vm.runningReport = false;
                reportPopupSvc.popUpPrint(data, standardLaunchUrl, "Peer Group Volatility Calculation");
            });
        };
        vm.getPrices = function () {
            vm.downloadingPrices = true;
            var promise = vm.accountingSvc.getPeerGroupVolatilityRatePrices(vm.pgv.id);
            promise.then(function (result) {
                var headers = [
                    {
                        tickerSymbol: "Ticker Symbol",
                        tickerName: "Ticker Name",
                        tickerPrice: "Ticker Price",
                        priceDate: "Price Date"
                    }
                ];
                headers.concat(result.data);
                var json = JSON.stringify(result.data);
                var csv = ConvertToCSV(json);
                var exportedFilenmae = 'Peer Group Volatility Calculation Prices.csv';
                var blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
                if (navigator.msSaveBlob) { // IE 10+
                    navigator.msSaveBlob(blob, exportedFilenmae);
                }
                else {
                    var link = document.createElement("a");
                    if (link.download !== undefined) { // feature detection
                        // Browsers that support HTML5 download attribute
                        var url = URL.createObjectURL(blob);
                        link.setAttribute("href", url);
                        link.setAttribute("download", exportedFilenmae);
                        link.style.visibility = 'hidden';
                        document.body.appendChild(link);
                        link.click();
                        document.body.removeChild(link);
                    }
                }
            });
            promise.finally(function () {
                vm.downloadingPrices = false;
            });
        };
        //exit notificaion ui
        vm.exit = function () {
            $uibModalInstance.dismiss();
        };
        function ConvertToCSV(objArray) {
            var array = typeof objArray != 'object' ? JSON.parse(objArray) : objArray;
            var str = '';
            for (var i = 0; i < array.length; i++) {
                var line = '';
                for (var index in array[i]) {
                    if (line != '')
                        line += ',';
                    line += array[i][index];
                }
                str += line + '\r\n';
            }
            return str;
        }
    }
})();
//# sourceMappingURL=settings.accounting.ctrl.peerGroupVolatilityDetails.js.map