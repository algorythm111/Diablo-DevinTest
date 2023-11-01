(() => {

    angular.module('util').filter('suffix', filterFactoryFunction);

    filterFactoryFunction.$inject = [];

    function filterFactoryFunction() {
        return (input, suffix) => {
            if (!input || !suffix) return input;

            return input + ' ' + suffix;
        };
    }
})();
