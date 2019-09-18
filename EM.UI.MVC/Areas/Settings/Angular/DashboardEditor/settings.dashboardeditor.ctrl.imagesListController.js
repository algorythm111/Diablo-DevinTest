(function () {
    'use strict';

    angular.module("settings.dashboardEditor")
        .controller("settingsImagesListController", ctrlFn);

    //Injection notation needed for proper minification
    ctrlFn.$inject = ["dashboardEditorSvc", "$uibModal", "uiAlertsService"];
    function ctrlFn(dashboardEditorSvc, $uibModal, uiAlertsService) {
        var me = this;
        me.editorService = dashboardEditorSvc;
        me.showErrorMsg = false;
        me.spinnerStatus = { active: true };
        me.allowedTypes = ["png", "jpg", "gif"];
        me.imgSelected = null;
        me.announcementLogoCertent = '';
        me.typeList = [
            { id: 0, value: "Announcement" },
            { id: 1, value: "News" },
            { id: 2, value: "Alert" },
            { id: 3, value: "Milestones" },
            { id: 4, value: "Welcome" }];

        setTimeout(function () { currentContext.set("SETTINGS.DASHBOARDEDITOR.IMAGES") }, 10);

        // name of the page to be passed into the list page directive
        me.pageName = "Images Editor";

        /* This is left as placeholder for future iteration where image preview is added
         function init() {
            if (me.announcementLogoCertent !== '') {
                me.announcementLogoCertentName = 1 + ".png";
                me.announcementLogoCertentImg = "data:image/png;base64," + me.announcementLogoCertent;
            }
        }*/

        me.uploadImg = function () {
            uiAlertsService.clearAlerts();
            if (me.imageType === undefined || me.imageType === null) {
                uiAlertsService.addNew("error", null, "Need to select widget type image to upload.");
                return;
            }
            if (me.imgSelected === null) {
                uiAlertsService.addNew("error", null, "No image selected");
                return;
            }
            uiAlertsService.addNew("saving", null, "Uploading Image");
            var promise = me.editorService.uploadImage(me.imgSelected, me.imageType);
            promise.then(function (response) {
                uiAlertsService.clearAlerts();
                if (response.successful) {
                    uiAlertsService.addNew("success", "Image uploaded");
                } else {
                    uiAlertsService.addNew("error", null, "Error uploading Image");
                }
            });
        };

        me.deleteImg = function () {
            uiAlertsService.clearAlerts();
            if (me.imageType === undefined || me.imageType === null) {
                uiAlertsService.addNew("error", null, "Need to select widget type image to delete.");
                return;
            }
            uiAlertsService.addNew("saving", null, "Deleting image" );

            var promise = me.editorService.deleteImage(me.imageType);
            promise.then(function (response) {
                uiAlertsService.clearAlerts();
                if (response.successful) {
                    uiAlertsService.addNew("success", "Image deleted successfully.");
                }
                else {
                    uiAlertsService.addNew("error", null, "Error deleting image");
                }
            });
        };

        /* This is left as placeholder for future iteration where image preview is added
         me.viewImageAsModal = function () {
            var imgData = me.companySvc.company.participantPortalConfiguration.companyLogoImg;
            var imgName = me.companySvc.company.participantPortalConfiguration.companyLogoName;
            $uibModal.open({
                templateUrl: "companyLogoImg.html",
                controller: "companyLogoControl",
                controllerAs: "elControl",
                size: "sm",
                resolve: {
                    dataString: function () {
                        return imgData;
                    },
                    imgName: function () {
                        return imgName;
                    }
                }
            });
        };

        angular.module('settings.dashboardEditor').controller('companyLogoControl', imgCtrlFn);
        imgCtrlFn.$inject = ["$uibModalInstance", "dataString", "imgName"];
        function imgCtrlFn($uibModalInstance, dataString, imgName) {
            var me = this;
            me.dataString = dataString;
            me.imgName = imgName;
        }*/
    }
})();