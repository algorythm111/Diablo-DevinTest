(function() {
    "use strict";

    customPercentageFilter.$inject = ["$filter"];
    angular.module("util").filter("percentage", customPercentageFilter);

    function customPercentageFilter($filter) {
        return function(value, precision) {
            var result = value;
        
            if (angular.isNumber(value)) {

                if (angular.isDefined(precision) && angular.isNumber(precision)) {
                    return $filter("number")(result.toFixed(0), precision) + "%";
                }

                if (result % 1 === 0) {
                    result = $filter("number")(result, 2) + "%";
                } else {
                    var resultArray = result.toString().split("."),
                        wholeNumber = $filter("number")(Number(resultArray[0])),
                        floatNumber = resultArray[1].length < 2
                                          ? result.toFixed(2).toString().split(".")[1]
                                          : resultArray[1];
                    result = wholeNumber + "." + floatNumber + "%";
                }
            }

            return result;
        };
    }
})();
