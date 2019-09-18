(function () {
    angular.module("settings.dashboardEditor")
        .service("dashboardEditorSvc", svcFn);

    //Injection notation needed for proper minification
    svcFn.$inject = ["dashboardEditorGatewaySvc", "$q", "$localStorage"];

    function svcFn(dashboardEditorGatewaySvc, $q, $localStorage) {
        var me = this;

        me.getMessageList = function () {
            var messageListPromise = dashboardEditorGatewaySvc.getMessageListPromise();
            return messageListPromise;
        }

        me.getRoleList = function () {
            var roleListPromise = dashboardEditorGatewaySvc.getRolesPromise();
            return roleListPromise;
        }

        me.saveMessage = function (messageDTO) {
            var messageSavePromise = dashboardEditorGatewaySvc.saveMessagePromise(messageDTO);
            return messageSavePromise;
        }

        me.deleteMessage = function (messageId) {
            var messageDeletePromise = dashboardEditorGatewaySvc.deleteMessagePromise(messageId);
            return messageDeletePromise;
        }

        me.uploadImage = function (image, imageType) {
            var uploadImagePromise = dashboardEditorGatewaySvc.uploadImage(image, imageType);
            return uploadImagePromise;
        };

        me.deleteImage = function (imageType) {
            var deleteImagePromise = dashboardEditorGatewaySvc.deleteImage(imageType);
            return deleteImagePromise;
        };
    };
})();
