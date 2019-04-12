(function() {
    "use strict";

    angular.module("userprofile").directive("roleMasker", dirFn);

    dirFn.$inject = ["$timeout", "$localStorage"];

    function dirFn($timeout, $localStorage) {
        var controller = function (profileState, $scope) {
            var vm = this;
            vm.profileState = profileState;
            $scope.$on("viewDidLoad",
                function (event) {
                    if ($localStorage.userProfileLocal.securityLevel < 2) {
                        $("div[role-masker]").find("#saveActionBtn").css("display", "none");
                    }
                });
        }

        return {
            controller: ['profileState', "$scope", controller]
        }
    }
})();