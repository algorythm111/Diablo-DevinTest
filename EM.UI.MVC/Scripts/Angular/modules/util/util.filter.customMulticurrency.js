(function () {
    'use strict';
    angular.module('util').filter('customMulticurrency', customMulticurrencyFn);
    customMulticurrencyFn.$inject = [];
    
    function customMulticurrencyFn() {
        return function(input, isMultiCurrencyEnabled) {
            if (!isMultiCurrencyEnabled) {
                return "$" + input;
            }
            return input;
        };
    }
})();