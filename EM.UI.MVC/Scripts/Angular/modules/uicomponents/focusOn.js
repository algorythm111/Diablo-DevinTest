(function () {

    angular.module("uic").directive("focusOn", dfn);

    function dfn() {
        return {
            restrict: "A",
            link: function (scope, element, attrs) {
                scope.$on(attrs.focusOn, function () {
                    element[0].focus();
                });
            }
        };
    };
})();
