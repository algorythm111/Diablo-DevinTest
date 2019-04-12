(function () {
    angular.module('util').factory('filterifyObjService', filterifyFn);

    filterifyFn.$inject = [];

    function filterifyFn() {
        return {
            filterify: function (originalObj) {
                var newObject = {};

                _.each(originalObj, function (value, key) {
                    newObject[key] = [value];
                });
                return newObject;
            }
        }
    }
})();