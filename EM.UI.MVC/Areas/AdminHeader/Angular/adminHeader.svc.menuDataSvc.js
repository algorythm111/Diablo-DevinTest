"use strict";
(function () {
    angular.module("adminHeader")
        .service("menuDataSvc", svcFn);
    //Injection notation needed for proper minification
    svcFn.$inject = ["gatewaySvc", "$q", "$sessionStorage"];
    function svcFn(gatewaySvc, $q, $sessionStorage) {
        var ADMIN_HEADER_CONSTANTS = {
            "MENUDATAKEY": "MenuData",
            "HEADERSTORAGEKEY": "AdminHeader"
        };
        var me = this;
        var menuRsc = gatewaySvc.createResource('/EM/api/menu');
        me.$storage = $sessionStorage;
        if (!me.$storage[ADMIN_HEADER_CONSTANTS.HEADERSTORAGEKEY]) {
            me.$storage[ADMIN_HEADER_CONSTANTS.HEADERSTORAGEKEY] = {};
        }
        me.clearMenuData = function () {
            // DEVNOTE: This was essentially a no-op in JS, but TS doesn't like it.
            //          No idea what the original intent was.
            //delete {};
        };
        me.getMenuDataPromise = function () {
            var menuDataDf = $q.defer();
            var menuData = _getMenuData();
            if (!menuData || isEmpty(menuData)) {
                var actualPromise = menuRsc.query().$promise;
                actualPromise.then(function (result) {
                    me._setMenuData = result.data;
                    menuDataDf.resolve(result.data);
                });
            }
            else {
                menuDataDf.resolve(menuData);
            }
            return menuDataDf.promise;
        };
        function _setMenuData(newVal) {
            me.$storage[ADMIN_HEADER_CONSTANTS.HEADERSTORAGEKEY][ADMIN_HEADER_CONSTANTS.MENUDATAKEY] = newVal;
        }
        function _getMenuData() {
            return me.$storage[ADMIN_HEADER_CONSTANTS.HEADERSTORAGEKEY][ADMIN_HEADER_CONSTANTS.MENUDATAKEY];
        }
        function isEmpty(obj) {
            for (var prop in obj) {
                if (obj.hasOwnProperty(prop))
                    return false;
            }
            return true;
        }
    }
})();
//# sourceMappingURL=adminHeader.svc.menuDataSvc.js.map