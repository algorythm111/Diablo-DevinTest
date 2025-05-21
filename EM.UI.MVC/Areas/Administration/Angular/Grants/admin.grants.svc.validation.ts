class GrantValidationService {

    public validationContext = {
        activeForm: "Profile", // which form are we looking at?
        persistTabErrors: false, // should the tabs stay an ugly red due to errors?
        profileForm: true,
        customExpensingDateForm: true,
        overridesForm: true,
        transactionsForm: true,
        cancellationsForm: true,
        performanceForm: true,
        /** mobility tab tax item effective dates overlap if false (invalid) */
        mobilityEffectiveDates: true,
        isValid: () => this.validationContext.profileForm
            && this.validationContext.customExpensingDateForm
            && this.validationContext.overridesForm
            && this.validationContext.transactionsForm
            && this.validationContext.cancellationsForm
            && this.validationContext.performanceForm 
            && this.validationContext.mobilityEffectiveDates,
        // new Grant
        isValidGranteesTab: false,
        newGrantDetailsForm: false,
        performanceCyclesForm: false,
    }

    constructor() {

    }
}

(() => {
    angular.module('admin.grants').service('grantValidationService', GrantValidationService);
})();