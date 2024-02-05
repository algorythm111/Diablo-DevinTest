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
                let regex = /,/g;
                let str = cellValue.replace(regex, '');
                let strSearchteam = searchTerm.replace(/\\/gi, "");
                return (new RegExp(strSearchteam, 'i')).test(str);
            }
        }
    }
})();