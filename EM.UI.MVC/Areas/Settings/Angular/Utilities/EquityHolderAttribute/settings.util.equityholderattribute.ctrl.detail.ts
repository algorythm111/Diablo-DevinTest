namespace settings.utilities {
    class EquityHolderAttributeDetailController {

        equityHolderAttribute: IEquityHolderAttributeCreate;
        equityHolderAttributeId: number;
        isCreatingNew: boolean = false;
        isAttributeUsedInLogi: boolean = false;
        validationContext: any = {};
        actionList: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: "Save",
                action: () => this.saveChanges(),
                safeForReadOnly: false
            },
            {
                displayName: "Save & Exit",
                action: () => this.saveChangesAndExit(),
                safeForReadOnly: false
            },
            {
                displayName: "Exit Without Saving",
                action: () => this.exitWithoutSaving()
            },
            {
                displayName: "Delete",
                action: () => this.deleteEquityHolderAttribute(),
                safeForReadOnly: false,
                disabled: () => this.isAttributeUsedInLogi,
                hide: () => this.isCreatingNew
            }

        ];;
        equityHolderAttributeUpdate: IEquityHolderAttributeUpdate;
        get currentScope() {
            return this.$scope as any;
        }
        public static readonly $inject = [
            "$scope",
            "utilitiesMainSvc",
            "equityHolderAttributeSvc",
            "validationService",
            "$stateParams",
            "uiAlertsService",
            "$state",
            "$confirm"
        ];
        constructor(
            private $scope: ng.IScope,
            private utilitiesMainService: utilities.MainUtilitiesService,
            private equityHolderAttributeSvc: utilities.EquityHolderAttributeService,
            private validationService: ValidationService,
            private stateParams: IStateParams,
            private uiAlertsService: uic.UiAlertsService,
            private $state: ng.ui.IStateService,
            private $confirm: IConfirmFactory
        ) {
            this.equityHolderAttributeId = stateParams?.id;
            this.isCreatingNew = this.isNewItem(this.equityHolderAttributeId);

            this.setScopeWatchers();

            if (!this.isNewItem(this.equityHolderAttributeId)) {
                this.loadData(this.equityHolderAttributeId);

            }
        }

        private setScopeWatchers() {
            this.currentScope.$watch('equityHolderAttributeDetailForm.$valid', value => {
                if (!angular.isUndefined(value)) {
                    this.validationContext.equityHolderAttributeDetailForm = value;
                }
            });
            this.currentScope.$on("manualValidation", () => {
                this.validationService.setFormDirty(this.currentScope.equityHolderAttributeDetailForm);
            });
        }

        private loadData(equityHolderAttributeId) {
            this.utilitiesMainService.isInitialized.intialized = false;
            const getequityHolderAttributePromise = this.equityHolderAttributeSvc.getEquityHolderAttribute(equityHolderAttributeId);

            getequityHolderAttributePromise.then(result => {
                this.equityHolderAttribute = result;

                //verify if the attribute is used in the logi
                if (!this.equityHolderAttribute.disable) {
                    this.equityHolderAttributeSvc.isAttributeUsedInLogi(this.equityHolderAttribute.name)
                        .then((resource: any) => {
                            if (resource)
                                this.isAttributeUsedInLogi = resource.isAttributeInLogi;
                        });
                } else {
                    this.isAttributeUsedInLogi = false;
                }
            });
            getequityHolderAttributePromise.finally(() => {
                this.utilitiesMainService.isInitialized.intialized = true;
            });
        }

        saveChanges = () => {
            this.persistEquityHolderAttribute(false);
        }

        saveChangesAndExit = () => {
            this.persistEquityHolderAttribute(true);
        }
        private isValid = () => {
            return this.validationContext.equityHolderAttributeDetailForm
        };

        private persistEquityHolderAttribute(exitAfterSaving) {
            const isValid = this.isValid();
            if (isValid) {
                this.uiAlertsService.createSavingAlert();
                this.currentScope.equityHolderAttributeDetailForm.$setPristine();
                const savePromise = this.savePromise();
                savePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();
                        if (exitAfterSaving) {
                            this.$state.go("ParticipantAttribute", {}, { reload: true });
                            return;
                        }
                        if (this.isCreatingNew) {
                            this.equityHolderAttributeId = result.createdIds[0];
                            this.isCreatingNew = false;
                            this.$state.go("ParticipantAttribute.Details", { id: result.createdIds[0] });
                            return;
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
                this.uiAlertsService.danger("There are fields missing required for save. See the field(s) indicated below.");
                this.$scope.$broadcast("manualValidation", true);
            };
        }
        savePromise = () => {
            let savePromise;
            if (this.isCreatingNew) {
                savePromise = this.equityHolderAttributeSvc.createEquityHolderAttribute(this.equityHolderAttribute);
            }
            else {
                this.equityHolderAttributeUpdate = {
                    description: this.equityHolderAttribute.description, disable: this.equityHolderAttribute.disable,
                    id: this.equityHolderAttributeId, isTracked: this.equityHolderAttribute.isTracked, name: this.equityHolderAttribute.name,
                    securityMatrixEnabled: this.equityHolderAttribute.securityMatrixEnabled
                };

                savePromise = this.equityHolderAttributeSvc.updateEquityHolderAttribute(this.equityHolderAttributeUpdate);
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

        private removeEquityHolderAttribute() {
            this.$confirm({ text: `Delete Participant Attribute : ${this.equityHolderAttribute.name} ?`, ok: 'Yes', cancel: 'No' }, { size: 'sm' }).then(() => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();
                const deletePromise = this.equityHolderAttributeSvc.deleteEquityHolderAttribute(this.equityHolderAttributeId);
                deletePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.success(`Participant Attribute deleted: ${this.equityHolderAttribute.name}`);
                        this.$state.go("ParticipantAttribute", {}, { reload: true });
                    }
                }).catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
            });
        }

        deleteEquityHolderAttribute = () => {
            this.removeEquityHolderAttribute();
        }

    }
    interface IStateParams extends ng.ui.IStateService {
        id: number;
    }
    angular.module("settings.util")
        .controller("settingsUtilEquityHolderAttributeDetailController", EquityHolderAttributeDetailController);
}