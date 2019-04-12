(function () {

    angular.module("uic").directive("tooltip", dfn);

    function dfn() {
        return {
            restrict: "A",
            link: function (scope, element, attrs) {
                element.attr('data-toggle', 'tooltip');
                element.tooltip({
                    trigger : 'hover'
                });
            }
        };
    };
})();