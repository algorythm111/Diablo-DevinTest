namespace admin.documentManagement {
    (function () {
        angular.module("admin.documentManagement")
            .filter("recipientAuthFilter", () => {
                return (values: {
                    [key: string]: admin.documentManagement.recipients.IEnumDetail // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
                }, recipient: admin.documentManagement.recipients.ISigner) => {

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
                    [key: string]: admin.documentManagement.recipients.ISignerRoleEnumDetail // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
                }, recipient: admin.documentManagement.recipients.ISigner) => {

                    if (recipient?.isDistributionGroupSigner) {
                        return _.values(values).filter(v => v.enum !== admin.documentManagement.recipients.SignerRole.Approver);
                    }

                    return _.values(values);
                };
            })
            .filter("packageTypesFilter", () => {
                return (values: {
                    [key: string]: admin.documentManagement.recipients.IEnumDetailOf<admin.documentManagement.recipients.PackageType> // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
                }) => {
                    return _.values(values).filter(v => v.enum !== admin.documentManagement.recipients.PackageType.Signature);
                };
            })
            .filter("attachmentTypesFilter", () => {
                return (values: {
                    [key: string]: admin.documentManagement.recipients.IEnumDetailOf<admin.documentManagement.recipients.AttachmentType> // Key here is the enum value. Because we are using const enum and binding it to numbers, we can directly use enum as key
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