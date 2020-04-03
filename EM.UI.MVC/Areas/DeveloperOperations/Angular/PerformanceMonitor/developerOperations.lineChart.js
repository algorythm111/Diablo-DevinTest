"use strict";
angular.module('developeroperations').directive('chart', function () {
    var ddo = {
        restrict: 'E',
        template: '<div></div>',
        transclude: true,
        replace: true,
        scope: false,
        link: function (scope, element, attrs) {
            console.log('oo', attrs, scope[attrs.formatter]);
            var opt = {
                chart: {
                    renderTo: element[0],
                    type: 'line',
                    marginRight: 130,
                    marginBottom: 40,
                    height: 740
                },
                title: {
                    text: attrs.title,
                    x: -20 // center
                },
                subtitle: {
                    text: attrs.subtitle,
                    x: -20
                },
                xAxis: {
                    tickInterval: 1,
                    title: {
                        text: attrs.xname
                    }
                },
                plotOptions: {
                    lineWidth: 0.5
                },
                yAxis: {
                    title: {
                        text: attrs.yname
                    },
                    tickInterval: (attrs.yinterval) ? new Number(attrs.yinterval) : null,
                    max: attrs.ymax,
                    min: attrs.ymin
                },
                tooltip: {
                    formatter: scope[attrs.formatter] || function () {
                        return '<b>' + this.y + '</b>';
                    }
                },
                legend: {
                    layout: 'vertical',
                    align: 'right',
                    verticalAlign: 'top',
                    x: -10,
                    y: 100,
                    borderWidth: 0
                },
                series: [
                    {
                        name: 'test',
                        data: [7.0, 6.9, 9.5, 14.5, 18.2, 21.5, 25.2, 26.5, 24.3, 26.5, 23.4, 12.0]
                    }
                ]
            };
            //Update when charts data changes
            scope.$watch(function (scope) {
                return JSON.stringify({
                    xAxis: {
                        categories: scope[attrs.xdata]
                    },
                    series: scope[attrs.ydata]
                });
            }, function (news) {
                console.log('ola');
                //if (!attrs) return; 
                var newsObj = JSON.parse(news);
                if (!newsObj.series)
                    return;
                angular.extend(opt, newsObj);
                console.log('opt.xAxis.title.text', opt);
                //DEVNOTE: comment this out, there seem to be no references to Highcharts and the var goes out of scope immediately.
                //var chart = new Highcharts.chart(opt);
            });
        }
    };
    return ddo;
});
//# sourceMappingURL=developerOperations.lineChart.js.map