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

    };

})();