(function() {
    'use strict';

    angular.module('uic').filter('emptySelectFilter', filterFn);

    function filterFn() {
        return function(value) {
            if (value === null || value === undefined)
            {
	            value = '';
            }
            return value;
        }
    }

})();