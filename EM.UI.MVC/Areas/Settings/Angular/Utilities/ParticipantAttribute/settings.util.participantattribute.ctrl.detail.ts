namespace settings.utilities {
    class ParticipantAttributeDetailController {

        participantAttribute: IParticipantAttribute;
        code: string;
        isTracked: boolean = true;
        securityMatrixEnabled: boolean = true;
        disabled: boolean = true;
        participantAttributeId: string;
        isCreatingNew: boolean;
        validationContext: any = {};
        actionList: Readonly<uic.types.ICallbackAction[]>;
        get currentScope() {
            return this.$scope as any;
        }
        public static readonly $inject = [
            "$scope",
            "utilitiesMainSvc",
            "participantAttributeSvc",
            "validationService",
            "$stateParams",
            "uiAlertsService",
            "$uibModal",
            "$state"
        ];
        constructor(
            private $scope: ng.IScope,
            private utilitiesMainService: utilities.MainUtilitiesService,
            private participantAttributeSvc: utilities.ParticipantAttributeService,
            private validationService: ValidationService,
            private stateParams: IStateParams,
            private uiAlertsService: uic.UiAlertsService,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private $state: ng.ui.IStateService,
        ) {
            this.participantAttributeId = stateParams?.id;
            utilitiesMainService.isInitialized.intialized = false;
            uiAlertsService.clearAlerts();
            this.isCreatingNew = this.isNewItem(this.participantAttributeId);
          
            this.setScopeWatchers();
            this.actionList = [
                {
                    displayName: "Save",
                    action: this.saveChanges,
                    safeForReadOnly: false
                },
                {
                    displayName: "Save & Exit",
                    action: this.saveChangesAndExit,
                    safeForReadOnly: false
                },
                {
                    displayName: "Exit Without Saving",
                    action: this.exitWithoutSaving
                }

            ];

        }

        private setScopeWatchers() {
            this.currentScope.$watch('participantAttributeDetailForm.$valid', value => {
                if (!angular.isUndefined(value)) {
                    this.validationContext.participantAttributeDetailForm = value;
                }
            });
            this.currentScope.$on("manualValidation", () => {
                this.validationService.setFormDirty(this.currentScope.participantAttributeDetailForm);
            });

        }

        saveChanges = () => {
            this.persistRule(false);
        }

        saveChangesAndExit = () => {
            this.persistRule(true);
        }
        private isValid = () => {
            return this.validationContext.partipantAttributeDetailForm
        };
        private limitTo = (event, maxLength) => {
            if (event.target.value.length == maxLength)
                event.preventDefault();
        };
        private persistRule(exitAfterSaving) {
            let isValid = this.isValid();
            const alert = {} as IAlert;
            if (isValid) {
                this.utilitiesMainService.isInitialized.intialized = false;
                this.uiAlertsService.createSavingAlert();
                this.currentScope.ruleDetailForm.$setPristine();
                let savePromise = this.savePromise();
                savePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();
                        if (this.isCreatingNew) {
                            this.participantAttributeId = result.createdIds[0];
                            this.participantAttribute.id = this.participantAttributeId;
                            this.isCreatingNew = false;
                        }
                    }
                });
                savePromise.catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(() => {
                    this.utilitiesMainService.isInitialized.intialized = true;
                    if (exitAfterSaving) {
                        this.$state.go("ParticipantAttribute", {}, { reload: true });
                    }
                });
            } else {
                this.uiAlertsService.clearAlerts();
                alert.type = "danger";
                alert.message = "There are fields missing required for save. See the field(s) indicated below."
                this.uiAlertsService.addNewAlert(alert);
                this.$scope.$broadcast("manualValidation", true);
            };
        }
        savePromise = () => {
            let savePromise;
            if (this.isTracked)
                this.participantAttribute.isTracked = 'Y';
            else
                this.participantAttribute.isTracked = 'N';

            if (this.securityMatrixEnabled)
                this.participantAttribute.securityMatrixEnabled = 'Y';
            else
                this.participantAttribute.securityMatrixEnabled = 'N';

            if (this.disabled)
                this.participantAttribute.disabled = 'Y';
            else
                this.participantAttribute.disabled = 'N';

            if (this.isCreatingNew) {
                savePromise = this.participantAttributeSvc.createParticipantAttribute(this.participantAttribute);
            } 
            return savePromise;
        }

        public exitWithoutSaving = () => {
            this.$state.go("ParticipantAttribute", {}, { reload: true });
        }

        private isNewItem(id) {
            this.utilitiesMainService.isInitialized.intialized = true;
            return !id;
        }

    }
    interface IStateParams extends ng.ui.IStateService {
        id: string;
    }
    angular.module("settings.util")
        .controller("settingsUtilParticipantAttributeDetailController", ParticipantAttributeDetailController);
}