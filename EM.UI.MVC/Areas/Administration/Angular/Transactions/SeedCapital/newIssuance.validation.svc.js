"use strict";
(function () {
    /**
     * Constructor function creates a new instance of the newIssuanceValidationService
     * @constructor
     */
    function newIssuanceValidationService() {
        this.context = {
            activeForm: "Participants",
            confirmTabIsValid: true,
            detailsTabIsValid: true,
            isValid: isValidationContextValid,
            participantsTabIsValid: false,
            persistTabErrors: false
        };
        //#region private functions
        var svc = this;
        function isValidationContextValid() {
            return svc.context.confirmTabIsValid &&
                svc.context.detailsTabIsValid &&
                svc.context.participantsTabIsValid;
        }
        //#endregion
    }
    //#region utility functions
    //#endregion
    newIssuanceValidationService.$inject = [];
    angular.module("admin.transactions.seedcapital")
        .service("newIssuanceValidationService", newIssuanceValidationService);
})();
//# sourceMappingURL=newIssuance.validation.svc.js.map