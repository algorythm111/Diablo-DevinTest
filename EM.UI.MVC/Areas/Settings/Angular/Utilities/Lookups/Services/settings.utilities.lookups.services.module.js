"use strict";
var settings;
(function (settings) {
    var utilities;
    (function (utilities) {
        var lookups;
        (function (lookups) {
            var services;
            (function (services) {
                (function () {
                    angular.module("settings.utilities.lookups.services", [
                        "gateway",
                    ]);
                })();
            })(services = lookups.services || (lookups.services = {}));
        })(lookups = utilities.lookups || (utilities.lookups = {}));
    })(utilities = settings.utilities || (settings.utilities = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.utilities.lookups.services.module.js.map