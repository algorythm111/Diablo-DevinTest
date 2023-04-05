(function () {
    'use strict';

    angular.module("admin.fileManager").controller("adminFileManagerController", adminFileManagerController);

    adminFileManagerController.$inject = ["$scope", "$localStorage"];
    function adminFileManagerController($scope, $localStorage) {
        var me = this;

        console.log('file manager controller');
        let hostUrl = 'https://ej2-aspcore-service.azurewebsites.net/';
        // initialize File Manager component
        let filemanagerInstance = new ej.filemanager.FileManager({
            ajaxSettings: {

                url: hostUrl + 'api/FileManager/FileOperations',
                getImageUrl: hostUrl + 'api/FileManager/GetImage',
                uploadUrl: hostUrl + 'api/FileManager/Upload',
                downloadUrl: hostUrl + 'api/FileManager/Download'
            },
            //toolbarSettings: { items: ['NewFolder', 'Upload', 'SortBy', 'Refresh', 'View', 'Details', 'Cut', 'Copy', 'Delete', 'Download', 'Rename'] },
            //// path: '/Pictures/Employees'
        });
        // render initialized File Manager
        filemanagerInstance.appendTo('#filemanager');
    }

})();