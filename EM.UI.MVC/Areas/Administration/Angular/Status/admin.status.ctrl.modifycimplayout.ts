namespace admin.status {
    class CImpLayoutModifyController {
        initialized: boolean = false;
        cImpLayoutId: number;
        layoutName: string;
        fileNameTemplate: string; 
        ignoredLines: string; 
        connectorCompanyFileId: number;
        fileTypeId: number;
        tableRows: CustomImportMappingRow[] = [];
        hasChanges: boolean = false;
        mappingFields: settings.utilities.MappingField[] = [];
        equityHolderAttributeMappingField: settings.utilities.EquityHolderAttributeMappingField[] = [];
        customImportOperations: settings.utilities.CustomImportOperationType[] = [];
        selectedOperationType: settings.utilities.CustomImportOperation;
        connectorFileId: number;
        public static $inject: string[] = [
            "gatewaySvc",
            "$scope",
            "$uibModalInstance",
            "cImplog",
            "$confirm"
        ];
       
        //public readonly dateFormats = [
        //    'M/d/yyyy',
        //    'M/d/yyyy h:mm:ss tt',
        //    'yyyyMMdd',
        //    'MMM dd yyyy h:mm:ss tt',
        //    'MMM dd yyyy h:mm:sstt'
        //];
        public readonly dateFormats = [
            'M/d/yyyy',
            'M/d/yyyy h:mm:ss tt',
            'yyyyMMdd',
            'MMM dd yyyy h:mm:ss tt',
            'MMM dd yyyy h:mm:sstt',
            'dd-M-yyyy',
            'dd-MM-yyyy',
            'dd-MMM-yyyy',
            'dd-MMMM-yyyy',
            'dd/MMM/yyyy',
            'dd/MMMM/yyyy',
            'MM-dd-yyyy',
            'MMM-dd-yyyy',
            'MM/dd/yyyy',
            'MMMM dd, yyyy',
            'yyyy-MM-dd',
            'yyyy-MMM-dd'
        ];
        constructor(
            private readonly gatewaySvc: GatewayService,
            private readonly $scope: ng.IScope,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly cImplog: CImpLog,
            private readonly $confirm
        ) {
            this.init();
        }
        //#region Methods: Private
        private init(): void {
            this.cImpLayoutId = this.cImplog.layoutId;
            this.fileTypeId = this.cImplog.fileType.fileTypeId;
            this.layoutName = this.cImplog.fileType.name;
            this.fileNameTemplate = this.cImplog.fileType.fileNameTemplate
            this.connectorCompanyFileId = this.cImplog.fileType.connectorCompanyFileId;
            this.setCustomImportOperations();

            var equityHolderAttributesPromise = this.getEquityHolderAttributes();

            equityHolderAttributesPromise.then((result) => {
                if (result && result.data) {
                    this.equityHolderAttributeMappingField = result.data;
                }

                this.getMappingFields(this.fileTypeId).then((result) => {
                    this.mappingFields = result.value;
                    return this.getCustomImportLayoutById(this.cImpLayoutId);
                }).then((result) => {
                    if (result && result.value) {
                        this.tableRows = result.value.layoutColumns.map(x => ({
                            selectedMappingField: this.mappingFields.find(mf => mf.id === x.columnId),
                            selectedEquityHolderAttributeMappingField: this.equityHolderAttributeMappingField.find(ehmf => ehmf.id === x.equityHolderAttributeId),
                            columnOrder: x.columnOrder,
                            format: x.format,
                            title: x.title,
                            updateWithNull: x.updateWithNull
                        }));
                        this.selectedOperationType = result.value.operationType;
                        this.ignoredLines = result.value.ignoredLines;
                        this.connectorFileId = result.value.connectorFileId;
                        this.initialized = true;
                        this.hasChanges = false;
                        this.watchForChanges();
                        this.watchForOperationTypeChanges();
                    }
                    else {
                        this.showErrorMessage(result.errors.join(', '));
                        this.$uibModalInstance.close(null);
                    }
                }).catch((error) => {
                    this.showErrorMessage('Error loading custom import layout.');
                });
            }).catch((error) => {
                this.showErrorMessage('Error loading custom import layout.');
            });
        }
        private watchForChanges(): void {
            const unbindWatch = this.$scope.$watch(
                () => this.tableRows,
                (newValue, oldValue) => {
                    if (newValue !== oldValue) {
                        this.hasChanges = true;
                        unbindWatch();
                    }
                },
                true
            );
        }

        private showErrorMessage(message: string): void {
            this.$confirm({ text: message, title: 'Error' },
                { size: 'sm' }, {})
                .then(() => {
                    return;
                }, () => {
                    return;
                })
        }

        private setCustomImportOperations(): void {
            const { configs } = this.cImplog.fileType;

            const insertImportTypeConfig = configs.find(c => c.configCode === settings.utilities.FileTypeConfigCode.InsertImportType);
            const isInsertImportTypeEnabled = insertImportTypeConfig && insertImportTypeConfig.enabled;
            if (isInsertImportTypeEnabled) {
                this.customImportOperations.push({
                    name: "Insert",
                    value: settings.utilities.CustomImportOperation.Insert,
                });
            }

            const updateImportTypeConfig = configs.find(c => c.configCode === settings.utilities.FileTypeConfigCode.UpdateImportType);
            const isUpdateImportTypeConfigEnabled = updateImportTypeConfig && updateImportTypeConfig.enabled;
            if (isUpdateImportTypeConfigEnabled) {
                this.customImportOperations.push({
                    name: "Update",
                    value: settings.utilities.CustomImportOperation.Update,
                });
            }

            const insertAndUpdateImportTypeConfig = configs.find(c => c.configCode === settings.utilities.FileTypeConfigCode.InsertAndUpdateImportType);
            const isinsertAndUpdateImportTypeEnabled = insertAndUpdateImportTypeConfig && insertAndUpdateImportTypeConfig.enabled;
            if (isinsertAndUpdateImportTypeEnabled) {
                this.customImportOperations.push({
                    name: "Insert and Update",
                    value: settings.utilities.CustomImportOperation.InsertAndUpdate,
                });
            }
        }
        
        private watchForOperationTypeChanges(): void {
            const unbindWatch = this.$scope.$watch(
                () => this.selectedOperationType,
                (newValue, oldValue) => {
                    if (newValue !== oldValue) {
                        this.hasChanges = true;
                        unbindWatch();
                    }
                },
                true
            );
        }

        private validateLayout(): settings.utilities.ValidateResult {
            let isValid = true;
            let errorMessages = [];

            var columnOrderSet = new Set(this.tableRows.map(x => x.columnOrder));
            if (columnOrderSet.size !== this.tableRows.length) {
                isValid = false;
                errorMessages.push('Column order must be unique.');
            }

            const populatedMappingFields = this.tableRows.filter(x => x.selectedMappingField && !x.selectedMappingField.isEquityHolderAttribute);
            var mappingFieldSet = new Set(populatedMappingFields.map(x => x.selectedMappingField.id));
            if (mappingFieldSet.size !== populatedMappingFields.length) {
                errorMessages.push('Mapping fields must be unique');
            }

            // Validate EquityHolderAttribute
            const equityHolderAttributes = this.tableRows.filter(x => x.selectedEquityHolderAttributeMappingField);
            var equityHolderAttributeSet = new Set(equityHolderAttributes.map(x => x.selectedEquityHolderAttributeMappingField.id));
            if (equityHolderAttributeSet.size !== equityHolderAttributes.length) {
                errorMessages.push('Participant Attribute fields must be unique');
            }

            //Validate Missing Date Formats
            const dateMappingFields = this.tableRows.filter(x => x.selectedMappingField && x.selectedMappingField.type === 'D');
            const missingFormatDateFields = dateMappingFields.filter(x => !x.format);

            if (missingFormatDateFields.length > 0)
                errorMessages.push(`Missing date format for mapping fields: ${missingFormatDateFields.map(x => x.title).join(', ')}`);  

            // Validate Required Fields
            const requiredColumns = this.mappingFields.filter(x => x.requirementType === settings.utilities.RequirementType.Key || x.requirementType === settings.utilities.RequirementType.NotNull);

            const missingCustomImportLayoutColumns: settings.utilities.MappingField[] = [];

            const keyMappingFields = requiredColumns.filter(x => x.requirementType === settings.utilities.RequirementType.Key);
            const missingKeyMappingFields = keyMappingFields.filter(x => !this.tableRows.some(y => y.selectedMappingField && y.selectedMappingField.id === x.id));
            missingCustomImportLayoutColumns.push(...missingKeyMappingFields);

            if (this.selectedOperationType === settings.utilities.CustomImportOperation.Insert) {
                const notNullMappingFields = requiredColumns.filter(x => x.requirementType === settings.utilities.RequirementType.NotNull);
                const missingNotNullMappingFields = notNullMappingFields.filter(x => !this.tableRows.some(y => y.selectedMappingField && y.selectedMappingField.id === x.id));
                missingCustomImportLayoutColumns.push(...missingNotNullMappingFields);
            }

            if (missingCustomImportLayoutColumns.length) {
                isValid = false;
                errorMessages.push(`Missing required mapping fields: ${missingCustomImportLayoutColumns.map(x => x.fieldName).join(', ')}.`);
            }

            isValid = errorMessages.length === 0;

            return {
                isValid,
                errorMessages: errorMessages,
            };
        }

        private getCustomImportLayoutById(layoutid) {
            var resource = this.gatewaySvc.createResourceWithParams('/em/api/customimport/layout/:cImpLayoutId', { cImpLayoutId: layoutid });
            return resource.query().$promise;
        }
    
        private getEquityHolderAttributes() {
            var resource = this.gatewaySvc.createResourceWithParams('/em/api/equityholderattribute');
            return resource.query().$promise;
        }
    
        private getMappingFields(fileTypeId) {
            var mappingFieldsListResource = this.gatewaySvc.createResourceWithParams('/em/api/customimport/mappingFields/:fileTypeId', { fileTypeId: fileTypeId });
            return mappingFieldsListResource.query().$promise;
        }

        private saveLayout(layout) {
            var fileTypesListResource = this.gatewaySvc.createResourceWithParams('/em/api/customimport/layout/overwrite');
            return fileTypesListResource.set(layout).$promise;
        }

        //#endregion
        //#region Methods: Public
        public updateLayout(): void {

            const validationResult = this.validateLayout();

            if (!validationResult.isValid) {
                this.showErrorMessage(validationResult.errorMessages.join(', '));
                return;
            }

            var layout: CustomImportLayout = {
                fileTypeId: this.fileTypeId,
                fileNameTemplate: this.fileNameTemplate,
                ignoredLines: this.ignoredLines,
                connectorCompanyFileId: this.connectorCompanyFileId,
                layoutName: this.layoutName,
                connectorFileId: this.connectorFileId,
                operationType: this.selectedOperationType,
                layoutColumns: this.tableRows.filter(x => x.selectedMappingField).map((x, index) => {
                    return {
                        columnId: x.selectedMappingField.id,
                        columnOrder: x.columnOrder,
                        format: x.format,
                        title: x.title,
                        updateWithNull: x.updateWithNull,
                        equityHolderAttributeId: x.selectedEquityHolderAttributeMappingField?.id
                    };
                }),
                actionType: this.cImplog.actionType
            };
            this.initialized = false;
            var saveLayoutResultPromise = this.saveLayout(layout);
            saveLayoutResultPromise.then((res) => {
                this.$uibModalInstance.close(res);
            }).catch((error) => {
                this.showErrorMessage('Error updating Layout.');
            });
        }
        public close(): void {
            if (this.hasChanges) {
                this.$confirm({ text: 'Unsubmitted or unverified changes will be discarded.', title: 'Warning' },
                    { size: 'sm' }, {})
                    .then(() => {
                        this.$uibModalInstance.close(null);
                    }, () => {
                        return;
                    });
            }
            else {
                this.$uibModalInstance.close(null);
            }
        }

        public shouldShowOverwriteExistingDataCheckbox(selectedMappingField?: settings.utilities.MappingField): boolean {
            if (!selectedMappingField) {
                return false;
            }

            const disableOverrideWithNullValueRequirementTypes = [
                settings.utilities.RequirementType.Key,
                settings.utilities.RequirementType.NotNull,
                settings.utilities.RequirementType.OptionalOnInsertButNotNullOnUpdate,
            ];

            return [settings.utilities.CustomImportOperation.InsertAndUpdate, settings.utilities.CustomImportOperation.Update].includes(this.selectedOperationType) && !disableOverrideWithNullValueRequirementTypes.includes(selectedMappingField.requirementType);                
        }
        //#endregion
    }
    (function () {
        try {
            angular.module('admin.status')
                .controller('cImpLayoutModifyModalController', CImpLayoutModifyController);
        } catch (e) {
            // ignore
        }
        try {
            angular.module('settings.util')
                .controller('cImpLayoutModifyModalController', CImpLayoutModifyController);
        } catch (e) {
            // ignore
        }
    })();
}