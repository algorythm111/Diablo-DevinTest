(function () {
    'use strict';

    angular.module('uic').filter('friendlyNullableBoolFilter', filterFn);

    function filterFn() {
        return function (value?: boolean) {
            if (value !== undefined) {
                return value ? 'Yes' : 'No';
            }
        }
    }

})();