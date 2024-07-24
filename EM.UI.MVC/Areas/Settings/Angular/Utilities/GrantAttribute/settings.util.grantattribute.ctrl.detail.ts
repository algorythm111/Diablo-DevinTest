namespace settings.utilities {
    class GrantAttributeDetailController {

        grantAttribute: IGrantAttributeCreate = {
            name: "",
            description: "",
            disable: false,
            listValue: false,
            dataTypeId: GrantAttributeDataTypeEnum.Text,
            listOfValues: []
        };
        grantAttributeId: number;
        isCreatingNew: boolean;
        lstDataType: IGrantAttributeDataType[] = [];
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
            }
        ];
        grantAttributeUpdate: IGrantAttributeUpdate;
        value: any;
        $localStorage: any;
        safeForReadOnly: boolean;
        gridOptions = {
            columnDefs: [
                { field: 'value', displayName: 'Value', enableColumnMenu: true, enableCellEdit: false }
            ],
            data: []
        }
        previousDataTypeId: number = GrantAttributeDataTypeEnum.Text; 
        isBtnAddVisible: boolean = true; 
        oldValue: string;
        grantAttributeDataTypeEnum = GrantAttributeDataTypeEnum;
        defaultDateFormat = "MM/DD/YYYY";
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
            private localStorage: LocalStorageService
        ) {
            this.$localStorage = this.localStorage;
            this.grantAttributeId = stateParams?.id;
            utilitiesMainService.isInitialized.intialized = false;
            uiAlertsService.clearAlerts();
            this.isCreatingNew = this.isNewItem(this.grantAttributeId);
            this.getDataType();
            this.setScopeWatchers();
            
           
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
            const savePromise = this.grantAttributeSvc.getDataType();
            savePromise.then((result) => {
                this.lstDataType = result.data;
                if (this.isCreatingNew) {
                    this.grantAttribute.dataTypeId = GrantAttributeDataTypeEnum.Text;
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
            if (this.grantAttribute.listOfValues.length > 0) {
                this.grantAttribute.dataTypeId = this.previousDataTypeId;
                this.uiAlertsService.danger("Can not change Data type. Please clear list of values to change Data type.");
            } else {
                this.previousDataTypeId = this.grantAttribute.dataTypeId;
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
                this.uiAlertsService.danger("There are fields missing required for save. See the field(s) indicated below.")
                this.$scope.$broadcast("manualValidation", true);
            };
        }
        savePromise = () => {
            let savePromise;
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
                    this.uiAlertsService.danger(err);
                });
            });
        }

        onclickFunc = (row) => {
            this.oldValue = row.value;
            this.isBtnAddVisible = false;
            if (this.grantAttribute.dataTypeId == GrantAttributeDataTypeEnum.Date) {
                this.value = this.convertStringToDate(row.value); 
            } else {
                this.value = row.value;
            }

        };

        deleteGrantAttribute = () => {
            this.delete();
        }

        addValueForListValue = (data) => {
            if (this.grantAttribute.dataTypeId == GrantAttributeDataTypeEnum.Date) {
                data = this.convertDateToString(data);
            }
            if (this.checkDuplicateData(data))
                return;
            this.grantAttribute.listOfValues.push({ id: 0, value: data });
            this.gridOptions.data = this.grantAttribute.listOfValues;
            this.clearValueBox();
        };

        private clearValueBox() {
            this.value = "";
            this.currentScope.grantAttributeDetailForm.value.$setPristine();
            this.currentScope.grantAttributeDetailForm.value.$setUntouched();
        }
        private convertDateToString(data: Date) {
            let dateFormat = angular.isDefined(this.$localStorage.companyDateFormat) ? this.$localStorage.companyDateFormat.toUpperCase() : this.defaultDateFormat;
            return moment(data).format(dateFormat);
        }

        private convertStringToDate(data: string) {
            let dateFormat = angular.isDefined(this.$localStorage.companyDateFormat) ? this.$localStorage.companyDateFormat.toUpperCase() : this.defaultDateFormat;
            let tempDate = moment(new Date(data), dateFormat);
            return tempDate._d;
        }

        private checkDuplicateData = (value) => {
            if (this.grantAttribute.listOfValues.find(x => x.value.toString().toUpperCase() == value.toString().toUpperCase())) {
                this.uiAlertsService.danger(`Value '${value}' already exist.`);
                return true;
            }
            return false;
        }

        private toggleBtnFlag() {
            this.isBtnAddVisible = !this.isBtnAddVisible;
        }

        updateValueForListValue = (data) => {
            if (this.grantAttribute.dataTypeId == GrantAttributeDataTypeEnum.Date) {
                data = this.convertDateToString(data);
            }
            if (this.checkDuplicateData(data))
                return;

            const item = this.grantAttribute.listOfValues.find(item => item.value === this.oldValue);
            if (item) {
                item.value = data;
            }
            
            this.toggleBtnFlag();
            this.clearValueBox();
        };

        deleteValueForListValue = (data) => {
            if (this.grantAttribute.dataTypeId == GrantAttributeDataTypeEnum.Date) {
                data = this.convertDateToString(data);
            }

            const index = this.grantAttribute.listOfValues.findIndex(item => item.value === data);
            if (index !== -1) {
                this.grantAttribute.listOfValues.splice(index, 1);
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.success(`'${data}' deleted from the list of values.`);
                this.toggleBtnFlag();
                this.clearValueBox();
            } else {
                this.uiAlertsService.danger(`Value '${data}' doesn't exist.`);
            }
        }

        cancelValueForListValue = () => {
            this.toggleBtnFlag();
            this.clearValueBox();
        }
    }
    interface IStateParams extends ng.ui.IStateService {
        id: number;
    }
    angular.module("settings.util")
        .controller("settingsUtilGrantAttributeDetailController", GrantAttributeDetailController);
}