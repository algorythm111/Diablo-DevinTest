namespace settings.utilities {
    class GrantAttributeDetailController {

        grantAttribute: IGrantAttributeCreate;
        isTracked: boolean = false;
        securityMatrixEnabled: boolean = false;
        disable: boolean = false;
        grantAttributeId: number;
        isCreatingNew: boolean;
        validationContext: any = {};
        actionList: Readonly<uic.types.ICallbackAction[]>;
        grantAttributeUpdate: IGrantAttributeUpdate;
        get currentScope() {
            return this.$scope as any;
        }
        public static readonly $inject = [
            "$scope",
            "utilitiesMainSvc",
            "grantAttributeSvc",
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
            private grantAttributeSvc: utilities.GrantAttributeService,
            private validationService: ValidationService,
            private stateParams: IStateParams,
            private uiAlertsService: uic.UiAlertsService,
            private $uibModal: ng.ui.bootstrap.IModalService,
            private $state: ng.ui.IStateService,
            private $confirm: IConfirmFactory
        ) {
            this.grantAttributeId = stateParams?.id;
            utilitiesMainService.isInitialized.intialized = false;
            uiAlertsService.clearAlerts();
            this.isCreatingNew = this.isNewItem(this.grantAttributeId);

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
                    action: this.deleteGrantAttribute,
                    safeForReadOnly: false
                }

            ];

            ///Removing the Delete action button from create flow.
            if (this.isCreatingNew) {
                this.actionList = this.actionList.filter(f => f.displayName !== "Delete");
            }
            if (!this.isNewItem(this.grantAttributeId)) {
                this.loadData(this.grantAttributeId);
            }
        }

        private setScopeWatchers() {
            this.currentScope.$watch('grantAttributeDetailForm.$valid', value => {
                if (!angular.isUndefined(value)) {
                    this.validationContext.grantAttributeDetailForm = value;
                }
            });
            this.currentScope.$on("manualValidation", () => {
                this.validationService.setFormDirty(this.currentScope.grantAttributeDetailForm);
            });
        }

        private loadData(grantAttributeId) {
            //this.utilitiesMainService.isInitialized.intialized = false;
            //let getgrantAttributePromise = this.grantAttributeSvc.getGrantAttribute(grantAttributeId);

            //getgrantAttributePromise.then(result => {
            //    this.grantAttribute = result;
            //    this.disable = this.grantAttributeSvc.getCheckboxBoolean(result.disable);
            //});
            //getgrantAttributePromise.finally(() => {
            //    this.utilitiesMainService.isInitialized.intialized = true;
            //});
        }

        saveChanges = () => {
            this.persistGrantAttribute(false);
        }

        saveChangesAndExit = () => {
            this.persistGrantAttribute(true);
        }
        private isValid = () => {
            return this.validationContext.grantAttributeDetailForm
        };

        private persistGrantAttribute(exitAfterSaving) {
            let isValid = this.isValid();
            const alert = {} as IAlert;
            if (isValid) {
                this.utilitiesMainService.isInitialized.intialized = false;
                this.uiAlertsService.createSavingAlert();
                this.currentScope.grantAttributeDetailForm.$setPristine();
                let savePromise = this.savePromise();
                savePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.clearAlerts();
                        this.uiAlertsService.createSavedAlert();
                        if (this.isCreatingNew) {
                            this.grantAttributeId = result.createdIds[0];
                            this.isCreatingNew = false;
                        }
                        if (exitAfterSaving) {
                            this.$state.go("GrantAttribute", {}, { reload: true });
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
            this.grantAttribute.disable = this.grantAttributeSvc.getCheckboxValue(this.disable);
            if (this.isCreatingNew) {
                savePromise = this.grantAttributeSvc.createGrantAttribute(this.grantAttribute);
            }
            else {
                this.grantAttributeUpdate = {
                    description: this.grantAttributeUpdate.description, disable: this.grantAttributeUpdate.disable,
                    id: this.grantAttributeId, name: this.grantAttribute.name,
                    
                };

                //savePromise = this.grantAttributeSvc.updateGrantAttribute(this.grantAttributeUpdate);
            }
            return savePromise;
        }

        public exitWithoutSaving = () => {
            this.$state.go("GrantAttribute", {}, { reload: true });
        }

        private isNewItem(id) {
            this.utilitiesMainService.isInitialized.intialized = true;
            return !id;
        }

        private delete() {
            const grantAttribute = this.grantAttribute;

            this.$confirm({ text: `Delete Grant Attribute : ${grantAttribute.name} ?`, ok: 'Yes', cancel: 'No' }, { size: 'sm' }).then(() => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();
                let deletePromise = this.grantAttributeSvc.deleteGrantAttribute(this.grantAttributeId);
                deletePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.success(`Grant Attribute deleted: ${grantAttribute.name}`);
                        this.$state.go("GrantAttribute", {}, { reload: true });
                    }
                }).catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
            });
        }

        deleteGrantAttribute = () => {
            this.delete();
        }

    }
    interface IStateParams extends ng.ui.IStateService {
        id: number;
    }
    angular.module("settings.util")
        .controller("settingsUtilGrantAttributeDetailController", GrantAttributeDetailController);
}