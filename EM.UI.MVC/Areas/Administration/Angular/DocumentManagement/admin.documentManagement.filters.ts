namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement")
            .filter("recipientAuthFilter", () => {
                return (values: {
                    [key: string]: IEnumDetail<recipients.AuthenticationType> // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
                }, recipient: recipients.ISigner) => {

                    if (recipient?.type == admin.documentManagement.recipients.SignerSource.EquityHolder) {
                        return _.values(values).filter(v => v.enum === admin.documentManagement.recipients.AuthenticationType.Portal);
                    }

                    if (recipient?.isPlaceHolderSigner) {
                        return _.values(values);
                    }

                    if (recipient?.type == admin.documentManagement.recipients.SignerSource.CompanyContact && recipient?.isParticipantContact) {
                        return _.values(values).filter(v => v.enum === admin.documentManagement.recipients.AuthenticationType.Portal);
                    }

                    return _.values(values).filter(v => v.enum !== admin.documentManagement.recipients.AuthenticationType.Portal);
                };
            })
            .filter("recipientRoleFilter", () => {
                return (values: {
                    [key: string]: IEnumDetail<recipients.SignerRole> // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
                }, recipient: recipients.ISigner) => {

                    if (recipient?.isDistributionGroupSigner) {
                        return _.values(values).filter(v => v.enum !== admin.documentManagement.recipients.SignerRole.Approver);
                    }

                    return _.values(values);
                };
            })
            .filter("packageTypesFilter", () => {
                return (values: {
                    [key: string]: IEnumDetail<admin.documentManagement.documentPackages.PackageType> // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
                }) => {
                    return _.values(values).filter(v =>
                        v.enum !== admin.documentManagement.documentPackages.PackageType.StandAlone);
                };
            })
            ;
    })();
}