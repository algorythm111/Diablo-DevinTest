(function () {
    'use strict';

    angular.module("admin.fileManager").controller("adminFileManagerController", adminFileManagerController);

    adminFileManagerController.$inject = ["$scope", "$localStorage"];
    function adminFileManagerController($scope, $localStorage) {
        var me = this;

        console.log('file manager controller');
        let hostUrl = 'http://localhost/EM/api/filemanager/';
        // initialize File Manager component
        let filemanagerInstance = new ej.filemanager.FileManager({
            ajaxSettings: {

                url: hostUrl + 'FileOperations',
                getImageUrl: hostUrl + 'GetImage',
                uploadUrl: hostUrl + 'Upload',
                downloadUrl: hostUrl + 'Download'
            },
            //toolbarSettings: { items: ['NewFolder', 'Upload', 'SortBy', 'Refresh', 'View', 'Details', 'Cut', 'Copy', 'Delete', 'Download', 'Rename'] },
            //// path: '/Pictures/Employees'
        });
        // render initialized File Manager
        filemanagerInstance.appendTo('#filemanager');
    }

})();