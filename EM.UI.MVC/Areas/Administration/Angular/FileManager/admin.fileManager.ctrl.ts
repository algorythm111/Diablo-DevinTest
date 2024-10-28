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
                    created: (args) => {
                        window.addEventListener("resize", this.resizeHandler);
                        vm.filemanagerInstance.uploadObj.removing = function (args) {
                            if (args.event != null) {
                                args.cancel = true;
                                vm.filemanagerInstance.deleteFiles([args.filesData[0].name]);
                                vm.filemanagerInstance.uploadObj.remove(args.filesData[0]);
                            } else {
                                args.customFormData = [
                                    { path: vm.filemanagerInstance.path },
                                    { size: args.filesData.size },
                                    { action: 'file removed' },
                                    { data: null },
                                    { filename: args.filesData.name },
                                ];
                                if (vm.filemanagerInstance.uploadObj.fileList.length == 1) {
                                    vm.filemanagerInstance.uploadDialogObj.hide();
                                }
                            }
                        }
                        vm.filemanagerInstance.beforePopupClose = function (args) {
                            alert("RE4");
                        }
                    },
                    fileLoad: (args) => {
                        //if (args.element.classList.length == 1) {

                            //var fileName = args.element.children[2].innerText;

                          //  var deleteIcon = $('*[data-file-name="' + fileName + '"]')[0].children[1];

                            //$(deleteIcon).off('click');
                            //$(deleteIcon).on('click', function () {
                              //  vm.filemanagerInstance.delete(fileName);
                                //var arr = [];
                                //arr.push(fileName);
                                //vm.filemanagerInstance.deleteFiles(arr);
                                //$('*[data-file-name="' + fileName + '"]')[0].remove();
                            //});
                       // }
                    },
                    destroyed: (args) => {
                        window.clearTimeout(this.resizeTimeout);
                        window.removeEventListener("resize", this.resizeHandler);
                    },
                    beforeDelete: (args) => {
                        args.ajaxSettings.beforeSend = (args) => {
                            args.httpRequest.setRequestHeader('csrf-token', this.authTokenHandler());
                        };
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
                    toolbarClick: (args) => {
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