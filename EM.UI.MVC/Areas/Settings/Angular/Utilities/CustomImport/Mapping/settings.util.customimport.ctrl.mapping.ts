namespace settings.utilities {
    interface ICustomImportMappingScope extends ng.IScope {
        customImportMappingForm: ng.IFormController,
    }

    class SettingsUtilitiesCustomImportMappingController implements ng.IController {

        fileType: FileType;
        fields: string[];
        mappingFields: MappingField[];
        equityHolderAttributeMappingField: EquityHolderAttributeMappingField[] = [];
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

        public maxHeight: number = 629; // initial maxHeight value for 1080p as default

        private validationContext = {
            customImportMappingForm: true,
            isValid: () => this.validationContext.customImportMappingForm,
        };

        public static readonly $inject = [
            '$stateParams',
            'utilitiesMainSvc',
            '$state',
            '$scope',
            'customImportGateway',
            'equityHolderAttributeSvc',
            'uiAlertsService',
            "validationService",
        ];

        public readonly dateFormats = [
            'M/d/yyyy',
            'M/d/yyyy h:mm:ss tt',
            'yyyyMMdd',
            'MMM dd yyyy h:mm:ss tt',
            'MMM dd yyyy h:mm:sstt'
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

            this.calculateMaxHeight();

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
            angular.element(window).on('resize', this.calculateMaxHeight);

            this.$scope.$on('$destroy', () => {
                angular.element(window).off('resize', this.calculateMaxHeight);
            });

            // validation
            this.$scope.$watch(() => this.$scope.customImportMappingForm.$valid, (value) => {
                if (angular.isDefined(value)) {
                    this.validationContext.customImportMappingForm = value;
                }
            });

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

                    this.mappingFields = this.sortMappingFields(getMappingFieldsResponse.value);
                    this.equityHolderAttributeMappingField = equityHolderAttributes.data.sort((a, b) => a.name.localeCompare(b.name)); // Needed to override default sort by DisplayOrder to aphabeticall order only for CustomImports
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

            // Validate mapping fields are unique
            const populatedMappingFields = this.tableRows.filter(x => !!x.selectedMappingField && typeof (x.selectedMappingField) === 'object' && !x.selectedMappingField.isEquityHolderAttribute);
            var mappingFieldSet = new Set(populatedMappingFields.map(x => x.selectedMappingField.id));
            if (mappingFieldSet.size !== populatedMappingFields.length) {
                errorMessages.push('Mapping fields must be unique');
            }

            // Validate mapping fields are one of the available values
            let hasAnyInvalidField = false;
            this.tableRows.forEach((row, index) => {
                const hasMappingFieldError =
                    !!row.selectedMappingField
                    && (typeof (row.selectedMappingField) !== 'object'
                        || !this.mappingFields.some(x => x.id === row.selectedMappingField.id));

                // Check if the form is dirty and set validity accordingly
                if (hasMappingFieldError) {
                    hasAnyInvalidField = true;
                    this.$scope.customImportMappingForm[`field-map-${index}`].$setValidity('invalidFormat', false);
                } else {
                    this.$scope.customImportMappingForm[`field-map-${index}`].$setValidity('invalidFormat', true);
                }

                if (row.selectedMappingField && row.selectedMappingField.isEquityHolderAttribute) {
                    const hasEquityHolderAttributeMappingFieldError =
                        !!row.selectedMappingField
                        && (typeof (row.selectedEquityHolderAttributeMappingField) !== 'object'
                            || !this.equityHolderAttributeMappingField.some(x => x.id === row.selectedEquityHolderAttributeMappingField.id));

                    // Check if the form is dirty and set validity accordingly
                    if (hasEquityHolderAttributeMappingFieldError) {
                        hasAnyInvalidField = true;
                        this.$scope.customImportMappingForm[`participant-attribute-field-map-${index}`].$setValidity('invalidFormat', false);
                    } else {
                        this.$scope.customImportMappingForm[`participant-attribute-field-map-${index}`].$setValidity('invalidFormat', true);
                    }
                }

                if (row.selectedMappingField && row.selectedMappingField.type === 'D') {
                    const hasAdditionalFieldMapError =
                        !!row.selectedMappingField
                        && !this.dateFormats.some(x => x === row.format);

                    // Check if the form is dirty and set validity accordingly
                    if (hasAdditionalFieldMapError) {
                        hasAnyInvalidField = true;
                        this.$scope.customImportMappingForm[`additional-field-map-${index}`].$setValidity('invalidFormat', false);
                    } else {
                        this.$scope.customImportMappingForm[`additional-field-map-${index}`].$setValidity('invalidFormat', true);
                    }
                }
            });

            if (!this.validationContext.isValid()) {
                errorMessages.push('There are fields missing or invalid required for save. See the field(s) indicated below.');
                this.$scope.$broadcast("customImportMappingFormValidation", true);
            } else {
                // Validate Layout name is unique
                if (this.existingFileTypes.find(x => x.name === this.layoutName)) {
                    errorMessages.push('Layout with same name already exists');
                }

                // Validate File Name Template Format
                if (!this.validateFileNameTemplate()) {
                    errorMessages.push('File Name Template must include a name and an extension');
                }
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

        private calculateMaxHeight = () => {
            setTimeout(async () => {
                const windowHeight = window.innerHeight - 1;
                const navbarHeight = (document.querySelector('nav.navbar') as any).offsetHeight + 1;
                const staticHeaderViewContainerTopMargin = 150; // .static-header-view-container { margin-top: 150px; }
                const margins = 30; // current page 15px top + 15px bottom margins
                this.maxHeight = windowHeight - navbarHeight - staticHeaderViewContainerTopMargin - margins;
                await this.$scope.$applyAsync();
            }, 0);
        }

        //#endregion

    }
    (function () {
        angular.module('settings.util')
            .controller('settingsUtilitiesCustomImportMappingController', SettingsUtilitiesCustomImportMappingController);
    })();
}