(function() {
    "use strict";

    newIssuanceConfirmController.$inject = ["newIssuanceService", "$scope", "$state", "$localStorage"];
    angular.module("admin.transactions.seedcapital").controller("newIssuanceConfirmController", newIssuanceConfirmController);

    var constants = {
        formName: "Confirm"
    };

    /** @constructor */
    function ParticipantIssuanceDetails(id, debtIssued, discountPercentage, interestRate, issueDate, name) {
        this.debtIssued = debtIssued;
        this.discountPercentage = discountPercentage;
        this.errorInfo = "";
        this.id = id;
        this.interestRate = interestRate;
        this.isSelected = true;
        this.issueDate = issueDate;
        this.name = name;
    }

    function newIssuanceConfirmController(newIssuanceService, $scope, $state, $localStorage: LocalStorageService) {
        this.$scope = $scope;
        this.service = newIssuanceService;
        this.service.validator.context.activeForm = constants.formName;

        if (this.service.model.selectedParticipants.length === 0) {
            $state.go("Issuance.Participants", null, { reload: false });
            return;
        }

        this.maskingRestrictions = $localStorage.userProfileLocal.maskingRestrictions;
        this.isComponentMasked = function (key: string) {
            return this.maskingRestrictions.includes(key);
        }

        this.service.model.participantIssuanceDetails = 
            angular.copy(createSelectedParticipantIssuanceDetails(this.service.model));
    }

    //#region utility functions

    function createSelectedParticipantIssuanceDetails(model) {
        var details = [];

        model.selectedParticipants.forEach(function(participant) {
            if (!participantDetailsExist(participant, details)) {
                details.push(new ParticipantIssuanceDetails(participant.id,
                    model.debtIssued,
                    model.discountPercentage,
                    model.interestRate,
                    model.issueDate,
                    participant.displayName));
            }
        });

        return details;
    }

    function participantDetailsExist(participant, details) {
        if (typeof details === "undefined" || details === null) {
            return false;
        }

        var result = details.filter(function(detail) {
            return detail.id === participant.id;
        });

        return result.length > 0;
    }

    //#endregion

})();
