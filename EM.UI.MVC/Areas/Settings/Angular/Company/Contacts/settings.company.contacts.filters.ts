namespace settings.company.contacts.filters {
    (function () {
        angular.module("settings.company.contacts")
            .filter("contactAuthFilter", () => {
                return (values: {
                    [key: string]: IEnumDetail<admin.documentManagement.recipients.AuthenticationType> // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
                }, contact: ICompanyContact) => {

                    if (contact?.equityHolderId) {
                        return _.values(values).filter(v => v.enum !== admin.documentManagement.recipients.AuthenticationType.None);
                    }

                    return _.values(values).filter(v => v.enum !== admin.documentManagement.recipients.AuthenticationType.Portal && v.enum !== admin.documentManagement.recipients.AuthenticationType.None);
                };
            })
            .filter("authTypeFilter", () => {
                return (input) => {
                    switch (input) {
                        case 'SmsTwoFactor': return 'SMS Two-Factor';
                        case 'EmailTwoFactor': return 'Email Two-Factor';
                        case 'Portal': return 'Participant Portal';
                        default: input;
                    }
                };
            })
            .filter("authTypeEnumFilter", () => {
                return (input) => {
                    switch (input) {
                        case 'SMS Two-Factor': return 'SmsTwoFactor';
                        case 'Email Two-Factor': return 'EmailTwoFactor';
                        case 'Participant Portal': return 'Portal';
                        default: input;
                    }
                };
            })
            .filter('lookupFilter', () => {
                return (input: settings.utilities.lookups.services.ILookupValueDto) => {
                    return input?.value;
                }
            })
            .filter('lookupsFilter', () => {
                return (input: settings.utilities.lookups.services.ILookupValueDto[]) => {
                    return input?.map(x => x.value).join(', ');
                }
            });
    })();
}