namespace admin.status {
    interface ICimpLayoutModifyScope extends ng.IScope {
        cImpLayoutModifyForm: ng.IFormController,
    }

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
        equityHolderAttributeAsOfDateMappingField: settings.utilities.EquityHolderAttributeMappingField[] = [];
        grantAttributeMappingField: settings.utilities.GrantAttributeMappingField[] = [];
        customImportOperations: settings.utilities.CustomImportOperationType[] = [];
        selectedOperationType: settings.utilities.CustomImportOperation;
        connectorFileId: number;

        public static $inject: string[] = [
            "gatewaySvc",
            "$scope",
            "$uibModalInstance",
            "cImplog",
            "$confirm",
            "validationService",
        ];
       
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
            private readonly $scope: ICimpLayoutModifyScope,
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly cImplog: CImpLog,
            private readonly $confirm,
            private readonly validationService: ValidationService,
        ) {
            this.init();
        }

        //#region Methods: Private
        private async init(): Promise<void> {
            try {
                this.initialized = false;
                this.cImpLayoutId = this.cImplog.layoutId;
                this.fileTypeId = this.cImplog.fileType.fileTypeId;
                this.layoutName = this.cImplog.fileType.name;
                this.fileNameTemplate = this.cImplog.fileType.fileNameTemplate;
                this.connectorCompanyFileId = this.cImplog.fileType.connectorCompanyFileId;
                this.setCustomImportOperations();

                const grantAttributesPromise = this.getGrantAttributes()
                const equityHolderAttributesPromise = this.getEquityHolderAttributes();
                const equityHolderAttributesAsOfDatePromise = this.getEquityHolderAttributes();
                const mappingFieldsPromise = this.getMappingFields(this.fileTypeId);
                const customImportLayoutPromise = this.getCustomImportLayoutById(this.cImpLayoutId);
                const [equityHolderAttributesAsOfDateResult, grantAttributesResult, equityHolderAttributesResult, mappingFieldsResult, customImportLayoutResult] = await Promise.all([equityHolderAttributesAsOfDatePromise, grantAttributesPromise, equityHolderAttributesPromise, mappingFieldsPromise, customImportLayoutPromise]);
                if (equityHolderAttributesResult && equityHolderAttributesResult.data) {
                    this.equityHolderAttributeMappingField = equityHolderAttributesResult.data;
                }
                if (equityHolderAttributesAsOfDateResult && equityHolderAttributesAsOfDateResult.data) {

                    this.equityHolderAttributeAsOfDateMappingField = equityHolderAttributesAsOfDateResult.data.filter(attr => !attr.disable && attr.isTracked).sort((a, b) => a.name.localeCompare(b.name));
                }
                if (grantAttributesResult && grantAttributesResult.data) {

                    this.grantAttributeMappingField = grantAttributesResult.data.filter(attr => !attr.disable).sort((a, b) => a.name.localeCompare(b.name));
                }
                this.mappingFields = this.sortMappingFields(mappingFieldsResult.value);
                if (customImportLayoutResult && customImportLayoutResult.value) {
                    this.tableRows = customImportLayoutResult.value.layoutColumns.map(x => ({
                        selectedMappingField: this.mappingFields.find(mf => mf.id === x.columnId),
                        selectedEquityHolderAttributeMappingField: this.equityHolderAttributeMappingField.find(ehmf => ehmf.id === x.equityHolderAttributeId),
                        selectedEquityHolderAttributeAsOfDateMappingField: this.equityHolderAttributeAsOfDateMappingField.find(ehmf => ehmf.id === x.equityHolderAttributeIdAsOfDate),
                        selectedGrantAttributeMappingField: this.grantAttributeMappingField.find(gamf => gamf.id === x.grantAttributeId),
                        columnOrder: x.columnOrder,
                        format: x.format,
                        title: x.title,
                        updateWithNull: x.updateWithNull
                    }));
                    this.selectedOperationType = customImportLayoutResult.value.operationType;
                    this.ignoredLines = customImportLayoutResult.value.ignoredLines;
                    this.connectorFileId = customImportLayoutResult.value.connectorFileId;
                    this.hasChanges = false;
                    this.watchForChanges();
                    this.watchForOperationTypeChanges();

                    this.$scope.$on("cImpLayoutModifyFormValidation", (event, data) => {
                        this.validationService.setFormDirty(this.$scope.cImpLayoutModifyForm);
                    });
                }
                else {
                    this.showErrorMessage(customImportLayoutResult.errors.join(', '));
                    this.$uibModalInstance.close(null);
                }
            } catch (error) {
                this.showErrorMessage('Error loading custom import layout.');
                this.$uibModalInstance.close(null);
            } finally {
                this.initialized = true;
                await this.$scope.$applyAsync();
            }
        }

        private sortMappingFields(mappingFields: settings.utilities.MappingField[]): settings.utilities.MappingField[] {
            let keyMappingFields = mappingFields.filter(x => x.requirementType === settings.utilities.RequirementType.Key);
            keyMappingFields = keyMappingFields.sort((a, b) => a.fieldName.localeCompare(b.fieldName));
            let otherMappingFields = mappingFields.filter(x => x.requirementType !== settings.utilities.RequirementType.Key);
            otherMappingFields = otherMappingFields.sort((a, b) => a.fieldName.localeCompare(b.fieldName));
            const sortedMappingFields = keyMappingFields.concat(otherMappingFields);
            return sortedMappingFields;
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
            let errorMessages = [];

            // Validate required/invalid mapping fields
            let isValid = true;
            this.tableRows.forEach((row, index) => {
                if (!!row.selectedMappingField) {
                    const hasMappingFieldError = typeof (row.selectedMappingField) !== 'object'
                        || !this.mappingFields.some(x => x.id === row.selectedMappingField.id);

                    if (hasMappingFieldError) {
                        isValid = false;
                        this.$scope.cImpLayoutModifyForm[`field-map-${index}`].$setValidity('invalidFormat', false);
                    } else {
                        this.$scope.cImpLayoutModifyForm[`field-map-${index}`].$setValidity('invalidFormat', true);
                    }

                    if (row.selectedMappingField.isEquityHolderAttributeAsOfDate) {
                        const hasEquityHolderAttributeAsOfDateMappingFieldError =
                            typeof (row.selectedEquityHolderAttributeAsOfDateMappingField) !== 'object'
                            || !this.equityHolderAttributeAsOfDateMappingField.some(x => x.id === row.selectedEquityHolderAttributeAsOfDateMappingField.id);

                        if (hasEquityHolderAttributeAsOfDateMappingFieldError) {
                            isValid = false;
                            this.$scope.cImpLayoutModifyForm[`participant-attribute-asofdate-field-map-${index}`].$setValidity('invalidFormat', false);
                        } else {
                            this.$scope.cImpLayoutModifyForm[`participant-attribute-asofdate-field-map-${index}`].$setValidity('invalidFormat', true);
                        }
                    }
                    if (row.selectedMappingField.isEquityHolderAttribute) {
                        const isTracked = row.selectedEquityHolderAttributeMappingField?.isTracked;
                        if (isTracked) {
                            
                            const asOfDateSelected = this.tableRows.some(asOfDateRow =>
                                asOfDateRow.selectedMappingField?.isEquityHolderAttributeAsOfDate &&
                                asOfDateRow.selectedEquityHolderAttributeAsOfDateMappingField?.id === row.selectedEquityHolderAttributeMappingField?.id
                            );
                            if (!asOfDateSelected) {
                                isValid = false;
                                errorMessages.push(
                                    `Equity Holder Attribute "${row.selectedEquityHolderAttributeMappingField?.name}" is tracked but does not have a corresponding "As Of Date" selected.`
                                );
                                this.$scope.cImpLayoutModifyForm[`participant-attribute-field-map-${index}`].$setValidity('missingAsOfDate', false);
                            } else {
                                this.$scope.cImpLayoutModifyForm[`participant-attribute-field-map-${index}`].$setValidity('missingAsOfDate', true);
                            }
                        }
                        const hasEquityHolderAttributeMappingFieldError =
                            typeof (row.selectedEquityHolderAttributeMappingField) !== 'object'
                            || !this.equityHolderAttributeMappingField.some(x => x.id === row.selectedEquityHolderAttributeMappingField.id);

                        if (hasEquityHolderAttributeMappingFieldError) {
                            isValid = false;
                            this.$scope.cImpLayoutModifyForm[`participant-attribute-field-map-${index}`].$setValidity('invalidFormat', false);
                        } else {
                            this.$scope.cImpLayoutModifyForm[`participant-attribute-field-map-${index}`].$setValidity('invalidFormat', true);
                        }
                    }
                    if (row.selectedMappingField.isGrantAttribute) {
                        const hasGrantAttributeMappingFieldError =
                            typeof (row.selectedGrantAttributeMappingField) !== 'object'
                            || !this.grantAttributeMappingField.some(x => x.id === row.selectedGrantAttributeMappingField.id);
                        if (hasGrantAttributeMappingFieldError) {
                            isValid = false;
                            this.$scope.cImpLayoutModifyForm[`grant-attribute-field-map-${index}`].$setValidity('invalidFormat', false);
                        } else {
                            this.$scope.cImpLayoutModifyForm[`grant-attribute-field-map-${index}`].$setValidity('invalidFormat', true);
                        }
                    }

                    if (row.selectedMappingField.type === 'D') {
                        const hasAdditionalFieldMapError = !row.format;

                        if (hasAdditionalFieldMapError) {
                            isValid = false;
                            this.$scope.cImpLayoutModifyForm[`additional-field-map-${index}`].$setValidity('invalidFormat', false);
                        } else {
                            this.$scope.cImpLayoutModifyForm[`additional-field-map-${index}`].$setValidity('invalidFormat', true);
                        }
                    }

                    const hasColumnOrderError = !row.columnOrder;
                    if (hasColumnOrderError) {
                        isValid = false;
                        this.$scope.cImpLayoutModifyForm[`column-order-${index}`].$setValidity('invalidFormat', false);
                    } else {
                        this.$scope.cImpLayoutModifyForm[`column-order-${index}`].$setValidity('invalidFormat', true);
                    }
                }
            });

            if (!isValid || !this.$scope.cImpLayoutModifyForm.$valid) {
                errorMessages.push('There are fields missing or invalid required for save. See the field(s) indicated below.');
                this.$scope.$broadcast("cImpLayoutModifyFormValidation", true);
            }

            // Validate column orders are unique
            var columnOrderSet = new Set(this.tableRows.map(x => x.columnOrder));
            if (columnOrderSet.size !== this.tableRows.length) {
                errorMessages.push('Column order must be unique.');
            }

            // Validate mapping fields are unique
            const populatedMappingFields = this.tableRows.filter(x => !!x.selectedMappingField && typeof (x.selectedMappingField) === 'object' && !x.selectedMappingField.isEquityHolderAttribute && !x.selectedMappingField.isEquityHolderAttributeAsOfDate && !x.selectedMappingField.isGrantAttribute);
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

            // Validate EquityHolderAttributeAsOfDate
            const equityHolderAttributesAsOfDate = this.tableRows.filter(x => x.selectedEquityHolderAttributeAsOfDateMappingField);
            var equityHolderAttributeAsOfDateSet = new Set(equityHolderAttributesAsOfDate.map(x => x.selectedEquityHolderAttributeAsOfDateMappingField.id));
            if (equityHolderAttributeAsOfDateSet.size !== equityHolderAttributesAsOfDate.length) {
                errorMessages.push('Participant Attribute As of Date fields must be unique');
            }
            // Validate GrantAttribute
            const grantAttributes = this.tableRows.filter(x => x.selectedGrantAttributeMappingField);
            var grantAttributeSet = new Set(grantAttributes.map(x => x.selectedGrantAttributeMappingField.id));
            if (grantAttributeSet.size !== grantAttributes.length) {
                errorMessages.push('Grant Attribute fields must be unique');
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
                errorMessages.push(`Missing required mapping fields: ${missingCustomImportLayoutColumns.map(x => x.fieldName).join(', ')}.`);
            }

            const ignoredLinesPattern = /^\s*(\d+|\d+-\d+|last \d+)(,\s*(\d+|\d+-\d+|last \d+))*\s*$/i;
            if (this.ignoredLines && !ignoredLinesPattern.test(this.ignoredLines)) {
                errorMessages.push('Invalid format for ignoredLines lines. Expected formats: "1,2,3" or "4-5" or "last 4".');
            }

            return {
                isValid: errorMessages.length === 0,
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

        private getGrantAttributes() {  
            var resource = this.gatewaySvc.createResourceWithParams('/em/api/grantattribute');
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
        public async updateLayout(): Promise<void> {
            try {
                const validationResult = this.validateLayout();

                if (!validationResult.isValid) {
                    this.showErrorMessage(validationResult.errorMessages.join(', '));
                    return;
                }

                this.initialized = false;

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
                            equityHolderAttributeId: x.selectedEquityHolderAttributeMappingField?.id,
                            equityHolderAttributeIdAsOfDate: x.selectedEquityHolderAttributeAsOfDateMappingField?.id,
                            grantAttributeId: x.selectedGrantAttributeMappingField?.id,
                        };
                    }),
                    actionType: this.cImplog.actionType
                };

                const saveLayoutResult = await this.saveLayout(layout);
                this.initialized = true;
                this.$uibModalInstance.close(saveLayoutResult);
            } catch (e) {
                this.initialized = true;
                await this.$scope.$applyAsync();
                this.showErrorMessage('Error updating Layout.');
            }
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