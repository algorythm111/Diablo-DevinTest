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
        
    };
})();
