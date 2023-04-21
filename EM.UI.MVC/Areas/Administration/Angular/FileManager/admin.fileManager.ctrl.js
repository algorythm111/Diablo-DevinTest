(function () {
    'use strict';

    angular.module("admin.fileManager").controller("adminFileManagerController", adminFileManagerController);

    adminFileManagerController.$inject = ["$scope", "$localStorage", "$location", "gatewaySvc", "downloadFileSvc"];
    function adminFileManagerController($scope, $localStorage, $location, gatewaySvc, downloadFileSvc) {
        var me = this;

        var protocol = $location.protocol();
        var host = $location.host();
        var hostUrl = protocol + "://" + host + "/EM/api/filemanager/";

        //Todo Move key to config file.
        // Registering Syncfusion license key
        ej.base.registerLicense('ORg4AjUWIQA/Gnt2VFhhQlJBfV5AQmBIYVp/TGpJfl96cVxMZVVBJAtUQF1hSn5Xd0JiW3tXdHdXQGdV');

        // initialize File Manager component
        var filemanagerInstance = new ej.filemanager.FileManager({
            ajaxSettings: {
                url: hostUrl + 'FileOperations',
                uploadUrl: hostUrl + 'Upload',
                downloadUrl: hostUrl + 'Download'
            },
            showThumbnail: false,
            beforeSend: function (args) {
                args.ajaxSettings.beforeSend = function (args) {
                    var authHeader = gatewaySvc.defaultHeaderAuth();
                    args.httpRequest.setRequestHeader('Authorization', authHeader.Authorization);
                };
            },
            beforeDownload: function (args) {
                args.cancel = true;
                downloadHanlder(args);
            },
            cssClass: 'isw-filemanager',
            height: '500px'
        });

        // render initialized File Manager
        filemanagerInstance.appendTo('#filemanager');

        function downloadHanlder(beforeDownloadEventArgs) {
            var downloadRequest = gatewaySvc.createResourceWithParams("/EM/api/filemanager/Download", {}, false, false, true);
            var promise = downloadRequest.set(beforeDownloadEventArgs.data).$promise;
            promise.then(function (data) {
                var headers = data.headers;
                var fileName = headers["content-disposition"].split("=").splice(-1)[0];
                var contentType = headers["content-type"];
                downloadFileSvc.downloadFile(data.data, fileName, contentType);
            });
        }
    }
})();