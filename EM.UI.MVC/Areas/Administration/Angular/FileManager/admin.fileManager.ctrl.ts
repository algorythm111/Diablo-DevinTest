(() => {

    class AdminFileManagerController {

        static $inject = [
            "$location",
            "gatewaySvc",
            "downloadFileSvc"
        ];

        constructor(
            private readonly $location: ng.ILocationService,
            private readonly gatewaySvc: GatewayService,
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
                view: 'Details',
                showThumbnail: false,
                beforeSend: (args) => {
                    args.ajaxSettings.beforeSend = (args) => {
                        const authHeader = this.gatewaySvc.defaultHeaderAuth();
                        args.httpRequest.setRequestHeader('Authorization', authHeader.Authorization);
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

        private downloadHanlder(beforeDownloadEventArgs) {
            const downloadRequest = this.gatewaySvc.createResourceWithParams("/EM/api/filemanager/Download", {}, false, false, true);
            const promise = downloadRequest.set(beforeDownloadEventArgs.data).$promise;
            promise.then((data) => {
                const headers = data.headers;
                const fileName = headers["content-disposition"].split("=").splice(-1)[0];
                const contentType = headers["content-type"];
                this.downloadFileSvc.downloadFile(data.data, fileName, contentType);
            });
        }
    }

    angular.module("admin.fileManager").controller("adminFileManagerController", AdminFileManagerController);

})();