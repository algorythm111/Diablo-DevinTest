namespace settings.utilities {
    class SettingsUtilitiesCustomImportNewLayoutController implements ng.IController {
        selectedAction?: Action = null;
        isValidateForErrorsOnlyDisabled: boolean = true;
        isImportIfNoErrorsDisabled: boolean = true;
        isImportSkippingErrorDisabled: boolean = true;
        ActionType = Action;

        defaultFileType: FileType = {
            id: -1,
            type: '',
            fileName: '',
            connectorFileDataTypeId: -1,
            connectorFileId: -1,
            configs: [],
            categoryId: null,
            categoryDisplayName: ''
        };
        fileTypes = <FileType[]>[];
        newFileTypes = <FileType[]>[];
        totalSubCategoryFileTypes = <FileType[]>[];
        subCategoryFileTypes = <FileType[]>[];
        selectedFileType?: FileType = null;
        selectedSubCategoryFileType?: FileType = null;

        fileExtension: string = '';
        isFileSelected: boolean = false;
        inputFileType?: InputFileType = null;
        excelFile?: Uint8Array = null;
        textFileFirstLine: string = '';
        fileName: string = '';
        textFile?: Uint8Array = null;
        isLoading: boolean = false;

        public static readonly $inject = [
            '$uibModalInstance',
            '$scope',
            'customImportGateway',
            'modalAlertService',
        ];

        constructor(
            private readonly $uibModalInstance: ng.ui.bootstrap.IModalInstanceService,
            private readonly $scope: ng.IScope,
            private readonly customImportGateway: ISettingsUtilitiesCustomImportGateway,
            private readonly modalAlertService: any,
        ) {
            this.init();
        }

        //#region Methods: Public

        public continue(): void {
            this.modalAlertService.clearAlerts();
            this.isLoading = true;
            
            try {
                const validationResult = this.validateCreateNewLayoutForm();
                if (!validationResult.isValid) {
                    this.modalAlertService.createWarningAlerts(validationResult.errorMessages);
                    return;
                }
                    
                let fields = this.getFields();
                if (!fields) {
                    return;
                }

                const file = this.inputFileType === InputFileType.Binary ? this.excelFile : this.textFile;

                let params: StateParams = {
                    fileType: this.selectedSubCategoryFileType ?? this.selectedFileType,
                    fields: fields,
                    file: file,
                    action: this.selectedAction,
                    fileName: this.fileName
                };

                this.isLoading = false;
                this.$scope.$applyAsync();
                this.$uibModalInstance.close(params);
            } catch (e) {
                this.modalAlertService.createErrorAlert(e);
                this.isLoading = false;
                this.$scope.$applyAsync();
            }            
        }

        public cancel(): void {
            this.$uibModalInstance.dismiss();
        }

        public fileTypeChange(): void {
            this.selectedSubCategoryFileType = null;
            this.selectedAction = null;
            const { configs } = this.selectedFileType;
            this.subCategoryFileTypes = this.totalSubCategoryFileTypes.filter(rec => rec.categoryId === this.selectedFileType.categoryId);

            if (this.subCategoryFileTypes.length === 0) {
                this.updateConfigs(this.selectedFileType);
            }

            //const validateForErrorsOnlyConfig = configs.find(c => c.configCode === FileTypeConfigCode.ValidateForErrorsOnlyAction);
            //this.isValidateForErrorsOnlyDisabled = !validateForErrorsOnlyConfig || !validateForErrorsOnlyConfig.enabled;
            //const importIfNoErrorsConfig = configs.find(c => c.configCode === FileTypeConfigCode.ImportIfNoErrorsAction);
            //this.isImportIfNoErrorsDisabled = !importIfNoErrorsConfig || !importIfNoErrorsConfig.enabled;
            //const importSkippingErrorsConfig = configs.find(c => c.configCode === FileTypeConfigCode.ImportSkippingErrorsAction);
            //this.isImportSkippingErrorDisabled = !importSkippingErrorsConfig || !importSkippingErrorsConfig.enabled;
        }

        updateConfigs(selectedFileType: FileType) {
            const { configs } = selectedFileType;
            //this.subCategoryFileTypes = this.totalSubCategoryFileTypes.filter(rec => rec.categoryId === this.selectedFileType.categoryId);
            const validateForErrorsOnlyConfig = configs.find(c => c.configCode === FileTypeConfigCode.ValidateForErrorsOnlyAction);
            this.isValidateForErrorsOnlyDisabled = !validateForErrorsOnlyConfig || !validateForErrorsOnlyConfig.enabled;
            const importIfNoErrorsConfig = configs.find(c => c.configCode === FileTypeConfigCode.ImportIfNoErrorsAction);
            this.isImportIfNoErrorsDisabled = !importIfNoErrorsConfig || !importIfNoErrorsConfig.enabled;
            const importSkippingErrorsConfig = configs.find(c => c.configCode === FileTypeConfigCode.ImportSkippingErrorsAction);
            this.isImportSkippingErrorDisabled = !importSkippingErrorsConfig || !importSkippingErrorsConfig.enabled;
        }

        categoryFileTypeChange() {
            this.updateConfigs(this.selectedSubCategoryFileType);
        }

        //#endregion

        //#region Methods: Private

        private async init(): Promise<void> {
            try {
                this.modalAlertService.clearAlerts();
                this.isLoading = true;
                let fileTypesResponse = (await this.customImportGateway.getFileTypes()).value;
                const nonGroupedFileTypes = fileTypesResponse.filter(rec => !rec.categoryId);
                this.totalSubCategoryFileTypes = fileTypesResponse.filter(rec => rec.categoryId);


                var uniqueCategories = new Set(this.totalSubCategoryFileTypes.map(rec => rec.categoryId));
                uniqueCategories.forEach((categoryId) => {
                    let firstFileType = this.totalSubCategoryFileTypes.find(rec => rec.categoryId === categoryId);

                    nonGroupedFileTypes.push({
                        id: -1,
                        type: firstFileType.categoryDisplayName,
                        fileName: firstFileType.categoryDisplayName,
                        connectorFileDataTypeId: -1,
                        connectorFileId: -1,
                        configs: [],
                        categoryId: firstFileType.categoryId,
                        categoryDisplayName: ''
                    });
                });
               

                this.newFileTypes = [
                    this.defaultFileType,
                    ...nonGroupedFileTypes,
                ];
                this.fileTypes = this.newFileTypes;
                this.selectedFileType = this.defaultFileType;
                angular.element(document).ready(() => {
                    const fileUpload = angular.element('#file-upload');
                    fileUpload.bind('change', this.onFileChange);
                });
            } catch (e) {
                this.modalAlertService.createErrorAlert(e);
            } finally {
                this.isLoading = false;
                await this.$scope.$applyAsync();
            }
        }

        private onFileChange = async ($event) => {
            try {
                this.isLoading = true;
                this.$scope.$apply();
                const fileInput = $event.target as HTMLInputElement;
                const file = fileInput.files && fileInput.files[0];

                if (!file) {
                    this.isLoading = false;
                    return;
                }
                this.fileName = file.name;
                this.fileExtension = this.fileName.split('.').pop();
                if (this.fileExtension === 'xlsx' ||
                    this.fileExtension === 'xls') {
                    this.inputFileType = InputFileType.Binary;
                    await this.readExcelFile(file);
                } else {
                    this.inputFileType = InputFileType.Text;
                    await this.readFirstLine(file);
                    await this.readTextFile(file);
                }
                this.isFileSelected = true;
            } catch (e) {
                this.modalAlertService.createErrorAlert(e);                
            } finally {
                this.isLoading = false;
                await this.$scope.$applyAsync();
            }
        }

        private readExcelFile(file: File): Promise<void> {
            return new Promise((resolve, reject) => {
                try {

                    const reader = new FileReader();
                    reader.onload = (e) => {
                        const arrayBuffer = e.target.result as ArrayBuffer;
                        this.excelFile = new Uint8Array(arrayBuffer);
                        resolve();
                    };
                    reader.readAsArrayBuffer(file);
                } catch (e) {
                    reject(e);
                }
            });
        }

        private readFirstLine(file: File): Promise<void> {
            return new Promise((resolve, reject) => {
                try {
                    let firstLine = '';
                    const reader = new FileReader();
                    const chunkSize = 2048; // Read in chunks of 2KB
                    let offset = 0;
                    let foundNewLine = false;
                    reader.onload = (e: ProgressEvent<FileReader>) => {
                        const text = e.target.result as string;
                        firstLine += text;                                              
                        const newLineIndex = firstLine.indexOf('\r\n');
                        if (newLineIndex !== -1) {
                            firstLine = firstLine.slice(0, newLineIndex);
                            foundNewLine = true;
                        }
                        if (foundNewLine || offset >= file.size) {
                            this.textFileFirstLine = this.preprocessFirstLine(firstLine);
                            resolve();
                        } else {                            
                            offset += chunkSize;
                            const blob = file.slice(offset, offset + chunkSize);
                            reader.readAsText(blob);
                        }
                    };

                     const blob = file.slice(offset, offset + chunkSize);
                    reader.readAsText(blob);
                } catch (e) {
                    reject(e);
                }
            });
        }

        private readTextFile(file: File): Promise<void> {
            return new Promise((resolve, reject) => {
                try {
                    const reader = new FileReader();
                    reader.onload = (e) => {
                        const arrayBuffer = e.target.result as ArrayBuffer;
                        this.textFile = new Uint8Array(arrayBuffer);
                        resolve();
                    }
                    reader.readAsArrayBuffer(file);
                } catch (e) {
                    reject(e);
                }
            });
        }

        private getFields(): string[] {
            let fields: string[] = [];
            switch (this.inputFileType) {
                case InputFileType.Binary:
                    fields = this.getFieldsFromBinaryFile();
                    break;
                case InputFileType.Text:
                    fields = this.getFieldsFromTextFile();
                    break;
                default:
                    this.modalAlertService.createWarningAlerts([`Unknown input file type: '${this.inputFileType}'.`]);
                    break;
            }

            return fields;
        }

        private getFieldsFromBinaryFile(): string[] {
            let workbook = window.XLSX.read(this.excelFile, {
                type: 'array',
                sheetRows: 1,
            });
            let sheetData = window.XLSX.utils.sheet_to_json(workbook.Sheets[workbook.SheetNames[0]], {
                header: 1,
            });
            if (sheetData.length < 1) {
                this.modalAlertService.createWarningAlerts(['First row is empty.']);
                return [];
            }
            return sheetData[0];
        }

        private getFieldsFromTextFile(): string[] {
            let fields: string[] = [];
            switch (this.fileExtension) {
                case 'csv':
                    fields = this.textFileFirstLine.split(',');
                    break;
                case 'psv':
                    fields = this.textFileFirstLine.split('|');
                    break;
                case 'txt':
                    fields = this.textFileFirstLine.split('\t');
                    break;
                default:
                    this.modalAlertService.createWarningAlerts([`Unsupported input file extension: '${this.fileExtension}'.`]);
                    break;
            }

            return fields;
        }

        private preprocessFirstLine(firstLine: string): string {
            firstLine = firstLine.replace(/\"([\w\d\n]*?)\"/g, '$1');
            return firstLine;
        }

        private validateCreateNewLayoutForm(): ValidateResult {
            const errorMessages: string[] = [];

            if (!this.selectedFileType || !this.selectedFileType.type) {
                errorMessages.push('File type is not selected');
            }
            if (!this.selectedAction) {
                errorMessages.push('Action is not selected');
            }
            if (!this.isFileSelected) {
                errorMessages.push('File is not selected');
            }

            return {
                errorMessages,
                isValid: errorMessages.length === 0
            };
        }

        //#endregion

    }
    (function () {
        angular.module('settings.util')
            .controller('SettingsUtilitiesCustomImportNewLayoutController', SettingsUtilitiesCustomImportNewLayoutController);
    })();
}
