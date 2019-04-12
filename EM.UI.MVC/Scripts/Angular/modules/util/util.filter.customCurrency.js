(function () {

    'use strict';

    angular.module('util').filter('customCurrency', filterFn);

    filterFn.$inject = ["$filter"];

    function filterFn($filter) {
        return function(input, precision) {

            var customCurrency;
            if (angular.isNumber(input)) {

                var inputAry;
                var wholeNumber;
                var floatNumber;

                if (angular.isDefined(precision) && angular.isNumber(precision)) {
                    return $filter("number")(input, precision);
                }

                if (input % 1 === 0) {
                    customCurrency = $filter("number")(input, 2);
                } else {
                    inputAry = input.toString().split('.');
                    wholeNumber = $filter("number")(Number(inputAry[0]));
                    floatNumber = inputAry[1].length < 2 ? input.toFixed(2).toString().split('.')[1] : inputAry[1];
                    customCurrency = wholeNumber + "." + floatNumber;
                }

                return customCurrency;
            }
            return input;
        };
    };
})();
