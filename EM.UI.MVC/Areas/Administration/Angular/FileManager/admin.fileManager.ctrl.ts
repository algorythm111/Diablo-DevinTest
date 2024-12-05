namespace admin.fileManager {
    (() => {

        class AdminFileManagerController {

            private filemanagerInstance: any;
            private resizeTimeout: number;

            static $inject = [
                "$location",
                "admin.fileManager.fileManagerService",
                "downloadFileSvc",
                "$uibModal",
                "$localStorage"
            ];

            protocol = this.$location.protocol();
            host = this.$location.host();
            hostUrl = this.protocol + "://" + this.host + "/EM/api/filemanager/";
            confirmUploadModal = this.protocol + "://" + this.host + "/em/Areas/Administration/Angular/FileManager/admin.fileManager.modal.uploadFileConfirmation.html";

            constructor(
                private readonly $location: ng.ILocationService,
                private readonly fileManagerSvc: FileManagerService,
                private readonly downloadFileSvc: util.interfaces.IDownloadService,
                private readonly $uibModal: ng.ui.bootstrap.IModalService,
                private readonly $localStorage: LocalStorageService
            ) {
                let vm = this;

                // initialize File Manager component
                this.filemanagerInstance = new ej.filemanager.FileManager({
                    ajaxSettings: {
                        url: this.hostUrl + 'FileOperations',
                        uploadUrl: this.hostUrl + 'Upload',
                        downloadUrl: this.hostUrl + 'Download'
                    },
                    uploadSettings: { minFilesize: 0, maxFileSize: 1e+8 },
                    view: 'Details',
                    showThumbnail: false,
                    detailsViewSettings: {
                        columns: [
                            { field: 'name', headerText: 'Name' },
                            {
                                field: 'dateModified',
                                headerText: 'Modified',
                                template: (data) => {
                                    const dateModified = new Date(data.dateModified);
                                    if (isNaN(dateModified.getTime())) {
                                        return "Invalid Date";
                                    }
                                    const options: Intl.DateTimeFormatOptions = { 
                                        year: 'numeric', 
                                        month: 'long', 
                                        day: 'numeric', 
                                        hour: '2-digit', 
                                        minute: '2-digit', 
                                        second: '2-digit' 
                                    };
                                    return dateModified.toLocaleString('en-US', options);
                                },
                                sortComparer: (a, b) => {
                                    const isFolderA = a.isFolder;
                                    const isFolderB = b.isFolder;

                                    if (isFolderA && !isFolderB) {
                                        return -1;
                                    } else if (!isFolderA && isFolderB) {
                                        return 1;
                                    } else {
                                        const dateA = new Date(a.dateModified);
                                        const dateB = new Date(b.dateModified);
                                        return dateA.getTime() - dateB.getTime();
                                    }
                                }
                            },
                            {
                                field: 'size',
                                headerText: 'Size',
                                template: (data) => {
                                    const size = data.size;
                                    if (size === 0) return "0 KB";
                                    const i = Math.floor(Math.log(size) / Math.log(1024));
                                    return (size / Math.pow(1024, i)).toFixed(2) + " " + ['Bytes', 'KB', 'MB', 'GB', 'TB'][i];
                                }
                            },
                        ]
                    },
                    created: (args) => {
                        window.addEventListener("resize", this.resizeHandler);
                        vm.filemanagerInstance.uploadObj.removing = function (args) {
                            if (args.event != null) {
                                args.cancel = true;
                                vm.filemanagerInstance.deleteFiles([args.filesData[0].name]);
                                if (document.getElementsByClassName('e-upload-files')[0].children.length == 1)
                                    vm.filemanagerInstance.uploadDialogObj.hide();
                                else {
                                    var fileToBeRemoved = vm.filemanagerInstance.uploadObj.fileList.find(f => f.getAttribute('data-file-name') == args.filesData[0].name);
                                    fileToBeRemoved.remove();
                                }
                            }
                        }
                    },
                    destroyed: (args) => {
                        window.clearTimeout(this.resizeTimeout);
                        window.removeEventListener("resize", this.resizeHandler);
                    },
                    beforeSend: (args) => {
                        args.ajaxSettings.beforeSend = (args) => {
                            args.httpRequest.setRequestHeader('csrf-token', this.authTokenHandler());
                        };
                    },
                    beforeDownload: (args) => {
                        args.cancel = true;
                        this.downloadHanlder(args);
                    },
                    toolbarClicktoolbarClick: (args) => {
                        if (args.item.text === "Upload") {
                            args.cancel = true;

                            if (vm.$localStorage["hideUploadFileWarning"] === undefined) {
                                vm.fileManagerSvc.checkForMultipleCompanyAccess().then(result => {
                                    vm.$localStorage["hideUploadFileWarning"] = !result.value;

                                    if (result.value) {
                                        vm.openUploadConfirmationModal();
                                    }
                                    else {
                                        vm.filemanagerInstance.uploadFiles();
                                    }
                                });
                            }
                            else if (!vm.$localStorage["hideUploadFileWarning"]) {
                                vm.openUploadConfirmationModal();
                            }
                            else {
                                vm.filemanagerInstance.uploadFiles();
                            }
                        }
                    },
                    cssClass: 'isw-filemanager',
                });
                this.resizeFileManagerComponent();

                // render initialized File Manager
                this.filemanagerInstance.appendTo('#filemanager');
            }

            private resizeFileManagerComponent = () => {
                if (!this.filemanagerInstance) return;
                this.filemanagerInstance.height = Math.max(250,
                    Math.max(document.documentElement.clientHeight || 0, window.innerHeight || 0) - 208);
            };

            private resizeHandler = (event) => {
                window.clearTimeout(this.resizeTimeout);
                this.resizeTimeout = window.setTimeout(this.resizeFileManagerComponent, 200);
            };

            private authTokenHandler(): string {
                return this.fileManagerSvc.getCsrfToken();
            }

            private downloadHanlder(beforeDownloadEventArgs) {
                this.fileManagerSvc.download(beforeDownloadEventArgs.data)
                    .then(d => this.downloadFileSvc.downloadFile(d.data, d.headers["content-disposition"].split("=").splice(-1)[0], d.headers["content-type"]));
            }

            private openUploadConfirmationModal() {
                this.$uibModal.open({
                    templateUrl: this.confirmUploadModal,
                    controller: 'uploadFileConfirmation',
                    controllerAs: 'ctrl',
                    size: 'sm',
                    resolve:
                    {
                    }
                }).result.then(() => {
                    this.filemanagerInstance.uploadFiles();
                });
            }
        }

        angular.module("admin.fileManager").controller("adminFileManagerController", AdminFileManagerController);

    })();
}