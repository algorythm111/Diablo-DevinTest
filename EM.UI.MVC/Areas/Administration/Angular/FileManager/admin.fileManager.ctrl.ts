namespace admin.fileManager {
    (() => {

        class AdminFileManagerController {

            static $inject = [
                "$location",
                "admin.fileManager.fileManagerService",
                "downloadFileSvc"
            ];

            constructor(
                private readonly $location: ng.ILocationService,
                private readonly fileManagerSvc: FileManagerService,
                private readonly downloadFileSvc: util.interfaces.IDownloadService,
            ) {

                const protocol = this.$location.protocol();
                const host = this.$location.host();
                const hostUrl = protocol + "://" + host + "/EM/api/filemanager/";

                // initialize File Manager component
                const filemanagerInstance = new ej.filemanager.FileManager({
                    ajaxSettings: {
                        url: hostUrl + 'FileOperations',
                        uploadUrl: hostUrl + 'Upload',
                        downloadUrl: hostUrl + 'Download'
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
        }

        angular.module("admin.fileManager").controller("adminFileManagerController", AdminFileManagerController);

    })();
}