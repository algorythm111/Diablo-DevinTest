(function () {
    'use strict';

    angular.module('settings.company').controller('settingsCompanyGeneralesppGeneral', ctrlFn);

    ctrlFn.$inject = ["companySvc"];
    function ctrlFn(companySvc ) {
        var me = this;
        me.companySvc = companySvc;
        me.companySvc.validationContext.activeForm = "ESPPGeneral";
        //setting currentcontext as below,  otherwise "SETTINGS.ACCOUNTING" context is always getting set.
        currentContext.set("SETTINGS.COMPANY.ESPPGENERAL");

        
    }

})();