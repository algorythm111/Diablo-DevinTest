(function () {
    'use strict';

    angular.module("admin.fileManager").controller("adminFileManagerController", adminFileManagerController);

    adminFileManagerController.$inject = ["$scope", "$localStorage", "$location", "gatewaySvc", "downloadFileSvc"];
    function adminFileManagerController($scope, $localStorage, $location, gatewaySvc, downloadFileSvc) {
        var me = this;

        var protocol = $location.protocol();
        var host = $location.host();
        var hostUrl = protocol + "://" + host + "/EM/api/filemanager/";

        // initialize File Manager component
        let filemanagerInstance = new ej.filemanager.FileManager({
            ajaxSettings: {
                url: hostUrl + 'FileOperations',
                uploadUrl: hostUrl + 'Upload',
                downloadUrl: hostUrl + 'Download'
            },
            showThumbnail: false,
            beforeSend: (args) => {
                args.ajaxSettings.beforeSend = function (args) {
                    let authHeader = gatewaySvc.defaultHeaderAuth();
                    args.httpRequest.setRequestHeader('Authorization', authHeader.Authorization);
                };
            },
            beforeDownload: (args) => {
                args.cancel = true;
                downloadHanlder(args);
            }
        });

        // render initialized File Manager
        filemanagerInstance.appendTo('#filemanager');

        function downloadHanlder(beforeDownloadEventArgs) {
            var downloadInput = JSON.stringify(beforeDownloadEventArgs.data)
            var donwloadDocument = gatewaySvc.createResourceWithParams("/EM/api/filemanager/Download", { downloadInput: downloadInput }, false, false, true);
            var promise = donwloadDocument.query().$promise;
            promise.then((data) => {
                var headers = data.headers;
                var fileName = headers["content-disposition"].split("=").splice(-1)[0];
                var contentType = headers["content-type"];
                downloadFileSvc.downloadFile(data.data, fileName, contentType);
            });
        }
    }
})();