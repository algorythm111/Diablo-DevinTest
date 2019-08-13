(function () {
    'use strict';

    angular.module('settings.company').controller('settingsCompanyGeneralesppGeneral', ctrlFn);

    ctrlFn.$inject = ["companySvc", "$scope", "validationService", "$localStorage", "roleEnum"];
    function ctrlFn(companySvc, $scope, validationService, $localStorage, roleEnum) {
        var me = this;
        me.companySvc = companySvc;
        me.companySvc.validationContext.activeForm = "ESPPGeneral";

        
    }

})();