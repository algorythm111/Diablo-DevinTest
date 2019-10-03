(function () {
    angular.module("util").service('brandingService', svcFn);

    svcFn.$inject = ["$window"];
    function svcFn($window) {
        var svc = this;

        svc.isTdaBrand = function () {
            return $window.document.body.classList.contains('tda');
        }
    }
    
})();
