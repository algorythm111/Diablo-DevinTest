(function () {

    angular.module('util').filter('companyDate', filterFactoryFunction);

    filterFactoryFunction.$inject = ["$filter", "profileState"];

    function filterFactoryFunction($filter: ng.IFilterService, profileState: ProfileState) {
        const filterDate = $filter('date');
        const format = getDateFormat(profileState.storage?.companyDateFormat);
        return (input) => {
            if (!input) return input;
            let date = new Date(input);
            if (isNaN(date.getTime())) {
                date = input;
            }
            return filterDate(date, format);
        };
    }

    function getDateFormat(companyDateFormat: string) {
        switch (companyDateFormat) {
            case 'MM/DD/YYYY': return 'MM/dd/yyyy';
            case 'DD/MM/YYYY': return 'dd/MM/yyyy';
            default: return 'shortDate';
        }
    }
})();
