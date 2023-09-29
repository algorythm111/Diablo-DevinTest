"use strict";
(function () {
    'use strict';
    angular.module("admin.comms").controller("commsHeaderController", headerControlFunction);
    headerControlFunction.$inject = ["commsMainSvc", "$scope", "$localStorage"];
    function headerControlFunction(commsMainSvc, $scope, $localStorage) {
        var me = this;
        me.commsSvc = commsMainSvc;
        if ($localStorage["userProfileLocal"] == null) {
            $localStorage["userProfileLocal"] = {};
        }
        me.localStorage = $localStorage["userProfileLocal"];
        me.accessibleMenus = me.localStorage["accessibleMenus"];
    }
})();
//# sourceMappingURL=admin.comms.ctrl.header.js.map