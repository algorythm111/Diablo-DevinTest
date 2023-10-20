(function () {
    angular.module("settings.esppplans").controller("settingsESPPPlansReserveSharesController", ctrlFn);
    ctrlFn.$inject = ["esppPlansService", "$scope", "validationService", "$localStorage", "roleEnum"];

    function ctrlFn(esppPlansService, $scope, validationService, $localStorage, roleEnum) {
        var vm = this;
        var profileStorage = $localStorage["userProfileLocal"];
        vm.readOnlyUser = Number(profileStorage["securityLevel"]) === 1;
        vm.valSvc = validationService;
        vm.esppPlanService = esppPlansService;
        vm.esppPlanService.validationContext.activeForm = 'ReserveShares';
        vm.disableForm = false;
        if ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_ACCOUNTING_ADMIN) {
            vm.disableForm = true;
        }

        vm.rsDate = new Date();
        vm.rshareShares = 0;

        vm.addReserveShare = function () {
            let reserveShare: {
                reserveDate?: any,
                reserveShares?: any
            } = {};
            reserveShare.reserveDate = vm.rsDate;
            reserveShare.reserveShares = vm.reserveShares;

            var isDupe = false;
            isDupe = vm.rsDuplicateDateCheck(reserveShare.reserveDate);

            if (!isDupe) {
                vm.esppPlanService.planReserveShares.push(reserveShare);

                var curReserveShares = 0;
                var biggestDate = new Date(1900, 1, 1);
                var today = new Date();
                vm.esppPlanService.planReserveShares.forEach(function (item) {
                    if (item.reserveDate > biggestDate && item.reserveDate <= today) {
                        curReserveShares = item.reserveShares;
                        biggestDate = item.reserveDate;
                    }
                });
              //  vm.esppPlanService.esppPlanDetail.currentReserveShares = curReserveShares;
            }
        }

        vm.deleteReserveShare = function (index) {
            vm.esppPlanService.planReserveShares.splice(index, 1);
        }

        // don't allow multiple reserve share parameters for the same as of date
        vm.rsDuplicateDateCheck = function (reserveDate) {
            reserveDate.setHours(0, 0, 0, 0);
            var isDupe = false;
            vm.esppPlanService.planReserveShares.forEach(function (item) {
                  item.reserveDate.setHours(0, 0, 0, 0);
                    if (item.reserveDate.valueOf() === reserveDate.valueOf()) {
                        isDupe = true;
                    }
            });
            return isDupe;
        }
    }

})();