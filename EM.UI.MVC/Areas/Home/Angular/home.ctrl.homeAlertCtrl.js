"use strict";
(function () {
    angular.module("home").controller("homeAlertCtrl", ctrlFn);
    //Injection notation needed for proper minification
    ctrlFn.$inject = ["$uibModal", "homeAlertSvc"];
    function ctrlFn($uibModal, homeAlertSvc) {
        var me = this;
        var data = document.getElementById("data-for-angular");
        var showAlerts = data.getAttribute("showalerts").toUpperCase() === "TRUE";
        var showUserMsgs = data.getAttribute("showusermsgs").toUpperCase() === "TRUE";
        if (showAlerts && (!homeAlertSvc.hasAckedCompanyError() && !homeAlertSvc.hasAckedEsppError())) {
            (function () {
                me.alertModal = $uibModal.open({
                    animation: true,
                    controller: "alertModalCtrl as theAlertModalCtrl",
                    templateUrl: 'alertModal.html',
                    size: 'lg',
                    backdrop: 'static'
                });
            })();
        }
        if (showUserMsgs && !homeAlertSvc.hasAckedUserMessage()) {
            (function () {
                me.userMsgModal = $uibModal.open({
                    animation: true,
                    controller: "userMsgModalCtrl as theUserMsgModalCtrl",
                    templateUrl: 'userMessages.html',
                    size: 'lg',
                    backdrop: 'static'
                });
            })();
        }
    }
})();
//# sourceMappingURL=home.ctrl.homeAlertCtrl.js.map