namespace settings.utilities {
    interface ICustomImportMappingScope extends ng.IScope {
        customImportMappingForm: ng.IFormController,
    }

    class SettingsUtilitiesCustomImportMappingController implements ng.IController {

        fileType: FileType;
        fields: string[];
        mappingFields: MappingField[];
        equityHolderAttributeMappingField: EquityHolderAttributeMappingField[] = [];
        equityHolderAttributeAsOfDateMappingField: EquityHolderAttributeMappingField[] = [];
        grantAttributeMappingField: GrantAttributeMappingField[] = [];
        tableRows: TableRow[];
        layoutName: string;
        ignoredLines: string;
        file: Uint8Array;
        action: Action;
        fileName: string;
        selectedOperationType: CustomImportOperation;
        customImportOperations: CustomImportOperationType[];
        existingFileTypes: CustomImportLayoutDescriptor[] = [];
        fileNameTemplate: string;

        public static readonly $inject = [
            '$stateParams',
            'utilitiesMainSvc',
            '$state',
            '$scope',
            'customImportGateway',
            'equityHolderAttributeSvc',
            'grantAttributeSvc',
            'uiAlertsService',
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

        public actions: Readonly<uic.types.ICallbackAction[]> = [
            {
                displayName: 'Save and Import',
                action: () => this.continue(),
                safeForReadOnly: false,
                disabled: () => this.action === Action.Validate,
            },
            {
                displayName: 'Save and Validate Only',
                action: () => this.saveAndValidateOnly(),
                safeForReadOnly: false,
            },
            {
                displayName: 'Save layout without Import or Validation',
                action: () => this.saveForLater(),
                safeForReadOnly: false,
            },
            {
                displayName: 'Exit without saving',
                action: () => this.cancel(),
                safeForReadOnly: true,
            },
        ];

        constructor(
            private $stateParams: StateParams,
            private utilitiesMainSvc: utilities.MainUtilitiesService,
            private $state: ng.ui.IStateService,
            private $scope: ICustomImportMappingScope,
            private customImportGateway: ISettingsUtilitiesCustomImportGateway, 
            private equityHolderAttributeSvc: utilities.EquityHolderAttributeService,
            private grantAttributeSvc: utilities.GrantAttributeService,
            private uiAlertsService: uic.UiAlertsService,
            private validationService: ValidationService,
        ) {
            if (!this.$stateParams.fields
                || !this.$stateParams.file
                || this.$stateParams.fields.length === 0
                || this.$stateParams.file.length === 0) {
                this.$state.go("CustomImport", null, { reload: true });
                return;
            }
            this.fields = this.$stateParams.fields;
            this.tableRows = this.fields.map(field => ({
                fieldName: field,
                updateWithNull: false,
            } as TableRow));
            this.fileType = this.$stateParams.fileType;
            this.file = this.$stateParams.file;
            this.action = this.$stateParams.action;
            this.fileName = this.$stateParams.fileName;
            this.customImportOperations = this.getCustomImportOperations();
            this.selectedOperationType = null;

            this.init();
        }

        //#region Methods: Public

        public async continue(action: Action = null): Promise<void> {
            try {
                if (action === null) {
                    action = this.action;
                }
                this.utilitiesMainSvc.isInitialized.intialized = false;
                this.uiAlertsService.clearAlerts();
                const validationResult = this.validateLayout();

                if (validationResult.isValid) {
                    const layout = this.buildLayout(action);

                    const saveLayoutResult = await this.customImportGateway.saveLayout(layout);

                    if (saveLayoutResult && saveLayoutResult.successful) {
                        const layoutId = saveLayoutResult.createdIds[0];
                        const connectorCompanyFileId = saveLayoutResult.createdIds[1];

                        const issuerImportResult = await this.customImportGateway.issuerImport({ layoutId: layoutId, fileContent: this.file, actionType: action, fileName: this.fileName, connectorCompanyFileId: connectorCompanyFileId });

                        if (issuerImportResult.successful) {
                            this.uiAlertsService.createSavedAlert();

                            this.$scope.customImportMappingForm.$setPristine();
                            await this.$scope.$applyAsync();
                            window.location.href = '/em/Administration/Status/Index#/ImportStatus';
                        }
                    } else {
                        this.showAlerts(saveLayoutResult.errors);
                    }
                } else {
                    this.uiAlertsService.createWarningAlerts(validationResult.errorMessages);
                }
            } catch (e) {
                this.uiAlertsService.createErrorAlert(e);
            } finally {
                this.utilitiesMainSvc.isInitialized.intialized = true;
                await this.$scope.$applyAsync();
            }
        }

        public async saveAndValidateOnly(): Promise<void> {
            const action = Action.Validate;
            await this.continue(action);
        }

        public async saveForLater(): Promise<void> {
            try {
                this.utilitiesMainSvc.isInitialized.intialized = false;
                this.uiAlertsService.clearAlerts();
                const validationResult = this.validateLayout();

                if (validationResult.isValid) {
                    const layout = this.buildLayout();

                    const result = await this.customImportGateway.saveLayout(layout);

                    if (result && result.successful) {
                        this.uiAlertsService.createSavedAlert();
                        this.$scope.customImportMappingForm.$setPristine();
                        await this.$scope.$applyAsync();
                        this.$state.go("CustomImport", null, { reload: true });
                    } else {
                        result.errors.forEach(error => this.uiAlertsService.createErrorAlert(error));
                    }
                } else {
                    this.uiAlertsService.createWarningAlerts(validationResult.errorMessages);
                }
            } catch (e) {
                this.uiAlertsService.createErrorAlert(e);
            } finally {
                this.utilitiesMainSvc.isInitialized.intialized = true;
                await this.$scope.$applyAsync();
            }
        }

        public async cancel(): Promise<void> {
            await this.$state.go("CustomImport", null, { reload: true });
        }

        public shouldShowOverwriteExistingDataCheckbox(selectedMappingField?: MappingField): boolean {
            if (!selectedMappingField) {
                return false;
            }
            
            const disableOverrideWithNullValueRequirementTypes = [
                RequirementType.Key,
                RequirementType.NotNull,
                RequirementType.OptionalOnInsertButNotNullOnUpdate,
            ];

            return [CustomImportOperation.InsertAndUpdate, CustomImportOperation.Update].includes(this.selectedOperationType) && !disableOverrideWithNullValueRequirementTypes.includes(selectedMappingField.requirementType);
        }
      
        //#endregion

        //#region Methods: Private

        private async init(): Promise<void> {
            this.$scope.$on("customImportMappingFormValidation", (event, data) => {
                this.validationService.setFormDirty(this.$scope.customImportMappingForm);
            });

            setTimeout(async () => {
                try {
                    this.utilitiesMainSvc.isInitialized.intialized = false;

                    var fileTypesPromise = this.customImportGateway.getCustomImportLayouts();
                    fileTypesPromise.then((result) => {
                        this.existingFileTypes = result.value;
                    });
                    let getMappingFieldsResponse = await this.customImportGateway.getMappingFields(this.fileType.id);
                    let equityHolderAttributes = await this.equityHolderAttributeSvc.getEquityHolderAttributes();
                    let equityHolderAttributesAsOfDate = await this.equityHolderAttributeSvc.getEquityHolderAttributes();
                    let grantAttributes = await this.grantAttributeSvc.getGrantAttributes();

                    this.mappingFields = this.sortMappingFields(getMappingFieldsResponse.value);
                    this.equityHolderAttributeMappingField = equityHolderAttributes.data.sort((a, b) => a.name.localeCompare(b.name)); // Needed to override default sort by DisplayOrder to aphabeticall order only for CustomImports
                    this.equityHolderAttributeAsOfDateMappingField = equityHolderAttributesAsOfDate.data.filter(attr => !attr.disable && attr.isTracked).sort((a, b) => a.name.localeCompare(b.name)); // Needed to override default sort by DisplayOrder to aphabeticall order only for CustomImports
                    this.grantAttributeMappingField = grantAttributes.data.filter(attr => !attr.disable).sort((a, b) => a.name.localeCompare(b.name)); // Needed to override default sort by DisplayOrder to aphabeticall order only for CustomImports
                } catch (e) {
                    this.uiAlertsService.createErrorAlert(e);
                } finally {
                    this.utilitiesMainSvc.isInitialized.intialized = true;
                    await this.$scope.$applyAsync();
                }
            }, 0);
        }

        private sortMappingFields(mappingFields: MappingField[]): MappingField[] {
            let keyMappingFields = mappingFields.filter(x => x.requirementType === RequirementType.Key);
            keyMappingFields = keyMappingFields.sort((a, b) => a.fieldName.localeCompare(b.fieldName));
            let otherMappingFields = mappingFields.filter(x => x.requirementType !== RequirementType.Key);
            otherMappingFields = otherMappingFields.sort((a, b) => a.fieldName.localeCompare(b.fieldName));
            const sortedMappingFields = keyMappingFields.concat(otherMappingFields);
            return sortedMappingFields;
        }

        private showAlerts(errors: string[]): void {
            errors.forEach(error => {
                this.uiAlertsService.createErrorAlert(error)
            });
        }

        private validateLayout(): ValidateResult {
            let errorMessages = [];

            // Validate required/invalid mapping fields
            let isValid = true;
            this.tableRows.forEach((row, index) => {
                if (!!row.selectedMappingField) {
                    const hasMappingFieldError = typeof (row.selectedMappingField) !== 'object'
                        || !this.mappingFields.some(x => x.id === row.selectedMappingField.id);

                    // Check if the form is dirty and set validity accordingly
                    if (hasMappingFieldError) {
                        isValid = false;
                        this.$scope.customImportMappingForm[`field-map-${index}`].$setValidity('invalidFormat', false);
                    } else {
                        this.$scope.customImportMappingForm[`field-map-${index}`].$setValidity('invalidFormat', true);
                    }

                    if (row.selectedMappingField.isEquityHolderAttribute) {
                        const hasEquityHolderAttributeMappingFieldError = typeof (row.selectedEquityHolderAttributeMappingField) !== 'object'
                            || !this.equityHolderAttributeMappingField.some(x => x.id === row.selectedEquityHolderAttributeMappingField.id);

                        // Check if the form is dirty and set validity accordingly
                        if (hasEquityHolderAttributeMappingFieldError) {
                            isValid = false;
                            this.$scope.customImportMappingForm[`participant-attribute-field-map-${index}`].$setValidity('invalidFormat', false);
                        } else {
                            this.$scope.customImportMappingForm[`participant-attribute-field-map-${index}`].$setValidity('invalidFormat', true);
                        }
                    }

                    if (row.selectedMappingField.type === 'D') {
                        const hasAdditionalFieldMapError = !row.format;

                        // Check if the form is dirty and set validity accordingly
                        if (hasAdditionalFieldMapError) {
                            isValid = false;
                            this.$scope.customImportMappingForm[`additional-field-map-${index}`].$setValidity('invalidFormat', false);
                        } else {
                            this.$scope.customImportMappingForm[`additional-field-map-${index}`].$setValidity('invalidFormat', true);
                        }
                    }
                }
            });

            // === Validate Tracked Equity Holder Attributes and As Of Dates ===
            const trackedEquityAttributes = this.tableRows
                .filter(row =>
                    row.selectedMappingField?.isEquityHolderAttribute &&
                    row.selectedEquityHolderAttributeMappingField?.isTracked
                )
                .map(row => ({
                    id: row.selectedEquityHolderAttributeMappingField.id,
                    name: row.selectedEquityHolderAttributeMappingField.name,
                    formKey: `participant-attribute-field-map-${this.tableRows.indexOf(row)}`
                }));

            const asOfDateAttributes = this.tableRows
                .filter(row =>
                    row.selectedMappingField?.isEquityHolderAttributeAsOfDate &&
                    row.selectedEquityHolderAttributeAsOfDateMappingField?.isTracked
                )
                .map(row => ({
                    id: row.selectedEquityHolderAttributeAsOfDateMappingField.id,
                    name: row.selectedEquityHolderAttributeAsOfDateMappingField.name,
                    formKey: `participant-attribute-asofdate-field-map-${this.tableRows.indexOf(row)}`
                }));

            const asOfDateIdSet = new Set(asOfDateAttributes.map(a => a.id));
            const trackedAttrIdSet = new Set(trackedEquityAttributes.map(a => a.id));

            // 1. Tracked attribute missing As Of Date
            for (const attr of trackedEquityAttributes) {
                if (!asOfDateIdSet.has(attr.id)) {
                    isValid = false;
                    errorMessages.push(
                        `Tracked Equity Holder Attribute "${attr.name}" is missing its required As Of Date mapping.`
                    );
                    if (this.$scope.customImportMappingForm[attr.formKey]) {
                        this.$scope.customImportMappingForm[attr.formKey].$setValidity('missingAsOfDate', false);
                    }
                } else {
                    if (this.$scope.customImportMappingForm[attr.formKey]) {
                        this.$scope.customImportMappingForm[attr.formKey].$setValidity('missingAsOfDate', true);
                    }
                }
            }

            // 2. As Of Date selected without corresponding tracked attribute
            for (const asOfDate of asOfDateAttributes) {
                if (!trackedAttrIdSet.has(asOfDate.id)) {
                    isValid = false;
                    errorMessages.push(
                        `As Of Date for tracked Equity Holder Attribute "${asOfDate.name}" is selected but the attribute itself is missing.`
                    );
                    if (this.$scope.customImportMappingForm[asOfDate.formKey]) {
                        this.$scope.customImportMappingForm[asOfDate.formKey].$setValidity('missingAttribute', false);
                    }
                } else {
                    if (this.$scope.customImportMappingForm[asOfDate.formKey]) {
                        this.$scope.customImportMappingForm[asOfDate.formKey].$setValidity('missingAttribute', true);
                    }
                }
            }
            if (!isValid || !this.$scope.customImportMappingForm.$valid) {
                errorMessages.push('There are fields missing or invalid required for save. See the field(s) indicated below.');
                this.$scope.$broadcast("customImportMappingFormValidation", true);
            } else {
                // Validate Layout name is unique
                if (this.existingFileTypes.find(x => x.name === this.layoutName)) {
                    errorMessages.push('Layout with same name already exists');
                }

                // Validate max-length for File Name Template
                if (this.fileNameTemplate && this.fileNameTemplate.length>100) {
                    errorMessages.push('File name template is too long. Maximum allowed length is 100 characters');
                }
                // Validate File Name Template Format
                if (this.fileNameTemplate && !this.validateFileNameTemplate()) {
                        errorMessages.push('File Name Template must include a name with an extension');
                  }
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
            // Validate EquityHolderAttributeAsofDate
            const equityHolderAttributesAsOfDate = this.tableRows.filter(
                x => x.selectedEquityHolderAttributeAsOfDateMappingField && x.selectedEquityHolderAttributeAsOfDateMappingField.isTracked
            );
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
                errorMessages.push(`Missing date format for mapping fields: ${missingFormatDateFields.map(x => x.fieldName).join(', ')}`);         

            // Validate Required Fields
            const requiredColumns = this.mappingFields.filter(x => x.requirementType === RequirementType.Key || x.requirementType === RequirementType.NotNull);

            const missingCustomImportLayoutColumns: MappingField[] = [];

            const keyMappingFields = requiredColumns.filter(x => x.requirementType === RequirementType.Key);
            const missingKeyMappingFields = keyMappingFields.filter(x => !this.tableRows.some(y => y.selectedMappingField && y.selectedMappingField.id === x.id));
            missingCustomImportLayoutColumns.push(...missingKeyMappingFields);

            if (this.selectedOperationType === CustomImportOperation.Insert) {
                const notNullMappingFields = requiredColumns.filter(x => x.requirementType === RequirementType.NotNull);
                const missingNotNullMappingFields = notNullMappingFields.filter(x => !this.tableRows.some(y => y.selectedMappingField && y.selectedMappingField.id === x.id));
                missingCustomImportLayoutColumns.push(...missingNotNullMappingFields);
            }

            if (missingCustomImportLayoutColumns.length) {
                errorMessages.push(`Missing required mapping fields: ${missingCustomImportLayoutColumns.map(x => x.fieldName).join(', ')}`);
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

        private buildLayout(action: Action = null): CustomImportLayout {
            return {
                fileTypeId: this.fileType.id,
                layoutName: this.layoutName,
                ignoredLines: this.ignoredLines,
                connectorFileDataTypeId: this.fileType.connectorFileDataTypeId,
                connectorFileId: this.fileType.connectorFileId,
                operationType: this.selectedOperationType,
                fileNameTemplate: this.fileNameTemplate,
                layoutColumns: this.tableRows.filter(x => x.selectedMappingField).map((x, index) => {
                    return {
                        columnId: x.selectedMappingField.id,
                        columnOrder: index + 1,
                        title: x.fieldName,
                        updateWithNull: x.updateWithNull,
                        isEquityHolderAttribute: x.selectedMappingField.isEquityHolderAttribute,
                        equityHolderAttributeId: x.selectedEquityHolderAttributeMappingField?.id,
                        isGrantAttribute: x.selectedMappingField.isGrantAttribute,
                        grantAttributeId: x.selectedGrantAttributeMappingField?.id,
                        isEquityHolderAttributeAsOfDate: x.selectedMappingField.isEquityHolderAttributeAsOfDate,
                        equityHolderAttributeIdAsOfDate: x.selectedEquityHolderAttributeAsOfDateMappingField?.id,
                        format: x.format
                    };
                }),
                actionType: action === null ? this.action : action,
            } as CustomImportLayout;
        }

        private getCustomImportOperations(): CustomImportOperationType[] {
            const operations: CustomImportOperationType[] = [];
            const { configs } = this.fileType;

            const defaultImportOperation: CustomImportOperationType = {
                name: '',
                value: null,
            };
            operations.push(defaultImportOperation);

            const insertImportTypeConfig = configs.find(c => c.configCode === FileTypeConfigCode.InsertImportType);
            const isInsertImportTypeEnabled = insertImportTypeConfig && insertImportTypeConfig.enabled;
            if (isInsertImportTypeEnabled) {
                operations.push({
                    name: "Insert",
                    value: CustomImportOperation.Insert,
                });
            }

            const updateImportTypeConfig = configs.find(c => c.configCode === FileTypeConfigCode.UpdateImportType);
            const isUpdateImportTypeConfigEnabled = updateImportTypeConfig && updateImportTypeConfig.enabled;
            if (isUpdateImportTypeConfigEnabled) {
                operations.push({
                    name: "Update",
                    value: CustomImportOperation.Update,
                });
            }

            const insertAndUpdateImportTypeConfig = configs.find(c => c.configCode === FileTypeConfigCode.InsertAndUpdateImportType);
            const isinsertAndUpdateImportTypeEnabled = insertAndUpdateImportTypeConfig && insertAndUpdateImportTypeConfig.enabled;
            if (isinsertAndUpdateImportTypeEnabled) {
                operations.push({
                    name: "Insert and Update",
                    value: CustomImportOperation.InsertAndUpdate,
                });
            }

            return operations;
        }

        private validateFileNameTemplate(): boolean {
            const regex = /^[^\\\/:*?"<>|]+\.[^\\\/:*?"<>|]+$/;
            const templateWithoutPlaceholders = this.fileNameTemplate.replace(/%[^%]+%/g, 'placeholder');
            return regex.test(templateWithoutPlaceholders);
        }

        //#endregion

    }
    (function () {
        angular.module('settings.util')
            .controller('settingsUtilitiesCustomImportMappingController', SettingsUtilitiesCustomImportMappingController);
    })();
}