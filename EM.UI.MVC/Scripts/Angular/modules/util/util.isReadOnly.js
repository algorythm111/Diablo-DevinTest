(function() {
    'user strict';
    fn.$inject = ["$localStorage"];
    angular.module('util').service('isReadOnly', fn);
    function fn($localStorage) {
        var vm = this;

        vm.getReadOnly = function () {
            
            var storage = $localStorage["userProfileLocal"];
            var isReadOnlyMenuForRole = false;
            if (angular.isDefined(storage) &&
                angular.isDefined(storage["readOnlyMenusPerRole"]) &&
                storage["readOnlyMenusPerRole"].length > 0) {
                isReadOnlyMenuForRole = storage["readOnlyMenusPerRole"].indexOf(currentContext.get()) > -1;
            }

            var isReadOnlyRole = $localStorage.userProfileLocal.securityLevel <= 1;

            if (!isReadOnlyMenuForRole && !isReadOnlyRole) {
                return true;
            } else {
                return false;
            }
        };
    };
})();