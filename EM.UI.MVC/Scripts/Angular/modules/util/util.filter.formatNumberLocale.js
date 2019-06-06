(function () {
    'use strict';

    angular.module('util').filter('formatNumberLocale', filterFn);
     
    filterFn.$inject = ["$filter", "$locale"];

    function filterFn($filter, $locale) {

        var formats = $locale.NUMBER_FORMATS;

        return function (input, dec) {
            if (typeof (input) !== "undefined") {
                var precision = isNaN(precision = Math.abs(dec)) ? 0 : dec,
                    dsep = $locale.NUMBER_FORMATS.DECIMAL_SEP,
                    tsep = $locale.NUMBER_FORMATS.GROUP_SEP,
                    s = input < 0 ? "-" : "",
                    i = String(parseInt(input = Math.abs(Number(input) || 0).toFixed(precision))),
                    j = (j = i.length) > 3 ? j % 3 : 0;

                var result = (j ? i.substr(0, j) + tsep : "") +
                    i.substr(j).replace(/(\d{3})(?=\d)/g, "$1" + tsep) +
                    (precision ? dsep + Math.abs(input - i).toFixed(precision).slice(2) : "");
                return result;
            }
        };

    };

})();