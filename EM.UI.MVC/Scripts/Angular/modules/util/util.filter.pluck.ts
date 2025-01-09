(() => {

    angular.module('util').filter('pluck', filterFactoryFunction);

    function filterFactoryFunction() {
        /** {@link IFilterPluck}*/
        return function pluck(array: Array<any>, propertyName: string | number) {
            if (!Array.isArray(array)) {
                return array;
            }

            return _.pluck(array, propertyName);
        };
    }
})();
