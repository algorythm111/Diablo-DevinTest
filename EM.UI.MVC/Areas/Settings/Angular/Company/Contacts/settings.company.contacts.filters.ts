namespace settings.company.contacts.filters {
    (function () {
        angular.module("settings.company.contacts")
            .filter("contactAuthFilter", () => {
                return (values: {
                    [key: number]: admin.documentManagement.contactinfo.IEnumDetail // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
                }, contact: IContact) => {

                    if (contact?.participant) {
                        return true;
                    }

                    return _.values(values).filter(v => v.enum !== admin.documentManagement.contactinfo.AuthenticationType.ParticipantPortal);
                };
            });
    })();
}