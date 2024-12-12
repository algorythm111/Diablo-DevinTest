(() => {

    angular.module('util').filter('join', filterFactoryFunction);

    function filterFactoryFunction() {
        return function join(array: Array<any>, separator: string, prop?: string) {
            if (!Array.isArray(array)) {
                return array;
            }
            const arr = angular.isDefined(prop) ? array.map(x => x[prop]) : array;
            return arr.join(separator);
        };
    }
})();
