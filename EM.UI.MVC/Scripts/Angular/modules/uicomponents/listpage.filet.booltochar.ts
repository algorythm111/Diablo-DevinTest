(function () {
    'use strict';

    angular.module('uic').filter('friendlyBoolToCharFilter', filterFn);

    function filterFn() {
        return function (value) {
            return value ? 'Y' : 'N';
        }
    }

})();