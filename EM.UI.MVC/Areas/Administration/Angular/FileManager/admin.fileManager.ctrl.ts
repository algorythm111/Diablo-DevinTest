namespace admin.fileManager {
    (() => {

        class AdminFileManagerController {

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
                const filemanagerInstance = new ej.filemanager.FileManager({
                    ajaxSettings: {
                        url: this.hostUrl + 'FileOperations',
                        uploadUrl: this.hostUrl + 'Upload',
                        downloadUrl: this.hostUrl + 'Download'
                    },
                    uploadSettings: { minFilesize: 0, maxFileSize: 1e+8 },
                    view: 'Details',
                    showThumbnail: false,
                    beforeSend: (args) => {
                        args.ajaxSettings.beforeSend = (args) => {
                            args.httpRequest.setRequestHeader('Authorization', this.authTokenHandler());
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
                                        vm.openUploadConfirmationModal(filemanagerInstance);
                                    }
                                    else {
                                        filemanagerInstance.uploadFiles();
                                    }
                                });
                            }
                            else if (!vm.$localStorage["hideUploadFileWarning"]) {
                                vm.openUploadConfirmationModal(filemanagerInstance);
                            }
                            else {
                                filemanagerInstance.uploadFiles();
                            }
                        }
                    },
                    cssClass: 'isw-filemanager',
                    height: '500px'
                });

                // render initialized File Manager
                filemanagerInstance.appendTo('#filemanager');
            }

            private authTokenHandler(): string {
                return this.fileManagerSvc.getAuthToken();
            }

            private downloadHanlder(beforeDownloadEventArgs) {
                this.fileManagerSvc.download(beforeDownloadEventArgs.data)
                    .then(d => this.downloadFileSvc.downloadFile(d.data, d.headers["content-disposition"].split("=").splice(-1)[0], d.headers["content-type"]));
            }

            private openUploadConfirmationModal(filemanagerInstance) {
                this.$uibModal.open({
                    templateUrl: this.confirmUploadModal,
                    controller: 'uploadFileConfirmation',
                    controllerAs: 'ctrl',
                    size: 'sm',
                    resolve:
                    {
                    }
                }).result.then(() => {
                    filemanagerInstance.uploadFiles();
                });
            }
        }

        angular.module("admin.fileManager").controller("adminFileManagerController", AdminFileManagerController);

    })();
}