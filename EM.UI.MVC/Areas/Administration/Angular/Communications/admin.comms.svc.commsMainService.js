"use strict";
(function () {
    'use strict';
    angular.module('admin.comms').service('commsMainSvc', partcomSvcFunction);
    partcomSvcFunction.$inject = ["commsGatewaySvc"];
    function partcomSvcFunction(commsGatewaySvc) {
        var me = this;
        me.isInitialized = { initialized: true };
        me.actionList = [];
    }
})();
//# sourceMappingURL=admin.comms.svc.commsMainService.js.map