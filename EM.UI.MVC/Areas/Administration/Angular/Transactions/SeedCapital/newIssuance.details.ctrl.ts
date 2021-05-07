(function () {
    "use strict";

    newIssuanceDetailsController.$inject = ["newIssuanceService", "validationService", "$scope", "uiAlertsService", "$state"];
    angular.module("admin.transactions.seedcapital").controller("newIssuanceDetailsController", newIssuanceDetailsController);

    var constants = {
        formName: "Details"
    };

    /**
     * Creates a new instance of the Seed Captial New Issuance Details controller
     * @constructor
     */
    function newIssuanceDetailsController(newIssuanceService, validationService, $scope, uiAlertsService, $state) {
        this.$scope = $scope;
        this.validationService = validationService;
        this.service = newIssuanceService;
        this.service.validator.context.activeForm = constants.formName;
        this.uiAlertsService = uiAlertsService;

        if (this.service.model.selectedParticipants.length === 0) {
            $state.go("Issuance.Participants", null, { reload: false });
            return;
        }
    }

    newIssuanceDetailsController.prototype.onInterestStartDateChange = function (isInterestStartDateChanged) {
        this.uiAlertsService.clearAlerts();
        let isFieldValid = true;
        var interestStartDateModelValue = isInterestStartDateChanged ? this.$scope.newIssuanceDetails["interestStartDate"].$modelValue : this.service.model.interestStartDate;
        if (interestStartDateModelValue >= this.service.model.maxInterestStartDate) {
            isFieldValid = false;
        }
        this.validationService.setFieldDirty(this.$scope.newIssuanceDetails['interestStartDate']);
        this.$scope.newIssuanceDetails['interestStartDate'].$setValidity('max', this.service.model.maxInterestStartDate > interestStartDateModelValue);
        this.service.validator.context.detailsTabIsValid = isFieldValid;
        this.$scope.newIssuanceDetails.$valid = isFieldValid;

        if (!isFieldValid) {
            this.uiAlertsService.addNewAlert({
                message: "The Basic Issuance Info 'INTEREST START DATE' must come before the 'DEBT MATURITY DATE' (" + moment(this.service.model.securityIssued.debtMaturityDate).format('MM/DD/YYYY') + ").",
                type: "danger"
            });
            return isFieldValid;
        }
    }

    newIssuanceDetailsController.prototype.onSecurityIssuedChange = function () {
        var self = this;
        this.service.options.conversionSecurities.forEach(function (security) {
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
        this.service.model.maxInterestStartDate = new Date(Date.parse(this.service.model.securityIssued.debtMaturityDate));
        this.onInterestStartDateChange(false);
    };
})();
