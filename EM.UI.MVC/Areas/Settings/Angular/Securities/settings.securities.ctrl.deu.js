(function () {
    'use strict';

    angular.module('settings.securities').controller('settingsSecuritiesDEUController', controllerFn);

    controllerFn.$inject = ["securitySvc"];

    function controllerFn(securitySvc) {
        var me = this;
        me.securityService = securitySvc;
        me.securityService.validationContext.activeForm = "DEU";
    }

})();