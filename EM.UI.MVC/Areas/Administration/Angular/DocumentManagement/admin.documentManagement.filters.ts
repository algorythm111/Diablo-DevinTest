namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement")
            .filter("recipientAuthFilter", () => {
                return (values: {
                    [key: string]: admin.documentManagement.recipients.IEnumDetail<recipients.AuthenticationType> // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
                }, recipient: recipients.ISigner) => {

                    if (recipient?.type == admin.documentManagement.recipients.SignerSource.EquityHolder) {
                        return _.values(values).filter(v => v.enum === admin.documentManagement.recipients.AuthenticationType.Portal);
                    }

                    if (recipient?.isParticipantContact || recipient.isPlaceHolderSigner) {
                        return _.values(values);
                    }

                    return _.values(values).filter(v => v.enum !== admin.documentManagement.recipients.AuthenticationType.Portal);
                };
            })
            .filter("recipientRoleFilter", () => {
                return (values: {
                    [key: string]: admin.documentManagement.recipients.IEnumDetail<recipients.SignerRole> // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
                }, recipient: recipients.ISigner) => {

                    if (recipient?.isDistributionGroupSigner) {
                        return _.values(values).filter(v => v.enum !== admin.documentManagement.recipients.SignerRole.Approver);
                    }

                    return _.values(values);
                };
            })
            .filter("packageTypesFilter", () => {
                return (values: {
                    [key: string]: admin.documentManagement.recipients.IEnumDetail<admin.documentManagement.documentPackages.PackageType> // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
                }) => {
                    return _.values(values).filter(v => v.enum !== admin.documentManagement.documentPackages.PackageType.Signature &&
                        v.enum !== admin.documentManagement.documentPackages.PackageType.SecurityCertificate &&
                        v.enum !== admin.documentManagement.documentPackages.PackageType.SeedCapitalAcceptance);
                };
            })
            .filter("attachmentTypesFilter", () => {
                return (values: {
                    [key: string]: admin.documentManagement.recipients.IEnumDetail<admin.documentManagement.recipients.AttachmentType> // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
                }, hasSigners: boolean) => {
                    if (hasSigners) {
                        return _.values(values).filter(v => v.enum !== admin.documentManagement.recipients.AttachmentType.PublicToPortalUsers);
                    }
                    return _.values(values);
                };
            })

            ;
    })();
}