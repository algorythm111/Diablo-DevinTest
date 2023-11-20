(() => {

    angular.module('util').filter('companyShare', filterFactoryFunction);

    filterFactoryFunction.$inject = ["$filter", "$localStorage"];

    function filterFactoryFunction($filter: IAppFilterService, $localStorage: LocalStorageService) {
        const formatNumberLocale = $filter('formatNumberLocale');
        const precision = $localStorage.userProfileLocal.sharePrecision;
        return (input) => {
            if (!input) return input;
            return formatNumberLocale(input, precision);
        };
    }
})();
