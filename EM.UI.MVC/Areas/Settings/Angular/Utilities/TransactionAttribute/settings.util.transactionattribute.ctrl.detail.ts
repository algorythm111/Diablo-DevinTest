namespace settings.utilities {
    class TransactionAttributeDetailController {

        transactionAttribute: ITransactionAttributeCreate = {
            name: "",
            description: "",
            disable: false,
            dataTypeId: TransactionAttributeDataTypeEnum.Text
        };
        transactionAttributeId: number;
        isCreatingNew: boolean = false;
        lstDataType: ITransactionAttributeDataType[] = [];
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
                action: () => this.deleteTransactionAttribute(),
                safeForReadOnly: false,      
                hide: () => this.isCreatingNew
            }
        ];
        transactionAttributeUpdate: ITransactionAttributeUpdate;
        $localStorage: any;
        safeForReadOnly: boolean;
        previousDataTypeId: number = TransactionAttributeDataTypeEnum.Text;
        isBtnAddVisible: boolean = true;
        transactionAttributeDataTypeEnum = TransactionAttributeDataTypeEnum;
        get currentScope() {
            return this.$scope as any;
        }
        public static readonly $inject = [
            "$scope",
            "utilitiesMainSvc",
            "transactionAttributeSvc",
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
            private transactionAttributeSvc: utilities.TransactionAttributeService,
            private validationService: ValidationService,
            private stateParams: IStateParams,
            private uiAlertsService: uic.UiAlertsService,
            private $state: ng.ui.IStateService,
            private $confirm: IConfirmFactory,
            private localStorage: LocalStorageService,
            private customModalTemplateProvider: util.interfaces.ICustomModalTemplateProvider
        ) {
            this.$localStorage = this.localStorage;
            this.transactionAttributeId = this.stateParams?.id;
            utilitiesMainService.isInitialized.intialized = false;
            this.isCreatingNew = this.isNewItem(this.transactionAttributeId);
            this.getDataType();
            this.setScopeWatchers();

            if (!this.isNewItem(this.transactionAttributeId)) {
                this.loadData(this.transactionAttributeId);
            }
        }

        private setScopeWatchers() {
            this.currentScope.$watch('transactionAttributeDetailForm.$valid', value => {
                if (!angular.isUndefined(value)) {
                    this.validationContext.transactionAttributeDetailForm = value;
                }
            });
            this.currentScope.$on("manualValidation", () => {
                this.validationService.setFormDirty(this.currentScope.transactionAttributeDetailForm);
            });
        }

        private getEnumValues<ITransactionAttributeDataType>(enumType: ITransactionAttributeDataType): { name: string, id: number }[] {
            return Object.keys(enumType)
                .filter(key => isNaN(Number(key)))
                .map(key => ({ name: key, id: (enumType as number)[key] }));
        }

        private getDataType() {
            this.lstDataType = this.getEnumValues(TransactionAttributeDataTypeEnum);
            if (this.isCreatingNew) {
                this.transactionAttribute.dataTypeId = TransactionAttributeDataTypeEnum.Text;
            }
        }

        private loadData(transactionAttributeId) {
            this.utilitiesMainService.isInitialized.intialized = false;
            const getTransactionAttributePromise = this.transactionAttributeSvc.getTransactionAttributeById(transactionAttributeId);
            getTransactionAttributePromise.then(result => {
                this.transactionAttribute = result;
                this.previousDataTypeId = result.dataTypeId;

                //verify if the attribute is used in the logi
                if (!this.transactionAttribute.disable) {
                    this.transactionAttributeSvc.isAttributeUsedInLogi(this.transactionAttribute.name)
                        .then((resource: any) => {
                            if (resource)
                                this.isAttributeUsedInLogi = resource.isAttributeInLogi;
                        });
                } else {
                    this.isAttributeUsedInLogi = false;
                }
            });
            getTransactionAttributePromise.catch((err) => {
                this.uiAlertsService.danger(err);
            });
            getTransactionAttributePromise.finally(() => {
                this.utilitiesMainService.isInitialized.intialized = true;
            });
        }

        saveChanges = () => {
            this.persistTransactionAttribute(false);
        }

        saveChangesAndExit = () => {
            this.persistTransactionAttribute(true);
        }
        private isValid = () => {
            return this.validationContext.transactionAttributeDetailForm
        };
        private delete() {
            this.$confirm({ text: `Delete Transaction Attribute : ${this.transactionAttribute.name} ?`, ok: 'Yes', cancel: 'No' }, { size: 'sm' }).then(() => {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createSavingAlert();
                const deletePromise = this.transactionAttributeSvc.deleteTransactionAttribute(this.transactionAttributeId);
                deletePromise.then((result) => {
                    if (result.successful) {
                        this.uiAlertsService.success(`Transaction Attribute deleted: ${this.transactionAttribute.name}`);
                        this.$state.go("TransactionAttribute", {}, { reload: true });
                    }
                }).catch((err) => {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(err);
                });
            });
        }
        deleteTransactionAttribute = () => {
            this.delete();
        }
        changeDatatype = () => {
            this.previousDataTypeId = this.transactionAttribute.dataTypeId;
        }

        private persistTransactionAttribute(exitAfterSaving) {
            let isValid = this.isValid();
            if (!isValid) {
                this.uiAlertsService.danger("There are fields missing required for save. See the field(s) indicated below.")
                this.$scope.$broadcast("manualValidation", true);
                return;
            }

            this.utilitiesMainService.isInitialized.intialized = false;
            this.uiAlertsService.createSavingAlert();
            this.currentScope.transactionAttributeDetailForm.$setPristine();
            let savePromise = this.savePromise();
            savePromise.then((result) => {
                if (result.successful) {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createSavedAlert();
                    if (exitAfterSaving) {
                        this.$state.go("TransactionAttribute", {}, { reload: true });
                        return;
                    }
                    if (this.isCreatingNew) {
                        this.transactionAttributeId = result.createdIds[0];
                        this.isCreatingNew = false;
                        this.$state.go("TransactionAttribute.Details", { id: this.transactionAttributeId });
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
        }

        savePromise = () => {
            let savePromise;
            if (this.isCreatingNew) {
                savePromise = this.transactionAttributeSvc.createTransactionAttribute(this.transactionAttribute);
            }
            else {
                this.transactionAttributeUpdate = {
                    description: this.transactionAttribute.description,
                    disable: this.transactionAttribute.disable,
                    id: this.transactionAttributeId,
                    name: this.transactionAttribute.name,
                    dataTypeId: this.transactionAttribute.dataTypeId,
                };
                savePromise = this.transactionAttributeSvc.updateransactionAttribute(this.transactionAttributeUpdate);
            }
            return savePromise;
        }

        public exitWithoutSaving = () => {
            this.$state.go("TransactionAttribute", {}, { reload: true });
        }

        private isNewItem(id) {
            this.utilitiesMainService.isInitialized.intialized = true;
            return !id;
        }
    }
    interface IStateParams extends ng.ui.IStateService {
        id: number;
    }
    angular.module("settings.util")
        .controller("settingsUtilTransactionAttributeDetailController", TransactionAttributeDetailController);
}