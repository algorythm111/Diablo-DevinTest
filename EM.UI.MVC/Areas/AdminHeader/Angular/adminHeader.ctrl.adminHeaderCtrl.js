"use strict";
(function () {
    angular.module("adminHeader")
        .controller("adminHeaderCtrl", ctrlFn);
    //Injection notation needed for proper minification
    ctrlFn.$inject = ["$log", 'menuDataSvc'];
    function ctrlFn($log, menuDataSvc) {
        var me = this;
        var menuDataPrms = menuDataSvc.getMenuDataPromise();
        menuDataPrms.then(function (menuData) {
            me.menuData = menuData;
        });
    }
})();
//# sourceMappingURL=adminHeader.ctrl.adminHeaderCtrl.js.map