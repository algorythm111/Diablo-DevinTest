(function() {
    /*
     * This is a generic angular service for utility methods relating to the listpage (/uicomponents/listpage.js) that are for use in JS code - rather than in the listpage.js html directive
     */
    angular.module("util").factory("listpageSvc", lpSvc);

    lpSvc.$inject = ["$localStorage", "roleEnum"];
    function lpSvc($localStorage, roleEnum) {
        return {

            /*
             * Checks local storage to see if the SysAdmin setting "Hide Participant ID" flag is set. For now (1/23/2019) only should be set for 'ESPP Plan Admin' or 'ESPP Plan Admin AS' role
             */
            EqhCodeVisible: function () {
                
                var visible = true;
                if ($localStorage.userProfileLocal && $localStorage.userProfileLocal.hideEqhCode && $localStorage.userProfileLocal.hideEqhCode.toUpperCase() === "Y" &&
                    ($localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin || $localStorage.userProfileLocal.roleId === roleEnum.ESPP_Plan_Admin_AS)) {
                    visible = false;
                }
                return visible;
            },
            EqhBuffer: "**********"
        };
    }
})();