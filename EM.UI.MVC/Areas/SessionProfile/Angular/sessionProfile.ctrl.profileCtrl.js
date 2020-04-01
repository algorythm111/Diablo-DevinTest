"use strict";
(function () {
    angular.module("sessionProfile")
        .controller("profileCtrl", ctrlFn);
    //Injection notation needed for proper minification
    ctrlFn.$inject = ["profileSvc", "$log"];
    function ctrlFn(profileSvc, $log) {
        var me = this;
        me.profile = profileSvc;
        $log.debug("ctrl triggered");
        profileSvc.initBasedOnState();
    }
})();
//# sourceMappingURL=sessionProfile.ctrl.profileCtrl.js.map