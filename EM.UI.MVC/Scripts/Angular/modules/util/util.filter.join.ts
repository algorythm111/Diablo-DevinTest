(() => {

    angular.module('util').filter('join', filterFactoryFunction);

    function filterFactoryFunction() {
        /** {@link IFilterJoin}*/
        return function join(array: Array<any>, separator: string = ', ') {
            if (!Array.isArray(array)) {
                return array;
            }

            return array.join(separator);
        };
    }
})();
