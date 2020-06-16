"use strict";
var admin;
(function (admin) {
    var part;
    (function (part) {
        var services;
        (function (services) {
            (function () {
                var _a, _b;
                var enumProvider = {
                    equityHolderRelationship: (_a = {},
                        _a["Employee" /* Employee */] = {
                            description: "Employee",
                            enum: "Employee" /* Employee */
                        },
                        _a["NonEmployee" /* NonEmployee */] = {
                            description: "Non-Employee",
                            enum: "NonEmployee" /* NonEmployee */
                        },
                        _a["Shareholder" /* Shareholder */] = {
                            description: "Shareholder",
                            enum: "Shareholder" /* Shareholder */
                        },
                        _a["Unknown" /* Unknown */] = {
                            description: "Unknown",
                            enum: "Unknown" /* Unknown */
                        },
                        _a),
                    equityHolderStatus: (_b = {},
                        _b["Active" /* Active */] = {
                            description: "Active",
                            enum: "Active" /* Active */
                        },
                        _b["LeaveOfAbsence" /* LeaveOfAbsence */] = {
                            description: "Leave Of Absence",
                            enum: "Active" /* Active */
                        },
                        _b["Terminated" /* Terminated */] = {
                            description: "Terminated",
                            enum: "Active" /* Active */
                        },
                        _b["Transferred" /* Transferred */] = {
                            description: "Transferred",
                            enum: "Transferred" /* Transferred */
                        },
                        _b)
                };
                angular.module("admin.part.services")
                    .value("admin.part.services.enumProvider", enumProvider);
            })();
        })(services = part.services || (part.services = {}));
    })(part = admin.part || (admin.part = {}));
})(admin || (admin = {}));
//# sourceMappingURL=admin.part.services.enumProvider.js.map