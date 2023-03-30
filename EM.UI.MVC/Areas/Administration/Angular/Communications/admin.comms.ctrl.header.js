(function () {
    'use strict';

    angular.module("admin.comms").controller("commsHeaderController", headerControlFunction);

    headerControlFunction.$inject = ["commsMainSvc", "$scope", "$localStorage"];
    function headerControlFunction(commsMainSvc, $scope, $localStorage) {
        var me = this;
        /*me.commsSvc = commsMainSvc;*/

        console.log('communication header controller');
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

        //if ($localStorage["userProfileLocal"] == null) {
        //    $localStorage["userProfileLocal"] = {};
        //}
        //me.localStorage = $localStorage["userProfileLocal"];
        //me.accessibleMenus = me.localStorage["accessibleMenus"];
    }

})();