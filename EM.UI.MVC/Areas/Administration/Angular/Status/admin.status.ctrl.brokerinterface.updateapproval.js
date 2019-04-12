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
            var returnObj = {};
            returnObj.profile = me.profile;
            if (me.releaseStartDate === null || me.releaseStartDate === "" || me.releaseEndDate === null || me.releaseEndDate === "") {
                alert("Start or end dates cannot be blank.");
            } else {
                if (new Date(me.releaseStartDate) > new Date(me.releaseEndDate)) {
                    alert("Start date cannot be greater than end date.");
                } else {
                    returnObj.profile.releaseStartDate = new Date(me.releaseStartDate).toDateString();
                    returnObj.profile.releaseEndDate = new Date(me.releaseEndDate).toDateString();
                    returnObj.profile.approvedFlag = "Y"

                    $uibModalInstance.close(returnObj);
                }
            }
        }

        me.cancel = function() {
            $uibModalInstance.dismiss();
        }
    }

})();