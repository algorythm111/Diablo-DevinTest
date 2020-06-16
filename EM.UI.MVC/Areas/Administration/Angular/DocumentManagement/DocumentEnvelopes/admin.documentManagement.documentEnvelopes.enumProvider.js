"use strict";
var admin;
(function (admin) {
    var documentManagement;
    (function (documentManagement) {
        var documentEnvelopes;
        (function (documentEnvelopes) {
            (function () {
                var _a;
                var enumProvider = {
                    envelopeStatus: (_a = {},
                        _a["Completed" /* Completed */] = {
                            description: "Completed",
                            enum: "Completed" /* Completed */
                        },
                        _a["Declined" /* Declined */] = {
                            description: "Declined",
                            enum: "Declined" /* Declined */
                        },
                        _a["Error" /* Error */] = {
                            description: "Error",
                            enum: "Error" /* Error */
                        },
                        _a["Invalid" /* Invalid */] = {
                            description: "Invalid",
                            enum: "Invalid" /* Invalid */
                        },
                        _a["Pending" /* Pending */] = {
                            description: "Pending",
                            enum: "Pending" /* Pending */
                        },
                        _a["Processing" /* Processing */] = {
                            description: "Processing",
                            enum: "Processing" /* Processing */
                        },
                        _a["Released" /* Released */] = {
                            description: "Released",
                            enum: "Released" /* Released */
                        },
                        _a["Voided" /* Voided */] = {
                            description: "Voided",
                            enum: "Voided" /* Voided */
                        },
                        _a["WaitingForOthers" /* WaitingForOthers */] = {
                            description: "Waiting For Others",
                            enum: "WaitingForOthers" /* WaitingForOthers */
                        },
                        _a)
                };
                angular.module("admin.documentManagement.documentEnvelopes")
                    .value("admin.documentManagement.documentEnvelopes.enumProvider", enumProvider);
            })();
        })(documentEnvelopes = documentManagement.documentEnvelopes || (documentManagement.documentEnvelopes = {}));
    })(documentManagement = admin.documentManagement || (admin.documentManagement = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.documentManagement.documentEnvelopes.enumProvider.js.map