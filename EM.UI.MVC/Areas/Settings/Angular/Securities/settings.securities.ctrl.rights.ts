namespace settings.securities {

    class SettingsSecuritiesRightsController implements ng.IController {

        public security: ISecurity;

        public get safeForReadOnly(): boolean {
            return this.$localStorage.userProfileLocal.securityLevel >= 2;
        }

        private securityId: number;

        // Injection notation needed for proper minification
        public static $inject: string[] = [
            "$localStorage",
            "$scope",
            "$state",
            "$stateParams",
            "$uibModal",
            "$window",
            "securitySvc",
            "uiAlertsService",
            "validationService",
            "$timeout",
        ];

        constructor(
            private $localStorage: LocalStorageService,
            private $scope: ng.IScope,
            private $state: ng.ui.IState,
            private $stateParams: ng.ui.IStateService,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private $window: ng.IWindowService,
            private securitySvc: any,
            private uiAlertsService: IUiAlertsService,
            private validationService: ValidationService,
            private $timeout: ng.ITimeoutService,
        ) {
            this.securitySvc.validationContext.activeForm = "Rights";
        }

    }

    (function () {
        angular.module("settings.securities")
            .controller("SettingsSecuritiesRightsController", SettingsSecuritiesRightsController);
    })();
}
