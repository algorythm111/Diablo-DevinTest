namespace uic {
    interface IActionDropdownControllerScope extends ng.IScope {
        actionList: types.ICallbackAction[];
        actionMenuName?: string;
        btnSzClass?: string;
        disabledBtnClass?: string;
    }

    class ActionDropdownController implements ng.IController {
        public actionList: types.ICallbackAction[];
        public actionMenuName: string;
        public btnSzClass: string;
        public disabledBtnClass: string;

        constructor(private readonly $scope: IActionDropdownControllerScope,
            private readonly $localStorage: ngStorage.StorageService) { }

        public get hasActions(): boolean {
            return this.actionList.length > 0;
        }

        public get isSingleAction(): boolean {
            return this.actionList.length === 1;
        }

        public $onInit(): void {
            this.actionList = angular.isDefined(this.$scope.actionList) && Array.isArray(this.$scope.actionList)
                ? this.$scope.actionList
                : [];
            this.actionMenuName = this.$scope.actionMenuName;
            this.btnSzClass = this.$scope.btnSzClass;
            this.disabledBtnClass = this.$scope.disabledBtnClass;

            if (angular.isUndefined(this.actionList) || !Array.isArray(this.actionList)) {
                return;
            }

            this.actionList.forEach((action: types.ICallbackAction) => {
                const storage: UserProfileLocalStorage = this.$localStorage.userProfileLocal;
                const isReadonlyForARole =
                    !!storage?.readOnlyMenusPerRole && storage.readOnlyMenusPerRole.length > 0
                        ? storage.readOnlyMenusPerRole.some((value: string): boolean => {
                            return value === currentContext.get();
                        })
                        : false;

                action.displayName = action.displayName.toUpperCase();

                if (angular.isDefined(action.safeForReadOnly)) {
                    action.hide = isReadonlyForARole && !action.safeForReadOnly ||
                        !action.safeForReadOnly && storage.securityLevel < 2 ||
                        action.hide;
                }

                if (!!action.title) {
                    action.title = "";
                }
            });
        }

        public isDisabled(action: types.ICallbackAction) {
            return action && typeof (action.disabled) === "function" ? action.disabled() : action.disabled;
        }

        public isHide(action: types.ICallbackAction) {
            return action && typeof (action.hide) === "function" ? action.hide() : action.hide;
        }

        public get isActionsButtonDisabled() {
            return !this.actionList || !this.actionList.some(x => !this.isHide(x));
        }
    }

    uicModule.directive("actionsDropdown", (): ng.IDirective => {
        return {
            restrict: "EA",
            scope: {
                actionList: "=actionList",
                actionMenuName: "@actionMenuName",
                btnSzClass: "@",
                disabledBtnClass: "=?"
            },
            controller: ["$scope", "$localStorage", ActionDropdownController],
            controllerAs: "vm",
            templateUrl: "/em/Scripts/Angular/modules/uicomponents/actionsdropdown.template.html"
        }
    });
}
