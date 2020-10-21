namespace settings.securities {

    class SettingsSecuritiesRightsController implements ng.IController {

        public YNValues = [
            { value: false, label: 'No' },
            { value: true, label: 'Yes' },
        ];

        public availableParticipationCapBasisOptions = [
            { value: ParticipationCapBasis.FixedPricePerShare },
            { value: ParticipationCapBasis.PercentageOfOriginalPrice },
        ];

        public safeForReadOnly: boolean;

        public get participationCapBasisAmountMax(): number {
            return this.securitySvc.securityDetail.participationCapBasis == ParticipationCapBasis.PercentageOfOriginalPrice
                ? 10
                : Number.MAX_SAFE_INTEGER;
        }

        public get isParticipationCapBasisAmountRequired(): boolean {
            return this.securitySvc.securityDetail.participation && this.securitySvc.securityDetail.participationCap;
        }

        public get isParticipationCapBasisDisabled(): boolean {
            return !this.securitySvc.securityDetail.participation || !this.securitySvc.securityDetail.participationCap;
        }

        // Injection notation needed for proper minification
        public static $inject: string[] = [
            "$localStorage",
            "$scope",
            "$state",
            "$stateParams",
            "$timeout",
            "$uibModal",
            "$window",
            "securitySvc",
            "uiAlertsService",
            "validationService",
        ];

        constructor(
            private $localStorage: LocalStorageService,
            private $scope: ng.IScope,
            private $state: ng.ui.IState,
            private $stateParams: ng.ui.IStateService,
            private $timeout: ng.ITimeoutService,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private $window: ng.IWindowService,
            private securitySvc: any,
            private uiAlertsService: IUiAlertsService,
            private validationService: ValidationService,
        ) {
            this.securitySvc.validationContext.activeForm = "Rights";
            this.safeForReadOnly = this.$localStorage.userProfileLocal.securityLevel >= 2;;
        }

        public onParticipationChange(): void {
            if (!this.securitySvc.securityDetail.participation) {
                this.securitySvc.securityDetail.participationCap = false;
            }

            if (!this.securitySvc.securityDetail.participationCap) {
                this.securitySvc.securityDetail.participationCapBasis = null;
            } else {
                this.securitySvc.securityDetail.participationCapBasis = ParticipationCapBasis.FixedPricePerShare;
            }
        }
    }

    (function () {
        angular.module("settings.securities")
            .controller("SettingsSecuritiesRightsController", SettingsSecuritiesRightsController);
    })();
}
