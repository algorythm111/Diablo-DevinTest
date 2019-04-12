(function () {

    angular.module("uic").directive("input", selectInputOnFoucs);

    function selectInputOnFoucs() {
        return {
            restrict: 'E',
            link: function (scope, element, attr) {
                if (attr && attr.type && (attr.type === 'text' || attr.type === 'number'))
                    element.bind('focus', function () {
                        this.select();
                    });
            }
        };
    };
})();