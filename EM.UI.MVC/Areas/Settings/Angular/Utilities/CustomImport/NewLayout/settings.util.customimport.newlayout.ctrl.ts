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
            configs: []
        };
        fileTypes = <FileType[]>[];
        newFileTypes = <FileType[]>[];
        selectedFileType?: FileType = null;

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

            setTimeout(async () => {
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
                        fileType: this.selectedFileType,
                        fields: fields,
                        file: file,
                        action: this.selectedAction,
                        fileName: this.fileName
                    };

                    this.$uibModalInstance.close(params);
                } catch (e) {
                    this.modalAlertService.createErrorAlert(e);
                } finally {
                    this.isLoading = false;
                    await this.$scope.$applyAsync();
                }
            }, 0);
        }

        public cancel(): void {
            this.$uibModalInstance.dismiss();
        }

        public fileTypeChange(): void {
            this.selectedAction = null;
            const { configs } = this.selectedFileType;
            const validateForErrorsOnlyConfig = configs.find(c => c.configCode === FileTypeConfigCode.ValidateForErrorsOnlyAction);
            this.isValidateForErrorsOnlyDisabled = !validateForErrorsOnlyConfig || !validateForErrorsOnlyConfig.enabled;
            const importIfNoErrorsConfig = configs.find(c => c.configCode === FileTypeConfigCode.ImportIfNoErrorsAction);
            this.isImportIfNoErrorsDisabled = !importIfNoErrorsConfig || !importIfNoErrorsConfig.enabled;
            const importSkippingErrorsConfig = configs.find(c => c.configCode === FileTypeConfigCode.ImportSkippingErrorsAction);
            this.isImportSkippingErrorDisabled = !importSkippingErrorsConfig || !importSkippingErrorsConfig.enabled;
        }

        //#endregion

        //#region Methods: Private

        private async init(): Promise<void> {
            try {
                this.isLoading = true;
                let fileTypesResponse = (await this.customImportGateway.getFileTypes()).value;
                this.newFileTypes = [
                    this.defaultFileType,
                    ...fileTypesResponse,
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
                const file = ($event.target as HTMLInputElement).files[0];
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
                        // If no new line and file hasn't been fully read yet, continue reading chunks
                        if (!foundNewLine && offset < file.size) {
                            offset += chunkSize;
                            const blob = file.slice(offset, offset + chunkSize);
                            reader.readAsText(blob);
                        }
                        // If we have a new line or reached the end of the file, resolve
                        if (foundNewLine || offset >= file.size) {
                            if (!foundNewLine && firstLine.length > 0) {
                                // If no new line is found, process the entire first line
                                this.textFileFirstLine = this.preprocessFirstLine(firstLine);
                                resolve();
                            } else if (foundNewLine) {
                                this.textFileFirstLine = this.preprocessFirstLine(firstLine);
                                resolve();
                            }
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
