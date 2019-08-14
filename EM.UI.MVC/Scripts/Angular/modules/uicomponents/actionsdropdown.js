(function() {
    'use strict';
    angular.module("uic").directive('actionsDropdown', directiveFunction);

    directiveFunction.$inject = ["$localStorage"];
    function directiveFunction($localStorage) {

        var controller = function ($scope, $localStorage) {
            var vm = this;
            vm.actions = this.actionList;
            vm.actionMenuName = this.actionMenuName;
            vm.actionMenuBtnSzClass = this.btnSzClass;
            if (angular.isDefined(vm.actions)) {
                vm.actions.forEach(function (action) {
                    action.displayName = action.displayName.toUpperCase();
                    var storage = $localStorage["userProfileLocal"];
                    var isReadonlyForARole = false;

                    if (angular.isDefined(storage) &&
                        angular.isDefined(storage["readOnlyMenusPerRole"]) &&
                        storage["readOnlyMenusPerRole"].length > 0) {
                        isReadonlyForARole = storage["readOnlyMenusPerRole"].indexOf(currentContext.get()) > -1;
                    }

                    if (angular.isDefined(action.safeForReadOnly)) {
                        action.hide = isReadonlyForARole && !action.safeForReadOnly || !action.safeForReadOnly && $localStorage.userProfileLocal.securityLevel < 2 || action.hide;
                    }
                });
            }
        }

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
            template: '<div ng-if="vm.actions.length > 0"> ' +
                '    <div class="pull-right text-right"> ' +
                '        <button ng-show="vm.actions.length == 1" ' +
                '                ng-if="!vm.actions[0].hide" ' +
                '                class="btn btn-primary" ' +
                '                ng-click="vm.actions[0].action()" ' +
                '                ng-disabled="vm.actions[0].disabled"> ' +
                '            {{vm.actions[0].displayName}} ' +
                '        </button> ' +
                '        <div class="dropdown" ng-show="vm.actions.length != 1"> ' +
                '            <button type="button" ng-class="[vm.actionMenuBtnSzClass, vm.disabledBtnClass]" class="btn btn-primary dropdown-toggle" data-toggle="dropdown" > ' +
                '                {{vm.actionMenuName || \'Actions\'}}                ' +
                '                <span class="caret"></span> ' +
                '            </button> ' +
                '            <ul ng-show="!vm.disabledBtnClass" class="dropdown-menu pull-right actions-dropdown-menu"> ' +
                '                <li ng-repeat="(i,actionObj) in vm.actions"> ' +
                '                    <a ng-if="!actionObj.hide && !actionObj.disabled" class="pull-left" ng-click="actionObj.action()"> ' +
                '                        {{actionObj.displayName}} ' +
                '                    </a> ' +
                '                    <a ng-if="actionObj.disabled && !actionObj.hide" class="pull-left" ng-style="actionObj.disabled ? {cursor: \'not-allowed\', opacity: \'0.5\'} : {}"> ' +
                '                        {{actionObj.displayName}} ' +
                '                    </a> ' +
                '                </li> ' +
                '            </ul> ' +
                '        </div> ' +
                '    </div> ' +
                '</div> '
        }
    }
})();