(function () {
    "use strict";

    angular.module("util").filter("yesNo", yesNoFilterFunc);
    yesNoFilterFunc.$inject = [];

    function yesNoFilterFunc() {
        return function (input, unknownVal) {
            if (typeof input === "boolean") {
                return input ? "Yes" : "No";
            } else {
                return unknownVal || "";
            }
        };
    }
})();