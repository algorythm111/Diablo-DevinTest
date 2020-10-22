(function() {
    'use strict';
    angular.module("uic").directive('actionsDropdown', directiveFunction);

    directiveFunction.$inject = ["$localStorage"];
    function directiveFunction($localStorage) {
        var directiveTemplateUrl = "/em/Scripts/Angular/modules/uicomponents/actionsdropdown.template.html";

        var controller = function($scope, $localStorage) {
            var vm = this;
            vm.actions = this.actionList;
            vm.actionMenuName = this.actionMenuName;
            vm.actionMenuBtnSzClass = this.btnSzClass;
            if (angular.isDefined(vm.actions)) {
                vm.actions.forEach(function(action) {
                    action.displayName = action.displayName.toUpperCase();
                    var storage = $localStorage["userProfileLocal"];
                    var isReadonlyForARole = false;

                    if (angular.isDefined(storage) &&
                        angular.isDefined(storage["readOnlyMenusPerRole"]) &&
                        storage["readOnlyMenusPerRole"].length > 0) {
                        isReadonlyForARole = storage["readOnlyMenusPerRole"].indexOf(currentContext.get()) > -1;
                    }

                    if (angular.isDefined(action.safeForReadOnly)) {
                        action.hide = isReadonlyForARole && !action.safeForReadOnly ||
                            !action.safeForReadOnly && $localStorage.userProfileLocal.securityLevel < 2 ||
                            action.hide;
                    }

                    if (!angular.isDefined(action.title)) {
                        action.title = "";
                    }
                });
            }

            vm.isDisabled = function(actionItem) {
                return actionItem && typeof(actionItem.disabled) === 'function' ? actionItem.disabled() : actionItem.disabled;
            };
        };

        return {
            restrict: 'EA',
            scope: {
                actionList: '=actionList',
                actionMenuName: '@actionMenuName',
                btnSzClass: '@',
                disabledBtnClass: '=?'
            },
            controller: ['$scope', "$localStorage", controller],
            controllerAs: 'vm',
            bindToController: true,
            //templateUrl: 'actionsdropdown.template.html'
            templateUrl: directiveTemplateUrl
        };
    }
})();
