(function () {
    angular.module("settings.esppplans").controller("settingsESPPPlansReserveSharesController", ctrlFn);
    ctrlFn.$inject = ["esppPlansService", "$scope", "validationService", "$localStorage"];

    function ctrlFn(esppPlansService, $scope, validationService, $localStorage) {
        var me = this;
        var profileStorage = $localStorage["userProfileLocal"];
        me.readOnlyUser = Number(profileStorage["securityLevel"]) === 1;
        me.valSvc = validationService;
        me.esppPlanService = esppPlansService;
        me.esppPlanService.validationContext.activeForm = 'ReserveShares';


        me.rsDate = new Date();
        me.rshareShares = 0;

        me.addReserveShare = function () {
            var reserveShare = {};
            reserveShare.reserveDate = me.rsDate;
            reserveShare.reserveShares = me.reserveShares;

            var isDupe = false;
            isDupe = me.rsDuplicateDateCheck(reserveShare.reserveDate);

            if (!isDupe) {
                me.esppPlanService.planReserveShares.push(reserveShare);

                var curReserveShares = 0;
                var biggestDate = new Date(1900, 1, 1);
                var today = new Date();
                me.esppPlanService.planReserveShares.forEach(function (item) {
                    if (item.reserveDate > biggestDate && item.reserveDate <= today) {
                        curReserveShares = item.reserveShares;
                        biggestDate = item.reserveDate;
                    }
                });
              //  me.esppPlanService.esppPlanDetail.currentReserveShares = curReserveShares;
            }
        }

        me.deleteReserveShare = function (index) {
            me.esppPlanService.planReserveShares.splice(index, 1);
        }

        // don't allow multiple reserve share parameters for the same as of date
        me.rsDuplicateDateCheck = function (reserveDate) {
            reserveDate.setHours(0, 0, 0, 0);
            var isDupe = false;
            me.esppPlanService.planReserveShares.forEach(function (item) {
                  item.reserveDate.setHours(0, 0, 0, 0);
                    if (item.reserveDate.valueOf() === reserveDate.valueOf()) {
                        isDupe = true;
                    }
            });
            return isDupe;
        }
    }

})();