namespace uic {

    class ActionDropdownController implements ng.IController {

        actionList: uic.types.ICallbackAction[];
        actionMenuName: string;
        btnSzClass: string;
        disabledBtnClass: string;

        constructor(private readonly profileState: ProfileState) {
        }

        isDisabled(action: uic.types.ICallbackAction) {
            return action && typeof (action.disabled) === 'function' ? action.disabled() : !!action.disabled;
        }

        isHide(action: uic.types.ICallbackAction) {
            if (!action) return false;

            if (angular.isDefined(action.safeForReadOnly)) {
                const isReadonlyForARole = angular.isArray(this.profileState.readOnlyMenusPerRole)
                    ? profileState.readOnlyMenusPerRole.indexOf(currentContext.get()) > -1
                    : false;
                return isReadonlyForARole && !action.safeForReadOnly
                    || !action.safeForReadOnly && this.profileState.securityLevel < 2
                    || (typeof (action.hide) === 'function' ? action.hide() : !!action.hide);
            }

            return typeof (action.hide) === 'function' ? action.hide() : !!action.hide;
        }

        public get isActionsButtonDisabled() {
            return !this.actionList || !this.actionList.some(x => !this.isHide(x));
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
            controller: ['profileState', ActionDropdownController],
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
