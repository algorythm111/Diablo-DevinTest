(function () {
    'use strict';

    angular.module('util').filter('companyDate', filterFactoryFunction);

    filterFactoryFunction.$inject = ["$filter", "profileState"];

    function filterFactoryFunction($filter: ng.IFilterService, profileState: ProfileState) {
        var angularDateFilter = $filter('date');
        var format = getDateFormat(profileState.storage?.companyDateFormat);
        return (input) => angularDateFilter(input, format);
    }

    function getDateFormat(companyDateFormat: string) {
        switch (companyDateFormat) {
            case 'MM/DD/YYYY': return 'MM/dd/yyyy';
            case 'DD/MM/YYYY': return 'dd/MM/yyyy';
            default: return 'shortDate';
        }
    }
})();
