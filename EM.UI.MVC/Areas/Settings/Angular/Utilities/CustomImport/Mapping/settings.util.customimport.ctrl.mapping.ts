namespace settings.utilities {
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
        selectedOperationType: CustomImportOperationType;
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
            '$confirm',
            'uiAlertsService'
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
            private $stateParams: StateParams,
            private utilitiesMainSvc: utilities.MainUtilitiesService,
            private $state: ng.ui.IStateService,
            private $scope: ng.IScope,
            private customImportGateway: ISettingsUtilitiesCustomImportGateway, 
            private equityHolderAttributeSvc: utilities.EquityHolderAttributeService,
            private $confirm: IConfirmFactory,
            private uiAlertsService: uic.UiAlertsService
        ) {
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
            this.selectedOperationType = this.customImportOperations[0];
            this.init();
        }

        //#region Methods: Public

        public async continue(): Promise<void> {
            try {
                this.utilitiesMainSvc.isInitialized.intialized = false;

                const validationResult = this.validateLayout();

                if (validationResult.isValid) {
                    const layout = this.buildLayout();

                    const saveLayoutResult = await this.customImportGateway.saveLayout(layout);

                    if (saveLayoutResult && saveLayoutResult.successful) {
                        const layoutId = saveLayoutResult.createdIds[0];
                        const connectorCompanyFileId = saveLayoutResult.createdIds[1];

                        const issuerImportResult = await this.customImportGateway.issuerImport({ layoutId: layoutId, fileContent: this.file, actionType: this.action, fileName: this.fileName, connectorCompanyFileId: connectorCompanyFileId });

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

        public async saveForLater(): Promise<void> {
            try {
                this.utilitiesMainSvc.isInitialized.intialized = false;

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

        public cancel($event): void {
            this.$confirm({ text: 'There are unsaved changes, continue?' }, { size: 'sm' })
                .then(() => {
                    this.$state.go("CustomImport", null, { reload: true });
                }, () => {
                    $event.preventDefault();
                });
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

            return [CustomImportOperation.InsertAndUpdate, CustomImportOperation.Update].includes(this.selectedOperationType.value) && !disableOverrideWithNullValueRequirementTypes.includes(selectedMappingField.requirementType);
        }
      
        //#endregion

        //#region Methods: Private

        private async init(): Promise<void> {
            setTimeout(async () => {
                try {
                    this.utilitiesMainSvc.isInitialized.intialized = false;
                    var fileTypesPromise = this.customImportGateway.getCustomImportLayouts();
                    fileTypesPromise.then((result) => {
                        this.existingFileTypes = result.value;
                    });
                    let getMappingFieldsResponse = await this.customImportGateway.getMappingFields(this.fileType.id);
                    let equityHolderAttributes = await this.equityHolderAttributeSvc.getEquityHolderAttributes();

                    this.mappingFields = getMappingFieldsResponse.value;
                    this.equityHolderAttributeMappingField = equityHolderAttributes.data.sort((a, b) => a.name.localeCompare(b.name)); // Needed to override default sort by DisplayOrder to aphabeticall order only for CustomImports
                } catch (e) {
                    this.uiAlertsService.createErrorAlert(e);
                } finally {
                    this.utilitiesMainSvc.isInitialized.intialized = true;
                    await this.$scope.$applyAsync();
                }
            }, 0);
        }

        private showAlerts(errors: string[]): void {
            errors.forEach(error => {
                this.uiAlertsService.createErrorAlert(error)
            });
        }

        private validateLayout(): ValidateResult {
            let errorMessages = [];

            // Validate Layout Name
            if (!this.layoutName) {
                errorMessages.push('Layout Name is empty');
            }

            // Validate Import Type selected
            if (!this.selectedOperationType.value) {
                errorMessages.push('Import Type is not selected');
            }

            // Validate Layout name is unique
            if (this.layoutName && this.existingFileTypes.find(x => x.name === this.layoutName)) {
                errorMessages.push('Layout with same name already exists');
            }

            // Validate File Name Template
            if (!this.fileNameTemplate || !this.validateFileNameTemplate()) {
                errorMessages.push('File Name Template must include a name and an extension');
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
                errorMessages.push(`Missing date format for mapping fields: ${missingFormatDateFields.map(x => x.fieldName).join(', ')}`);         

            // Validate Required Fields
            const requiredColumns = this.mappingFields.filter(x => x.requirementType === RequirementType.Key || x.requirementType === RequirementType.NotNull);

            const missingCustomImportLayoutColumns: MappingField[] = [];

            const keyMappingFields = requiredColumns.filter(x => x.requirementType === RequirementType.Key);
            const missingKeyMappingFields = keyMappingFields.filter(x => !this.tableRows.some(y => y.selectedMappingField && y.selectedMappingField.id === x.id));
            missingCustomImportLayoutColumns.push(...missingKeyMappingFields);

            if (this.selectedOperationType.value === CustomImportOperation.Insert) {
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

        private buildLayout(): CustomImportLayout {
            return {
                fileTypeId: this.fileType.id,
                layoutName: this.layoutName,
                ignoredLines: this.ignoredLines,
                connectorFileDataTypeId: this.fileType.connectorFileDataTypeId,
                connectorFileId: this.fileType.connectorFileId,
                operationType: this.selectedOperationType.value,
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
                actionType: this.action
            } as CustomImportLayout;
        }

        private getCustomImportOperations(): CustomImportOperationType[] {
            const operations: CustomImportOperationType[] = [];
            const { configs } = this.fileType;

            const defaultImportOperation: CustomImportOperationType = {
                name: "",
                value: null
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