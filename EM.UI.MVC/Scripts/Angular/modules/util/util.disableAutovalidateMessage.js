(function () {
    angular
        .module("util")
        .directive('disableAutovalidateMessage', drtvFn);

    function drtvFn() {
        return {
            restrict: 'A',
            link: function (scope, el) {
                var intputEl = el[0].querySelectorAll("input");
                intputEl.forEach(function (element) {
                    element.setAttribute("disable-validation-message", "");
                });
            }
        };
    }

}) ();