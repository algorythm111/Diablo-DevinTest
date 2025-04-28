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
        deleteListOfValues: IGrantAttributeListOfValues[] = [];
        modifiedListOfValues: IGrantAttributeListOfValues[] = [];
        grantAttributeId: number;
        isCreatingNew: boolean = false;
        lstDataType: IGrantAttributeDataType[] = [];
        validationContext: any = {};
        isAttributeUsedInLogi: boolean = false;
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
                action: () => this.deleteGrantAttribute(),
                safeForReadOnly: false,
                disabled: () => this.isAttributeUsedInLogi,
                hide: () => this.isCreatingNew
            }
        ];
        grantAttributeUpdate: IGrantAttributeUpdate;
        value: any;
        $localStorage: any;
        safeForReadOnly: boolean;
        gridOptions = {
            columnDefs: [
                { field: 'value', displayName: 'VALUES', enableColumnMenu: false, enableCellEdit: false }
            ],
            data: []
        }
        previousDataTypeId: number = GrantAttributeDataTypeEnum.Text;
        isBtnAddVisible: boolean = true;
        oldValue: string;
        grantAttributeDataTypeEnum = GrantAttributeDataTypeEnum;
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
            "$state",
            "$confirm",
            "$localStorage",
            "customModalTemplateProvider"
        ];
        constructor(
            private $scope: ng.IScope,
            private utilitiesMainService: utilities.MainUtilitiesService,
            private grantAttributeSvc: utilities.GrantAttributeService,
            private validationService: ValidationService,
            private stateParams: IStateParams,
            private uiAlertsService: uic.UiAlertsService,
            private $state: ng.ui.IStateService,
            private $confirm: IConfirmFactory,
            private localStorage: LocalStorageService,
            private customModalTemplateProvider: util.interfaces.ICustomModalTemplateProvider
        ) {
            this.$localStorage = this.localStorage;
            this.grantAttributeId = this.stateParams?.id;
            utilitiesMainService.isInitialized.intialized = false;
            uiAlertsService.clearAlerts();
            this.isCreatingNew = this.isNewItem(this.grantAttributeId);
            this.getDataType();
            this.setScopeWatchers();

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

        private getEnumValues<IGrantAttributeDataType>(enumType: IGrantAttributeDataType): { name: string, id: number }[] {
            return Object.keys(enumType)
                .filter(key => isNaN(Number(key)))
                .map(key => ({ name: key, id: (enumType as number)[key] }));
        }

        private getDataType() {
            this.lstDataType = this.getEnumValues(GrantAttributeDataTypeEnum);
            if (this.isCreatingNew) {
                this.grantAttribute.dataTypeId = GrantAttributeDataTypeEnum.Text;
            }
        }

        private loadData(grantAttributeId) {
            this.utilitiesMainService.isInitialized.intialized = false;
            const getGrantAttributePromise = this.grantAttributeSvc.getGrantAttributeById(grantAttributeId);
            getGrantAttributePromise.then(result => {
                this.grantAttribute = result;
                this.previousDataTypeId = result.dataTypeId;
                this.gridOptions.data = this.grantAttribute.listOfValues;
                if (result.dataTypeId === GrantAttributeDataTypeEnum.Number)
                    this.gridOptions.data = this.grantAttribute.listOfValues.sort((a, b) => parseFloat(a.value) - parseFloat(b.value));
                //only run if have access to Logi Reporting
                if (this.$localStorage.userProfileLocal.accessibleMenus.indexOf("REPORTS.REPORTINGSTUDIO") > 0) {
                    //verify if the attribute is used in the logi
                    if (!this.grantAttribute.disable) {
                        this.grantAttributeSvc.isAttributeUsedInLogi(this.grantAttribute.name)
                            .then((resource: any) => {
                                if (resource)
                                    this.isAttributeUsedInLogi = resource.isAttributeInLogi;
                            });
                    } else {
                        this.isAttributeUsedInLogi = false;
                    }
                }
            });
            getGrantAttributePromise.catch((err) => {
                this.uiAlertsService.danger(err);
            });
            getGrantAttributePromise.finally(() => {
                this.utilitiesMainService.isInitialized.intialized = true;
            });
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
            this.value = "";
            if (this.grantAttribute.listOfValues.length > 0 || this.deleteListOfValues.length > 0) {
                this.grantAttribute.dataTypeId = this.previousDataTypeId;
                this.uiAlertsService.danger("Can not change Data type. Please clear list of values to change Data type.");
                return;
            }
            if (this.grantAttribute.dataTypeId == GrantAttributeDataTypeEnum.Date) {
                this.grantAttribute.listValue = false;
            }
            this.previousDataTypeId = this.grantAttribute.dataTypeId;
        }

        private persistGrantAttribute(exitAfterSaving) {
            let isValid = this.isValid();
            if (!isValid) {
                this.uiAlertsService.danger("There are fields missing required for save. See the field(s) indicated below.")
                this.$scope.$broadcast("manualValidation", true);
                return;
            }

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
                        this.grantAttribute.listOfValues = [];
                        //only run if have access to Logi Reporting
                        if (this.$localStorage.userProfileLocal.accessibleMenus.indexOf("REPORTS.REPORTINGSTUDIO") > 0) {
                            this.grantAttributeSvc.refreshCubeAndSource(this.grantAttribute.name, true)
                                .then(() => {
                                    this.isCreatingNew = false;
                                    this.$state.go("GrantAttribute.Details", { id: result.createdIds[0] });
                                })
                                .catch((err) => {
                                    this.uiAlertsService.createErrorAlert(err);
                                });
                        }
                        else {
                            this.isCreatingNew = false;
                            this.$state.go("GrantAttribute.Details", { id: result.createdIds[0] });
                        }
                    }
                    // Clear all list of values

                    this.modifiedListOfValues = [];
                    this.deleteListOfValues = [];
                    if (!this.isCreatingNew)
                        this.$state.go("GrantAttribute.Details", { id: this.grantAttributeId });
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
        }
        savePromise = () => {
            let savePromise;
            if (this.isCreatingNew) {
                savePromise = this.grantAttributeSvc.createGrantAttribute(this.grantAttribute);
            }
            else {
                this.grantAttributeUpdate = {
                    description: this.grantAttribute.description,
                    disable: this.grantAttribute.disable,
                    id: this.grantAttributeId,
                    name: this.grantAttribute.name,
                    dataTypeId: this.grantAttribute.dataTypeId,
                    listValue: this.grantAttribute.listValue,
                    listOfValues: this.modifiedListOfValues,
                    deletedListOfValues: this.deleteListOfValues
                };
                savePromise = this.grantAttributeSvc.updateGrantAttribute(this.grantAttributeUpdate);
                this.deleteListOfValues = [];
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
            this.$confirm({ text: `Delete Grant Attribute : ${this.grantAttribute.name} ?`, ok: 'Yes', cancel: 'No' }, { size: 'sm' }).then(() => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();
                const deletePromise = this.grantAttributeSvc.deleteGrantAttribute(this.grantAttributeId);
                deletePromise.then((result) => {
                    if (result.successful) {
                        //only run if have access to Logi Reporting
                        if (this.$localStorage.userProfileLocal.accessibleMenus.indexOf("REPORTS.REPORTINGSTUDIO") > 0) {
                            this.grantAttributeSvc.refreshCubeAndSource(this.grantAttribute.name, false)
                                .catch((err) => {
                                    this.uiAlertsService.createErrorAlert(err);
                                });
                        }
                        this.uiAlertsService.success(`Grant Attribute deleted: ${this.grantAttribute.name}`);
                        this.$state.go("GrantAttribute", {}, { reload: true });
                    }
                }).catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
            });
        }

        onclickFunc = (row) => {
            this.oldValue = row.value;
            this.isBtnAddVisible = false;
            this.value = row.value;
        };

        deleteGrantAttribute = () => {
            this.delete();
        }

        addValueForListValue = (data) => {
            if (this.checkDuplicateData(data))
                return;
            this.grantAttribute.listOfValues.unshift({ id: 0, value: data, isValueUsed: false });
            if (!this.isCreatingNew)
                this.modifiedListOfValues.unshift({ id: 0, value: data, isValueUsed: false });
            this.gridOptions.data = this.grantAttribute.listOfValues;
            this.clearValueBox();
        };

        private clearValueBox() {
            this.value = "";
            this.currentScope.grantAttributeDetailForm.value.$setPristine();
            this.currentScope.grantAttributeDetailForm.value.$setUntouched();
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
            if (this.checkDuplicateData(data))
                return;
            const item = this.grantAttribute.listOfValues.find(item => item.value === this.oldValue);
            if (item.isValueUsed) {
                this.$confirm({
                    text: "The grant attribute list value contains grant data. Do you still want to update it? <br><br>" +
                        "[Existing Grant Attribute Data will persist, but updated list value won't be available for future selection]", ok: 'Yes', cancel: 'No'
                }, { size: 'sm', template: this.customModalTemplateProvider.template }).then(() => {
                    this.updateListOfValue(item, data);
                });
            }
            else
                this.updateListOfValue(item, data);
        };

        private updateListOfValue(item, data) {
            item.value = data;
            if (!this.isCreatingNew) {
                this.updateListValue(item, data);
            }
            this.toggleBtnFlag();
            this.clearValueBox();
        }

        private updateListValue(item: IGrantAttributeListOfValues, data) {
            const modifyData = this.modifiedListOfValues.find(item =>
                item.id === 0 ? item.value === this.oldValue : item.value === data
            );
            if (item.id === 0 && modifyData) {
                modifyData.value = data;
            } else if (item.id > 0 && !modifyData) {
                this.modifiedListOfValues.push(item);
            }
        }

        deleteValueForListValue = (data) => {
            const index = this.grantAttribute.listOfValues.findIndex(item => item.value === data);
            const isValueUsed = this.grantAttribute.listOfValues[index].isValueUsed;

            if (index === -1) {
                this.uiAlertsService.danger(`Value '${data}' doesn't exist.`);
                return;
            }

            if (isValueUsed) {
                this.$confirm({
                    text: "The grant attribute list value contains grant data. Do you still want to delete it? <br><br>" +
                        "[Existing Grant Attribute Data will persist, but deleted list value won't be available for future selection]", ok: 'Yes', cancel: 'No'
                }, { size: 'sm', template: this.customModalTemplateProvider.template }).then(() => {
                    this.deleteListOfValue(index, data);
                });
            }
            else
                this.deleteListOfValue(index, data);
        }

        private deleteListOfValue(index, data) {
            if (!this.isCreatingNew) {
                this.removeValueForUpdate(data);
            }
            this.grantAttribute.listOfValues.splice(index, 1);
            this.toggleBtnFlag();
            this.clearValueBox();
        }

        private removeValueForUpdate(data) {
            const item = this.grantAttribute.listOfValues.find((item) => item.value === data);
            if (item) {
                if (item.id === 0) {
                    const index = this.modifiedListOfValues.findIndex((modifiedItem) => modifiedItem.value === data);
                    if (index !== -1) {
                        this.modifiedListOfValues.splice(index, 1);
                    }
                } else {
                    this.deleteListOfValues.push(item);
                }
            }
        }

        cancelValueForListValue = () => {
            this.toggleBtnFlag();
            this.clearValueBox();
        }

        chkLstValueChange = () => {
            if (this.grantAttribute.listValue == false && this.grantAttribute.listOfValues.length > 0) {
                this.grantAttribute.listValue = true;
                this.uiAlertsService.danger("Can not change List Value. Please clear list of values to change List Value.");
                return;
            }
        }

    }
    interface IStateParams extends ng.ui.IStateService {
        id: number;
    }
    angular.module("settings.util")
        .controller("settingsUtilGrantAttributeDetailController", GrantAttributeDetailController);
}