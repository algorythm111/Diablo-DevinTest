(function() {
    angular.module('admin.grants').controller('adminGrantsTransactionsController', ctrlFn);

    ctrlFn.$inject = ["grantService"];
    function ctrlFn(grantService) {
        var me = this;
        me.grantService = grantService;

        // accordion controls
        me.exerciseSection = { open: true };
        me.taxEventSection = { open: true };
        me.securitySection = { open: true };
        me.dividendSection = { open: true };
        me.piuRepurchaseSection = { open: true };
        me.isoddSection = { open: true };
        me.toggleAllText = "Collapse All";

        me.toggleAll = function() {
            if (me.toggleAllText === "Collapse All") {
                me.exerciseSection.open = false;
                me.taxEventSection.open = false;
                me.securitySection.open = false;
                me.dividendSection.open = false;
                me.piuRepurchaseSection.open = false;
                me.isoddSection = false;
                me.toggleAllText = "Expand All";
            } else {
                me.exerciseSection.open = true;
                me.taxEventSection.open = true;
                me.securitySection.open = true;
                me.dividendSection.open = true;
                me.piuRepurchaseSection.open = true;
                me.isoddSection = true;
                me.toggleAllText = "Collapse All";
            }
        };
    }
})();