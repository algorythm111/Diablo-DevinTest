(function () {

    angular.module('util').filter('companyDateTime', filterFactoryFunction);

    filterFactoryFunction.$inject = ["$filter", "profileState"];

    function filterFactoryFunction($filter: ng.IFilterService, profileState: ProfileState) {
        const filterDate = $filter('date');
        const format = getDateTimeFormat(profileState.storage?.companyDateFormat);
        return (input) => {
            if (!input) return input;
            let date = new Date(input);
            if (isNaN(date.getTime())) {
                date = input;
            }
            return filterDate(input, format);
        };
    }

    function getDateTimeFormat(companyDateFormat: string) {
        switch (companyDateFormat) {
            case 'MM/DD/YYYY': return 'MM/dd/yyyy h:mm:ss a';
            case 'DD/MM/YYYY': return 'dd/MM/yyyy h:mm:ss a';
            default: return 'short';
        }
    }
})();
