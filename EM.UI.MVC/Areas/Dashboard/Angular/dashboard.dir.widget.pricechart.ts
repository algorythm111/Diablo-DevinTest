(function () {
    angular.module('dashboard').directive('widgetPriceChart', dirFn);

    function dirFn() {
        var widgetTemplateLoc = "/em/Areas/Dashboard/Angular/dashboard.tmpl.widget.pricechart.html";

        function controller($scope) {
            this.$onInit = () => {
                // bindings
                var vm = this;
                vm.isLoading = true;
                vm.dataPromise = this.dataPromise;
                $scope.options = {
                    chart: {
                        type: 'lineChart',
                        height: 240,
                        x: function (d) { return d.x; },
                        y: function (d) { return d.y; },
                        showValues: true,
                        valueFormat: function (d) {
                            return d3.format(',.4n')(d);
                        },
                        transitionDuration: 500,
                        xAxis: {

                            tickFormat: function (d) {
                                return d3.time.format("%m/%d/%y")(new Date(d));
                            },
                            ticks: 5,
                            showMaxMin: false
                        },
                        yAxis: {
                            axisLabel: 'Price',
                            axisLabelDistance: 30,
                            ticks: 5
                        },
                        forceY: 0
                    }
                }

                $scope.data = [];

                // resolve data
                vm.dataPromise.then(function (data) {
                    var chartData = [];
                    var lowestPrice = 1000;
                    var highestPrice = 0;
                    data.forEach(function (security) {
                        var points = [];
                        security.prices.forEach(function (price) {
                            if (price.closePrice < lowestPrice) { lowestPrice = price.closePrice; }
                            if (price.closePrice > highestPrice) { highestPrice = price.closePrice; }
                            var point = {
                                x: new Date(price.priceDate),
                                y: price.closePrice
                            }
                            points.push(point);
                        });
                        var item = {
                            key: security.securityName,
                            values: points
                        }
                        chartData.push(item);
                    });

                    // set y-axis bounds
                    var lowMark = Math.round(lowestPrice - 2);
                    var highMark = Math.round(highestPrice + 2);
                    $scope.options.chart.forceY = [lowMark, highMark];

                    // find the earliest date as our zero point for backfilling empty data points
                    var earliestDate = new Date();
                    chartData.forEach(function (item) {
                        item.values.forEach(function (priceItem) {
                            if (priceItem.x < earliestDate) {
                                earliestDate = priceItem.x;
                            }
                        });
                    });

                    // backfill empty data points for missing elements. each security must have 10 elements
                    chartData.forEach(function (item) {
                        if (item.values.length !== 10) {
                            var emptyValues = [];
                            for (var i = 0; i < 10 - item.values.length; i++) {
                                var emptyItem = {
                                    x: earliestDate,
                                    y: 0
                                }
                                emptyValues.push(emptyItem);
                            }
                            emptyValues.forEach(function (emptyValue) {
                                item.values.unshift(emptyValue);
                            });
                        }
                    });

                    $scope.data = chartData;
                    vm.isLoading = false;
                });
            };

        }

        return {
            restrict: 'EA',
            scope:
            {
                // data source to be used for the widget
                dataPromise: '=data'
            },
            controller: ['$scope', controller],
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: widgetTemplateLoc
        }

    }


})();