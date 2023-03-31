namespace uic {

    class ActionDropdownController implements ng.IController {

        actionList: uic.types.ICallbackAction[];
        actionMenuName: string;
        btnSzClass: string;
        disabledBtnClass: string;

        constructor(private readonly $localStorage: LocalStorageService) { }

        get hasActions(): boolean {
            return this.actionList?.length > 0;
        }

        get isActionsButtonDisabled() {
            return !this.actionList || !this.actionList.some(x => !this.isHide(x));
        }

        $onInit(): void {
            if (angular.isUndefined(this.actionList) || this.actionList?.length === 0) {
                return;
            }

            this.actionList.forEach((action: types.ICallbackAction) => {
                action.displayName = action.displayName.toUpperCase();

                if (angular.isUndefined(action.title)) {
                    action.title = "";
                }
            });
        }

        isDisabled(action: uic.types.ICallbackAction) {
            return action && typeof (action.disabled) === 'function' ? action.disabled() : !!action.disabled;
        }

        isHide(action: uic.types.ICallbackAction) {
            if (!action) return false;

            if (angular.isDefined(action.safeForReadOnly)) {
                const readOnlyMenusPerRole = this.$localStorage.userProfileLocal.readOnlyMenusPerRole;
                const isReadonlyForARole = angular.isArray(readOnlyMenusPerRole)
                    && readOnlyMenusPerRole.indexOf(currentContext.get()) > -1;
                return isReadonlyForARole && !action.safeForReadOnly
                    || !action.safeForReadOnly && this.$localStorage.userProfileLocal.securityLevel < 2
                    || (typeof (action.hide) === 'function' ? action.hide() : !!action.hide);
            }

            return typeof (action.hide) === 'function' ? action.hide() : !!action.hide;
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
            controller: ['$localStorage', ActionDropdownController],
            controllerAs: 'vm',
            bindToController: true,
            templateUrl: '/em/Scripts/Angular/modules/uicomponents/actionsdropdown.template.html'
        }
    }

    uicModule.directive('actionsDropdown', ActionDropdownDirective);
}
