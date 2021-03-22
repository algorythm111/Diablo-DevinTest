namespace uic {

    export interface IActionDropdownItem {
        displayName?: string;
        safeForReadOnly?: boolean;
        title?: string;
        disabled?: Function | boolean;
        hide?: Function | boolean;
        action?: Function;
    }

    class ActionDropdownController implements ng.IController {

        actionList: IActionDropdownItem[];
        actionMenuName: string;
        btnSzClass: string;
        disabledBtnClass: string;

        constructor(
            private $scope: ng.IScope,
            private $localStorage: LocalStorageService
        ) {
            this.init();
        }

        protected init() {
            if (angular.isDefined(this.actionList)) {
                this.actionList.forEach((action) => {
                    action.displayName = action.displayName.toUpperCase();
                    let storage = this.$localStorage["userProfileLocal"];
                    let isReadonlyForARole = false;

                    if (angular.isDefined(storage) &&
                        angular.isDefined(storage["readOnlyMenusPerRole"]) &&
                        storage["readOnlyMenusPerRole"].length > 0) {
                        isReadonlyForARole = storage["readOnlyMenusPerRole"].indexOf(currentContext.get()) > -1;
                    }

                    if (angular.isDefined(action.safeForReadOnly)) {
                        action.hide = isReadonlyForARole && !action.safeForReadOnly ||
                            !action.safeForReadOnly && this.$localStorage.userProfileLocal.securityLevel < 2 ||
                            action.hide;
                    }

                    if (!angular.isDefined(action.title)) {
                        action.title = "";
                    }
                });
            }
        }

        isDisabled(action: IActionDropdownItem) {
            return action && typeof (action.disabled) === 'function' ? action.disabled() : action.disabled;
        }

        isHide(action: IActionDropdownItem) {
            return action && typeof (action.hide) === 'function' ? action.hide() : action.hide;
        }

        public get visibleActionsCount() {
            return this.actionList.filter(x => !this.isHide(x)).length;
        }
    }

    function ActionDropdownDirective(): ng.IDirective {
        return {
            restrict: 'EA',
            scope: {
                actionList: '=actionList',
                actionMenuName: '@actionMenuName',
                btnSzClass: '@',
                disabledBtnClass: '=?'
            },
            controller: ['$scope', '$localStorage', ActionDropdownController],
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: '/em/Scripts/Angular/modules/uicomponents/actionsdropdown.template.html'
        }
    }

    (function () {
        angular.module('uic')
            .directive('actionsDropdown', ActionDropdownDirective);
    })();

}
