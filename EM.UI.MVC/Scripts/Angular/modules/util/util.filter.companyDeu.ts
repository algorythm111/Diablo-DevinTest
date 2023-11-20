(() => {

    angular.module('util').filter('companyDeu', filterFactoryFunction);

    filterFactoryFunction.$inject = ["$filter", "$localStorage"];

    function filterFactoryFunction($filter: IAppFilterService, $localStorage: LocalStorageService) {
        const formatNumberLocale = $filter('formatNumberLocale');
        const precision = $localStorage.userProfileLocal.deuPrecision;
        return (input) => {
            if (!input) return input;
            return formatNumberLocale(input, precision);
        };
    }
})();
