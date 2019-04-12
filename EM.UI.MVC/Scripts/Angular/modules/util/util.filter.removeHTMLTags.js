(function () {
    'use strict';

    angular.module('util').filter('removeHTMLTags', filterFn);

    filterFn.$inject = [];

    function filterFn() {

        return function (text) {
            return text ? String(text).replace(/<[^>]+>/gm, '') : '';
        };

    };

})();