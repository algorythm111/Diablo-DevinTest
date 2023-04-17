(() => {
    angular.module("util").directive('disableAnimate', directiveFactory);

    directiveFactory.$inject = ["$animate"];

    function directiveFactory($animate: ng.animate.IAnimateService) {
        return (scope: ng.IScope, element: ng.IAugmentedJQuery) => {
            //$animate.enabled(false, element);
            $animate.enabled(element, false);
        };
    }
})();
