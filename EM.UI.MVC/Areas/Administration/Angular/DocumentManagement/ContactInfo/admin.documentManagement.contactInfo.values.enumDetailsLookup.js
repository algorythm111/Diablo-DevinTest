"use strict";
var admin;
(function (admin) {
    var documentManagement;
    (function (documentManagement) {
        var contactinfo;
        (function (contactinfo) {
            (function () {
                var lookup = [];
                lookup[2 /* EmailTwoFactor */] = {
                    description: "Email Two-Factor",
                    enum: 2 /* EmailTwoFactor */,
                    name: "EmailTwoFactor"
                };
                lookup[2 /* EmailTwoFactor */] = {
                    description: "Participant Portal",
                    enum: 0 /* ParticipantPortal */,
                    name: "EmailTwoFactor"
                };
                lookup[2 /* EmailTwoFactor */] = {
                    description: "SMS Two-Factor",
                    enum: 1 /* SMSTwoFactor */,
                    name: "EmailTwoFactor"
                };
                var enumDetailLookup = {
                    AuthenticationTypes: lookup.map(function (l) { return l; }),
                    AuthenticationLookup: lookup
                };
                angular.module("admin.documentmanagement.contactinfo")
                    .value("admin.documentmanagement.contactinfo.enumDetailLookup", enumDetailLookup);
            })();
        })(contactinfo = documentManagement.contactinfo || (documentManagement.contactinfo = {}));
    })(documentManagement = admin.documentManagement || (admin.documentManagement = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.documentManagement.contactInfo.values.enumDetailsLookup.js.map