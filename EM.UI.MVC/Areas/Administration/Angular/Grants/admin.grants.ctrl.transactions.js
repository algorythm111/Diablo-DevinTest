(function() {
    angular.module('admin.grants').controller('adminGrantsTransactionsController', ctrlFn);

    ctrlFn.$inject = ["grantService", "grantValidationService", "$localStorage"];
    function ctrlFn(grantService, grantValidationService, $localStorage) {
        var me = this;
        me.grantService = grantService;
        // accordion controls
        me.exerciseSection = { open: true };
        me.taxEventSection = { open: true };
        me.securitySection = { open: true };
        me.dividendSection = { open: true };
        me.isoddSection = { open: true };
        me.toggleAllText = "Collapse All";
        me.toggleAll = function () {
            if (me.toggleAllText === "Collapse All") {
                me.exerciseSection.open = me.taxEventSection
                    .open = me.securitySection
                    .open = me.dividendSection
                    .open = me.isoddSection = false;
                me.toggleAllText = "Expand All";
            } else {
                me.exerciseSection.open = me.taxEventSection
                    .open = me.securitySection
                    .open = me.dividendSection
                    .open = me.isoddSection = true;
                me.toggleAllText = "Collapse All";
            }
        }


    }

})();