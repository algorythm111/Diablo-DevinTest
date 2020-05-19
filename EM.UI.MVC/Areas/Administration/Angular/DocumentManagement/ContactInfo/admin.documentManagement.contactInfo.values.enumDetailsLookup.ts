namespace admin.documentManagement.contactinfo {
    (function () {
        let lookup = [];
        lookup[AuthenticationType.EmailTwoFactor] = {
            description: "Email Two-Factor",
            enum: AuthenticationType.EmailTwoFactor,
            name: "EmailTwoFactor"
        };
        lookup[AuthenticationType.ParticipantPortal] = {
            description: "Participant Portal",
            enum: AuthenticationType.ParticipantPortal,
            name: "EmailTwoFactor"
        };
        lookup[AuthenticationType.SMSTwoFactor] = {
            description: "SMS Two-Factor",
            enum: AuthenticationType.SMSTwoFactor,
            name: "EmailTwoFactor"
        };

        let enumDetailLookup: IEnumDetailsProvider = {
            AuthenticationLookup: lookup
        }

        angular.module("admin.documentmanagement.contactinfo")
            .value("admin.documentmanagement.contactinfo.enumDetailLookup", enumDetailLookup);
    })();
}