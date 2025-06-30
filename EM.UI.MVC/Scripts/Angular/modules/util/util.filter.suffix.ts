(() => {

    angular.module('util').filter('suffix', filterFactoryFunction);

    filterFactoryFunction.$inject = [];

    function filterFactoryFunction(): IFilterSuffix {
        return (input: string, suffix?: string | undefined, separator = ' ') => {
            if (!input || !suffix) return input;

            return input + separator + suffix;
        };
    }
})();
