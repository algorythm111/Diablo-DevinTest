"use strict";
(function () {
    'use strict';
    angular.module("admin.status").controller("statusUpdateApprovalModalController", modalCtrl);
    modalCtrl.$inject = ["statusGateway", "$q", "$scope", "$uibModalInstance", "gatewaySvc", "profile"];
    function modalCtrl(statusGateway, $q, $scope, $uibModalInstance, gatewaySvc, profile) {
        var me = this;
        me.statusGateway = statusGateway;
        me.gateway = gatewaySvc;
        me.profile = profile;
        me.releaseStartDate = "";
        me.releaseEndDate = "";
        if (me.profile.approvedFlag === "Y") {
            me.releaseStartDate = new Date(me.profile.releaseStartDate);
            me.releaseEndDate = new Date(me.profile.releaseEndDate);
        }
        me.ok = function () {
            var returnObj = {
                profile: me.profile = {
                    releaseStartDate: new Date(me.releaseStartDate).toDateString(),
                    releaseEndDate: new Date(me.releaseEndDate).toDateString(),
                    approvedFlag: "Y"
                },
            };
            if (me.releaseStartDate === null || me.releaseStartDate === "" || me.releaseEndDate === null || me.releaseEndDate === "") {
                alert("Start or end dates cannot be blank.");
            }
            else {
                if (new Date(me.releaseStartDate) > new Date(me.releaseEndDate)) {
                    alert("Start date cannot be greater than end date.");
                }
                else {
                    $uibModalInstance.close(returnObj);
                }
            }
        };
        me.cancel = function () {
            $uibModalInstance.dismiss();
        };
    }
})();
//# sourceMappingURL=admin.status.ctrl.brokerinterface.updateapproval.js.map