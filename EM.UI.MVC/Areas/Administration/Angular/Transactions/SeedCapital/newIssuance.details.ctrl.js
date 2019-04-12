(function() {
    "use strict";

    newIssuanceDetailsController.$inject = ["newIssuanceService", "$scope", "$state"];
    angular.module("admin.transactions.seedcapital").controller("newIssuanceDetailsController", newIssuanceDetailsController);

    var constants = {
        formName: "Details"
    };

    /**
     * Creates a new instance of the Seed Captial New Issuance Details controller
     * @constructor
     */
    function newIssuanceDetailsController(newIssuanceService, $scope, $state) {
        this.$scope = $scope;
        this.service = newIssuanceService;
        this.service.validator.context.activeForm = constants.formName;

        if (this.service.model.selectedParticipants.length === 0) {
            $state.go("Issuance.Participants", null, { reload: false });
            return;
        }
    }

    newIssuanceDetailsController.prototype.onSecurityIssuedChange = function() {
        var self = this;
        this.service.options.conversionSecurities.forEach(function(security) {
            if (+security.id === self.service.model.securityIssued.conversionSecurityId) {
                self.service.model.conversionSecurity = security;
            }
        });

        this.service.model.conversionReferenceId = this.service.model.securityIssued.conversionSecurityId;
        this.service.model.discountPercentage = this.service.model.securityIssued.discountPercentage;
        this.service.model.interestRate = this.service.model.securityIssued.interestRate;
        this.service.model.issueDate = new Date();
        this.service.model.interestStartDate = new Date();
        this.service.model.seedCapitalId = this.service.model.securityIssued.id;
        this.service.model.valuationCap = this.service.model.securityIssued.valuationCap;
    };
})();
