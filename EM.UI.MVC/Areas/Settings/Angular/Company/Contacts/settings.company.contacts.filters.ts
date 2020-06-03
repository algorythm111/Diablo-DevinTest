namespace settings.company.contacts.filters {
    (function () {
        angular.module("settings.company.contacts")
            .filter("contactAuthFilter", () => {
                return (values: {
                    [key: string]: admin.documentManagement.recipients.IEnumDetail<admin.documentManagement.recipients.AuthenticationType> // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
                }, contact: IContact) => {

                    if (contact?.participant) {
                        return _.values(values).filter(v => v.enum !== admin.documentManagement.recipients.AuthenticationType.None);
                    }

                    return _.values(values).filter(v => v.enum !== admin.documentManagement.recipients.AuthenticationType.Portal && v.enum !== admin.documentManagement.recipients.AuthenticationType.None);
                };
            });
    })();
}