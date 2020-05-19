namespace admin.documentManagement.contactinfo {
    (function () {
        let lookup = [];
        lookup[AuthenticationType.EmailTwoFactor] = {
            description: "Email Two-Factor",
            enum: AuthenticationType.EmailTwoFactor,
        };
        lookup[AuthenticationType.ParticipantPortal] = {
            description: "Participant Portal",
            enum: AuthenticationType.ParticipantPortal,
        };
        lookup[AuthenticationType.SMSTwoFactor] = {
            description: "SMS Two-Factor",
            enum: AuthenticationType.SMSTwoFactor,
        };

        let enumDetailLookup: IEnumDetailsProvider = {
            AuthenticationLookup: lookup
        }

        angular.module("admin.documentmanagement.contactinfo")
            .value("admin.documentmanagement.contactinfo.enumDetailLookup", enumDetailLookup);
    })();
}