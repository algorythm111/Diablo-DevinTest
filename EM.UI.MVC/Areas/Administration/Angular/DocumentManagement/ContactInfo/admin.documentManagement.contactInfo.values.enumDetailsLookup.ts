namespace admin.documentManagement.contactinfo {
    (function () {
        let lookup = [];
        lookup[AuthenticationType.EmailTwoFactor] = {
            description: "Email Two-Factor",
            enum: AuthenticationType.EmailTwoFactor,
            name: "EmailTwoFactor"
        };
        lookup[AuthenticationType.EmailTwoFactor] = {
            description: "Participant Portal",
            enum: AuthenticationType.ParticipantPortal,
            name: "EmailTwoFactor"
        };
        lookup[AuthenticationType.EmailTwoFactor] = {
            description: "SMS Two-Factor",
            enum: AuthenticationType.SMSTwoFactor,
            name: "EmailTwoFactor"
        };

        let enumDetailLookup: IEnumDetailsProvider = {
            AuthenticationTypes: lookup.map(l => l),
            AuthenticationLookup: lookup
        }

        angular.module("admin.documentmanagement.contactinfo")
            .value("admin.documentmanagement.contactinfo.enumDetailLookup", enumDetailLookup);
    })();
}