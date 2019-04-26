(function() {
    "use strict";

    newConversionConfirmController.$inject = ["newConversionService", "$q", "$state"];
    angular.module("admin.transactions.seedcapital").controller("newConversionConfirmController", newConversionConfirmController);

    var constants = {
        formName: "conversionConfirmForm",
        validationEventName: "manualValidation"
    };

    function newConversionConfirmController(newConversionService, $q, $state) {
        this.service = newConversionService;
        this.service.validator.context.activeForm = constants.formName;

        var calulateInterestPromises = [], vm = this;

        /**
         * Handles the change event when a user modifies the system calculated conversion interest amount.
         * @param {object} issuance The associated IssuanceDetails object
         *
         * This method essentially keeps the conversionInterest and totalInterestAccrued properties in
         * sync when a user modifies the desired conversion interest value. conversionInterest is meant to
         * be used as the user-facing value (rounded to 100th decimal place). totalInterestAccrued is meant
         * to be used to store the original, non-rounded, system calculated interest value for calculation
         * purposes.
         */
        vm.onConversionInterestChange = function(issuance) {
            if (typeof issuance === "undefined" || issuance === null) {
                return;
            }

            if (angular.isNumber(issuance.conversionInterest) &&
                issuance.conversionInterest !== issuance.totalInterestAccrued) {
                issuance.totalInterestAccrued = issuance.conversionInterest;
            }
        };

        function calculateInterestAccrued(issuance) {
            var deferred = $q.defer();

            if (issuance.conversionDateIsValid()) {
                vm.service.calculateInterestAccruedToDate(issuance.id, issuance.conversionDate)
                    .then(function(response) {
                        if (angular.isDefined(response) && angular.isNumber(response.interest)) {
                            var calculatedInterest = Number(response.interest.toFixed(2));
                            issuance.conversionInterest = calculatedInterest;
                            issuance.calculatedConversionInterest = calculatedInterest;
                            issuance.totalInterestAccrued = Number(response.interest);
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
        } else {
            vm.service.isLoadingData = true;

            vm.service.model.issuanceDetails.forEach(function(issuance) {
                if (issuance.isSafeSecurityType()) {
                    return;
                }
                calulateInterestPromises.push(calculateInterestAccrued(issuance));
            });

            $q.all(calulateInterestPromises)
                .finally(function() {
                    vm.service.isLoadingData = false;
                });
        }
    }
})();
