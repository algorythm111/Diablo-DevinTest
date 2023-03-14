(function () {
    'use strict';

    angular.module('util').filter('companyDateTime', filterFactoryFunction);

    filterFactoryFunction.$inject = ["$filter", "profileState"];

    function filterFactoryFunction($filter: ng.IFilterService, profileState: ProfileState) {
        var angularDateFilter = $filter('date');
        var format = getDateTimeFormat(profileState.storage.companyDateFormat);
        return (input) => angularDateFilter(input, format);
    }

    function getDateTimeFormat(companyDateFormat: string) {
        switch (companyDateFormat) {
            case 'MM/DD/YYYY': return 'MM/dd/yyyy h:mm:ss a';
            case 'DD/MM/YYYY': return 'dd/MM/yyyy h:mm:ss a';
            default: return 'short';
        }
    }
})();
