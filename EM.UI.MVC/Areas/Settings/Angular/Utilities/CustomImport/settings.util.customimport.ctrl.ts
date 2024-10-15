namespace settings.utilities {
    class SettingsUtilitiesCustomImportController implements ng.IController {

        isModifyLayoutChecked: boolean = false;
        isNewLayout: boolean = false;
        selectedAction?: Action = null;
        ActionType = Action;

        defaultFileType: FileType = {
            id: -1,
            type: '',
            fileName: '',
        };
        fileTypes = <FileType[]>[];
        newFileTypes = <FileType[]>[];
        savedFileTypes = <FileType[]>[];
        selectedFileType?: FileType = null;

        fileExtension: string = '';
        isFileSelected: boolean = false;
        inputFileType?: InputFileType = null;
        excelFile?: Uint8Array = null;
        textFileFirstLine: string = '';
        fileName: string = '';

        public static readonly $inject = [
            'utilitiesMainSvc',
            '$state',
            '$scope',
            'uiAlertsService',
            'customImportGateway'
        ];

        constructor(
            private utilitiesMainService: utilities.MainUtilitiesService,
            private $state: ng.ui.IStateService,
            private $scope: ng.IScope,
            private uiAlertsService: uic.UiAlertsService,
            private customImportGateway: ISettingsUtilitiesCustomImportGateway,
        ) {
            this.init();
        }

        //#region Methods: Public

        public isNewLayoutChange(): void {
            this.selectedFileType = this.defaultFileType;
            this.fileTypes = this.isNewLayout ? this.newFileTypes : this.savedFileTypes;
        }

        public continue(): void {
            this.utilitiesMainService.isInitialized.intialized = false;

            setTimeout(() => {
                try {
                    if (!this.isFileSelected) {
                        this.uiAlertsService.addWarning('File is not selected.');
                        return;
                    }
                    if (!this.selectedFileType || !this.selectedFileType.type) {
                        this.uiAlertsService.addWarning('File type is not selected.');
                        return;
                    }
                    let fields = this.getFields();
                    if (!fields) {
                        return;
                    }
                    let params: StateParams = {
                        fileType: this.selectedFileType,
                        fields: fields,
                    };
                    switch (this.selectedFileType.type) {
                        case 'Demographic':
                            this.$state.go('CustomImport.Demographic', params);
                            break;
                        default:
                            this.uiAlertsService.addWarning(`Unknown file type: '${this.selectedFileType}'.`);
                            break;
                    }
                } catch (e) {
                    this.uiAlertsService.clearAlerts();
                    this.uiAlertsService.createErrorAlert(e);
                } finally {
                    this.utilitiesMainService.isInitialized.intialized = true;
                    this.$scope.$apply();
                }
            }, 0);
        }

        //#endregion

        //#region Methods: Private

        private async init(): Promise<void> {
            try {

                this.utilitiesMainService.isInitialized.intialized = false;
                let fileTypesResponse = (await this.customImportGateway.getFileTypes()).value;
                this.newFileTypes = [
                    this.defaultFileType,
                    ...fileTypesResponse,
                ];
                this.savedFileTypes = [
                    this.defaultFileType,
                ];
                this.fileTypes = this.savedFileTypes;
                this.selectedFileType = this.defaultFileType;

                angular.element(document).ready(() => {
                    const fileUpload = angular.element('#file-upload');
                    fileUpload.bind('change', ($event) => {
                        const file = ($event.target as HTMLInputElement).files[0];
                        this.fileName = file.name;
                        this.fileExtension = this.fileName.split('.').pop();
                        if (this.fileExtension === 'xlsx' ||
                            this.fileExtension === 'xls') {
                            this.inputFileType = InputFileType.Binary;
                            const reader = new FileReader();
                            reader.onload = (e) => {
                                const arrayBuffer = e.target.result as ArrayBuffer;
                                this.excelFile = new Uint8Array(arrayBuffer);
                                this.isFileSelected = true;
                                this.utilitiesMainService.isInitialized.intialized = true;
                                this.$scope.$apply();
                            }
                            reader.readAsArrayBuffer(file);
                        } else {
                            this.inputFileType = InputFileType.Text;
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
                                } else {
                                    offset += chunkSize;
                                    if (offset < file.size) {
                                        const blob = file.slice(offset, offset + chunkSize);
                                        reader.readAsText(blob);
                                    }
                                }

                                if (foundNewLine) {
                                    this.textFileFirstLine = this.preprocessFirstLine(firstLine);
                                    this.isFileSelected = true;
                                    this.utilitiesMainService.isInitialized.intialized = true;
                                    this.$scope.$apply();
                                }
                            };

                            const blob = file.slice(offset, offset + chunkSize);
                            reader.readAsText(blob);
                        }
                    });
                });
            } catch (e) {
                this.uiAlertsService.clearAlerts();
                this.uiAlertsService.createErrorAlert(e);
            } finally {
                this.utilitiesMainService.isInitialized.intialized = true;
                //this.$scope.$apply();
            }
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
                    this.uiAlertsService.addWarning(`Unknown input file type: '${this.inputFileType}'.`);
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
                this.uiAlertsService.addWarning('First row is empty.');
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
                    this.uiAlertsService.addWarning(`Unsupported input file extension: '${this.fileExtension}'.`);
                    break;
            }

            return fields;
        }

        private preprocessFirstLine(firstLine: string): string {
            firstLine = firstLine.replace(/\"([\w\d\n]*?)\"/g, '$1');
            return firstLine;
        }

        //#endregion

    }
    (function () {
        angular.module('settings.util')
            .controller('SettingsUtilitiesCustomImportController', SettingsUtilitiesCustomImportController);
    })();
}