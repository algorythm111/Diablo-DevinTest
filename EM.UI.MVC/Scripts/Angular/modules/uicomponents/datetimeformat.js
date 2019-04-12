(function () {
    'use strict';
    angular.module("uic").filter("datetimeformat", directiveFn);
    directiveFn.$inject = ["$filter", "$localStorage"];

    function directiveFn($filter, $localStorage) {
        return function (value) {
            if (!value) { return ''; }
            var parts = value.split('/');
            var year = parts[2];
            // Please pay attention to the month ;JavaScript counts months from 0:
            // January - 0, February - 1, etc.
            var month = parts[0]-1;
            var day = parts[1];
            var mydate = new Date(year, month, day);
            var dateFormat = angular.isDefined($localStorage.companyDateFormat) ? $localStorage.companyDateFormat.toUpperCase() : 'MM/DD/YYYY';
            var formattedDate = moment(mydate).format(dateFormat);
            return formattedDate;

        };
    };
     
})();