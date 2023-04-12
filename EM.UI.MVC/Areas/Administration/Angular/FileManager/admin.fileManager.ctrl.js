(function () {
    'use strict';

    angular.module("admin.fileManager").controller("adminFileManagerController", adminFileManagerController);

    adminFileManagerController.$inject = ["$scope", "$localStorage", "$location", "gatewaySvc"];
    function adminFileManagerController($scope, $localStorage, $location, gatewaySvc) {
        var me = this;

        var protocol = $location.protocol();
        var host = $location.host();
        var hostUrl = protocol + "://" + host + "/EM/api/filemanager/";

        // initialize File Manager component
        let filemanagerInstance = new ej.filemanager.FileManager({
            ajaxSettings: {
                url: hostUrl + 'FileOperations',
                getImageUrl: hostUrl + 'GetImage',
                uploadUrl: hostUrl + 'Upload',
                downloadUrl: hostUrl + 'Download'
            },
            beforeSend: function (args) {
                args.ajaxSettings.beforeSend = function (args) {
                    let authHeader = gatewaySvc.defaultHeaderAuth();
                    args.httpRequest.setRequestHeader('Authorization', authHeader.Authorization);
                };
            }
            //toolbarSettings: { items: ['NewFolder', 'Upload', 'SortBy', 'Refresh', 'View', 'Details', 'Cut', 'Copy', 'Delete', 'Download', 'Rename'] },
            //// path: '/Pictures/Employees'
        });
        // render initialized File Manager
        filemanagerInstance.appendTo('#filemanager');
    }

})();