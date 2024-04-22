"use strict";
var settings;
(function (settings) {
    var restrictions;
    (function (restrictions) {
        var RestrictionsPlanController = /** @class */ (function () {
            function RestrictionsPlanController(restrictionSvc) {
                this.restrictionSvc = restrictionSvc;
                this.test = "hello";
            }
            RestrictionsPlanController.$inject = [
                "restrictionSvc"
            ];
            return RestrictionsPlanController;
        }());
        (function () {
            angular.module('settings.restrictions')
                .controller('restrictionsPlanController', RestrictionsPlanController);
        })();
    })(restrictions = settings.restrictions || (settings.restrictions = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.restrictions.ctrl.header.js.map