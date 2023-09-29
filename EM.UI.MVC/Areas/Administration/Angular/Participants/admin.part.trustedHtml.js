"use strict";
(function () {
    angular.module("admin.participants").filter("trust", trustFn);
    trustFn.$inject = ["$sce", "$filter"];
    function trustFn($sce, $filter) {
        return function (htmlCode, isNumeric) {
            if (!isNaN(htmlCode) && isNumeric) {
                return $filter('number')(htmlCode, 2);
            }
            else if (typeof htmlCode === 'string') {
                return $sce.trustAsHtml(htmlCode);
            }
            return htmlCode;
        };
    }
})();
//# sourceMappingURL=admin.part.trustedHtml.js.map