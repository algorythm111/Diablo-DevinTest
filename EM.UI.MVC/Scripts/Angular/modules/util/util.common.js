"use strict";
/*
 * Common place to add reusable functions
 */
(function () {
    'use strict';
    angular.module('util').factory('commonSvc', CommonSvc);
    function CommonSvc() {
        return {
            // custom filtering logic for currency
            searchCurrency: function (searchTerm, cellValue) {
                var regex = /,/g;
                var str = cellValue.replace(regex, '');
                var strSearchteam = searchTerm.replace(/\\/gi, "");
                return (new RegExp(strSearchteam, 'i')).test(str);
            }
        };
    }
})();
//# sourceMappingURL=util.common.js.map