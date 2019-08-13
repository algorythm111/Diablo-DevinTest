(function () {
    angular.module("settings.dashboardEditor")
        .service("dashboardEditorGatewaySvc", svcFn);

    //Injection notation needed for proper minification
    svcFn.$inject = ["$resource", "gatewaySvc", "$q"];

    function svcFn($resource, gatewaySvc, $q) {
        var me = this;

        me.getMessageListPromise = function () {
            var messageListResource = gatewaySvc.createResource('/em/api/home/messageslist'); 
            var deferredValue = $q.defer();
            var actualPromise = messageListResource.query().$promise;
            actualPromise.then(function (result) {
                deferredValue.resolve(result.data);
            });
            return deferredValue.promise;
        }; 

        me.saveMessagePromise = function (messageDTO) {
            var messageSaveResource = gatewaySvc.createResourceWithParams('/em/api/home/messages');
            return messageSaveResource.update(messageDTO).$promise;
        }; 

        me.deleteMessagePromise = function (messageId) {
            var messageSaveResource = gatewaySvc.createResourceWithParams('/em/api/home/messages/:messageId', { messageId: messageId });
            var deletePromise = messageSaveResource.delete().$promise;
            return deletePromise;
        }; 

        me.getRolesPromise = function () {
            var roleResource = gatewaySvc.createResource('/EM/api/account/role');
            return roleResource.query().$promise;
        }

        me.uploadImage = function (image, imageType) {
            var uploadLogo = gatewaySvc.basicFilePostResource("/em/api/home/image/:imageType", { imageType: imageType });
            return uploadLogo.set(image).$promise;
        };

        me.deleteImage = function (imageType) {
            var deletePromise = gatewaySvc.createResourceWithParams("/em/api/home/image/:imageType", { imageType: imageType });
            return deletePromise.delete().$promise;
        }
    };

})();