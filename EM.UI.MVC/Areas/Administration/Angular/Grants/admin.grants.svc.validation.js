(function() {
    angular.module('admin.grants').service('grantValidationService', svcFn);

    svcFn.$inject = [];
    function svcFn() {
        var me = this;
        me.validationContext = {};
        me.validationContext.activeForm = "Profile"; // which form are we looking at?
        me.validationContext.persistTabErrors = false; // should the tabs stay an ugly red due to errors?
        me.validationContext.profileForm = true;
        me.validationContext.overridesForm = true;
        me.validationContext.transactionsForm = true;
        me.validationContext.cancellationsForm = true;
        me.validationContext.performanceForm = true;
        me.validationContext.isValid = function () {
            return me.validationContext.profileForm && me.validationContext.overridesForm && me.validationContext.transactionsForm && me.validationContext.cancellationsForm && me.validationContext.performanceForm;
        }

        // new Grant
        me.validationContext.isValidGranteesTab = false;
        me.validationContext.newGrantDetailsForm = false;
    }
        
})();