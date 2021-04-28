(function () {
    angular.module("settings.company.contacts",
        [
            "gateway",
            "uic",
            'ui.utils.masks',
            "admin.documentmanagement.contactinfo",
            "ngIntlTelInput"
        ]).config(["ngIntlTelInputProvider", ngIntlTelInputProvider => {
            ngIntlTelInputProvider.set({ autoFormat: true });
        }]);

    angular.module("settings.company.contacts")
        .run([
            "defaultErrorMessageResolver",
            (defaultErrorMessageResolver) => {
                defaultErrorMessageResolver.getErrorMessages().then(err => {
                    err["usPhoneNumber"] = "Please provide valid US or international phone number"
                });
            }
        ]);
})();
