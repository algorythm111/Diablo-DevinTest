(function() {
    'use strict';

    angular.module('util').filter('customNumberFilter', filterFn);

    filterFn.$inject = ["$filter", "$locale"];

    function filterFn($filter, $locale) {
        
        var formats = $locale.NUMBER_FORMATS;
        return function (input, precision) {
            if (angular.isNumber(input)) {

                var formattedValue = $filter("number")(Number(input), angular.isNumber(precision) ? precision : 0);

                var decimalPosition = formattedValue.indexOf(formats.DECIMAL_SEP);
                if (decimalPosition === -1) return formattedValue;

                var whole = formattedValue.substring(0, decimalPosition);
                var decimal = (Number(formattedValue.substring(decimalPosition)) || "").toString();

                return whole + decimal.substring(1);
            }
            return input;
        };

    };

})();