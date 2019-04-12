(function() {
    'use strict';

    angular.module('uic').filter('friendlyBoolFilter', filterFn);

    function filterFn() {
        return function(value) {
            return value ? 'Yes' : 'No';
        }
    }

})();