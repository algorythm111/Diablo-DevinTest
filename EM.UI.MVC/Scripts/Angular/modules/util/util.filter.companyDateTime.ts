(() => {

    angular.module('util').filter('companyDateTime', filterFactoryFunction);

    filterFactoryFunction.$inject = ['dateFilter', 'profileState'];

    function filterFactoryFunction(dateFilter: ng.IFilterDate, profileState: ProfileState) {
        const format = getDateTimeFormat(profileState.storage?.companyDateFormat);
        return (input, timeZone?: string | undefined) => {
            if (!input) return input;
            let date = new Date(input);
            if (isNaN(date.getTime())) {
                date = input;
            } else if (timeZone) {
                date = new Date(date.toLocaleString('en-US', { timeZone: timeZone }));
            }
            return dateFilter(date, format);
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
