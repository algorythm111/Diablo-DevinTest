(function() {
    "use strict";

    angular.module("util").filter("floorNumber", floorNumberFilter);
    floorNumberFilter.$inject = ["$filter"];

    function floorNumberFilter($filter) {
        return function(input) {
            var inputAsNumber = typeof input !== "number" ? Number(input) : input;
            return isNaN(inputAsNumber) ? input : $filter("number")(Math.floor(inputAsNumber), 0);
        };
    }
})();
