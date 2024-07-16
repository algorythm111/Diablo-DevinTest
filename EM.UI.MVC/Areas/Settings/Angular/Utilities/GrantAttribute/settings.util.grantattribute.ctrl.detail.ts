namespace settings.utilities {
    class GrantAttributeDetailController {

        grantAttribute: IGrantAttributeCreate;
        disable: boolean = false;
        grantAttributeId: number;
        dataTypeId: number;
        isCreatingNew: boolean;
        lstDataType: IGrantAttributeDataType[] = [];
        validationContext: any = {};
        actionList: Readonly<uic.types.ICallbackAction[]>;
        grantAttributeUpdate: IGrantAttributeUpdate;
        value: any;
        $localStorage: any;
        safeForReadOnly: any;
        gridOptions: any;
        listValue: boolean = false;
        listOfValues: IGrantAttributeListOfValues[] = [];
        previousDataTypeId: number; 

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
            "$confirm",
            "$localStorage"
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
            private $confirm: IConfirmFactory,
            $localStorage
        ) {
            this.$localStorage = $localStorage;
            this.safeForReadOnly = this.$localStorage.userProfileLocal.securityLevel >= 2;
            this.grantAttributeId = stateParams?.id;
            utilitiesMainService.isInitialized.intialized = false;
            uiAlertsService.clearAlerts();
            this.isCreatingNew = this.isNewItem(this.grantAttributeId);
            this.getDataType();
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

            this.gridOptions = {
                columnDefs: [
                    { field: 'value', displayName: 'Value', enableColumnMenu: true, enableCellEdit: this.safeForReadOnly }
                ]
            }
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

        private getDataType() {
            let savePromise = this.grantAttributeSvc.getDataType();
            savePromise.then((result) => {
                this.lstDataType = result.data;
                if (this.isCreatingNew) {
                    this.dataTypeId = 3;
                }
            });
        }

        private loadData(grantAttributeId) {
            // TODO: Load data after deleting grant attribute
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

        changeDatatype = () => {
            if (this.listOfValues.length > 0) {
                this.dataTypeId = this.previousDataTypeId;
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert("Can not change Data type. Please clear list of values to change Data type.");
            } else {
                this.previousDataTypeId = this.dataTypeId;
            }
        }

        private persistGrantAttribute(exitAfterSaving) {
            let isValid = this.isValid();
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
                this.uiAlertsService.createErrorAlert("There are fields missing required for save. See the field(s) indicated below.")
                this.$scope.$broadcast("manualValidation", true);
            };
        }
        savePromise = () => {
            let savePromise;
            this.grantAttribute.disable = this.disable ? 'Y' : 'N';
            this.grantAttribute.dataTypeId = this.dataTypeId;
            this.grantAttribute.listOfValues = this.listOfValues;
            this.grantAttribute.listValue = this.listValue;
            if (this.isCreatingNew) {
                savePromise = this.grantAttributeSvc.createGrantAttribute(this.grantAttribute);
            }
            else {
                this.grantAttributeUpdate = {
                    description: this.grantAttributeUpdate.description, disable: this.grantAttributeUpdate.disable,
                    id: this.grantAttributeId, name: this.grantAttribute.name, dataTypeId: this.grantAttributeUpdate.dataTypeId,
                    listValue: this.grantAttributeUpdate.listValue, listOfValues: this.grantAttributeUpdate.listOfValues

                };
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

        setValueForListValue = (data) => {
            if (this.dataTypeId == 1) {
                data = moment(data).format('MM/DD/YYYY');
            }
            if (this.listOfValues.find(x => x.value.toString().toUpperCase() == data.toString().toUpperCase())) {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert("Value '" + data + "' already exist.");
                return;
            }
            this.listOfValues.push({ id: 0, value: data });
            this.gridOptions.data = this.listOfValues;
            this.value = "";
            this.currentScope.grantAttributeDetailForm.value.$setPristine();
            this.currentScope.grantAttributeDetailForm.value.$setUntouched();
        };
    }
    interface IStateParams extends ng.ui.IStateService {
        id: number;
    }
    angular.module("settings.util")
        .controller("settingsUtilGrantAttributeDetailController", GrantAttributeDetailController);
}