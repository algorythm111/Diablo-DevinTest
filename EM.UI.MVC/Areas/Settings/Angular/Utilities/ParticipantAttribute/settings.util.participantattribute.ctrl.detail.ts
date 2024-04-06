namespace settings.utilities {
    class ParticipantAttributeDetailController {

        participantAttribute: IParticipantAttributeCreate;
        isTracked: boolean = false;
        securityMatrixEnabled: boolean = false;
        disable: boolean = false;
        participantAttributeId: number;
        isCreatingNew: boolean;
        validationContext: any = {};
        actionList: Readonly<uic.types.ICallbackAction[]>;
        participantAttributeUpdate: IParticipantAttributeUpdate;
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
            "$state",
            "$confirm"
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
            private $confirm: IConfirmFactory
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
                },
                {
                    displayName: "Delete",
                    action: this.deleteParticipantAttribute,
                    safeForReadOnly: false
                }

            ];

            ///Removing the Delete action button from create flow.
            if (this.isCreatingNew) {
                this.actionList = this.actionList.filter(f => f.displayName !== "Delete");
            }
            if (!this.isNewItem(this.participantAttributeId)) {
                this.loadData(this.participantAttributeId);
            }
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

        private loadData(participantAttributeId) {
            this.utilitiesMainService.isInitialized.intialized = false;
            let getparticipantAttributePromise = this.participantAttributeSvc.getParticipantAttribute(participantAttributeId);

            getparticipantAttributePromise.then(result => {
                this.participantAttribute = result;
                this.isTracked = this.participantAttributeSvc.getCheckboxBoolean(result.isTracked);
                this.disable = this.participantAttributeSvc.getCheckboxBoolean(result.disable);
                this.securityMatrixEnabled = this.participantAttributeSvc.getCheckboxBoolean(result.securityMatrixEnabled);
            });
            getparticipantAttributePromise.finally(() => {
                this.utilitiesMainService.isInitialized.intialized = true;
            });
        }

        saveChanges = () => {
            this.persistParticipantAttribute(false);
        }

        saveChangesAndExit = () => {
            this.persistParticipantAttribute(true);
        }
        private isValid = () => {
            return this.validationContext.participantAttributeDetailForm
        };

        private persistParticipantAttribute(exitAfterSaving) {
            let isValid = this.isValid();
            const alert = {} as IAlert;
            if (isValid) {
                this.utilitiesMainService.isInitialized.intialized = false;
                this.uiAlertsService.createSavingAlert();
                this.currentScope.participantAttributeDetailForm.$setPristine();
                let savePromise = this.savePromise();
                savePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();
                        if (this.isCreatingNew) {
                            this.participantAttributeId = result.createdIds[0];
                            this.isCreatingNew = false;
                        }
                        if (exitAfterSaving) {
                            this.$state.go("ParticipantAttribute", {}, { reload: true });
                        }
                    }
                });
                savePromise.catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
                savePromise.finally(() => {
                    this.utilitiesMainService.isInitialized.intialized = true;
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
            this.participantAttribute.isTracked = this.participantAttributeSvc.getCheckboxValue(this.isTracked);
            this.participantAttribute.securityMatrixEnabled = this.participantAttributeSvc.getCheckboxValue(this.securityMatrixEnabled);;
            this.participantAttribute.disable = this.participantAttributeSvc.getCheckboxValue(this.disable);
            if (this.isCreatingNew) {
                savePromise = this.participantAttributeSvc.createParticipantAttribute(this.participantAttribute);
            }
            else {
                this.participantAttributeUpdate = {
                    description: this.participantAttribute.description, disable: this.participantAttribute.disable,
                    id: this.participantAttributeId, isTracked: this.participantAttribute.isTracked, name: this.participantAttribute.name,
                    securityMatrixEnabled: this.participantAttribute.securityMatrixEnabled
                };

                savePromise = this.participantAttributeSvc.updateParticipantAttribute(this.participantAttributeUpdate);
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

        private delete() {
            const participantAttribute = this.participantAttribute;

            this.$confirm({ text: `Delete Participant Attribute : ${participantAttribute.name} ?`, ok: 'Yes', cancel: 'No' }, { size: 'sm' }).then(() => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();
                let deletePromise = this.participantAttributeSvc.deleteParticipantAttribute(this.participantAttributeId);
                deletePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.success(`Participant Attribute deleted: ${participantAttribute.name}`);
                        this.$state.go("ParticipantAttribute", {}, { reload: true });
                    }
                }).catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
            });
        }

        deleteParticipantAttribute = () => {
            this.delete();
        }

    }
    interface IStateParams extends ng.ui.IStateService {
        id: number;
    }
    angular.module("settings.util")
        .controller("settingsUtilParticipantAttributeDetailController", ParticipantAttributeDetailController);
}