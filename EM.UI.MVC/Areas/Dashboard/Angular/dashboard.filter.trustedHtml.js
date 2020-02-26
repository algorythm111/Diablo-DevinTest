"use strict";
(function () {
    angular.module("dashboard").filter("trust", trustFn);
    trustFn.$inject = ["$sce", "$filter"];
    function trustFn($sce, $filter) {
        return function (htmlCode) {
            return $sce.trustAsHtml(htmlCode);
        };
    }
})();
//# sourceMappingURL=dashboard.filter.trustedHtml.js.map