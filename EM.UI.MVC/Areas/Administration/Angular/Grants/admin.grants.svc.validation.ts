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
        isValid: () => this.validationContext.profileForm
            && this.validationContext.customExpensingDateForm
            && this.validationContext.overridesForm
            && this.validationContext.transactionsForm
            && this.validationContext.cancellationsForm
            && this.validationContext.performanceForm,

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