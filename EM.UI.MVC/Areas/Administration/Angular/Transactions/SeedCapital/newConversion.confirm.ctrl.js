(function() {
    "use strict";

    var constants = {
        formName: "conversionConfirmForm",
        validationEventName: "manualValidation"
    };

    function NewConversionConfirmController(newConversionService, $q, $state) {
        this.service = newConversionService;
        this.service.validator.context.activeForm = constants.formName;

        var calulateInterestPromises = [], vm = this;

        function calculateInterestAccrued(issuance) {
            var deferred = $q.defer();

            if (issuance.conversionDateIsValid) {
                vm.service.calculateInterestAccruedToDate(issuance.seedCapitalIssuanceId, issuance.conversionDate)
                    .then(function(response) {
                        if (typeof response !== "undefined" && response !== null && typeof response.interest === "number") {
                            issuance.conversionInterest(response.interest);
                            issuance.calculatedConversionInterest = response.interest;
                        }

                        $q.resolve(response);
                    })
                    .catch(function(error) {
                        $q.reject(error);
                    });
            } else {
                $q.reject(new Error("Conversion Date is invalid for Seed Capital issuance ID '" + issuance.id + "'"));
            }

            return deferred.promise;
        }

        if (vm.service.model.issuanceDetails.length === 0) {
            $state.go("Convert.Issuance", null, { reload: false });
            return;
        }

        vm.service.isLoadingData = true;

        vm.service.model.issuanceDetails.forEach(function(issuance) {
            if (issuance.isSafeSecurityType) {
                return;
            }
            calulateInterestPromises.push(calculateInterestAccrued(issuance));
        });

        $q.all(calulateInterestPromises)
            .finally(function() {
                vm.service.isLoadingData = false;
            });
    }

    NewConversionConfirmController.$inject = ["newConversionService", "$q", "$state"];
    angular.module("admin.transactions.seedcapital").controller("newConversionConfirmController", NewConversionConfirmController);
})();
