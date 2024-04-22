"use strict";
var settings;
(function (settings) {
    var restrictions;
    (function (restrictions) {
        var RestrictionService = /** @class */ (function () {
            function RestrictionService(restrictionGateaySvc) {
                this.restrictionGateaySvc = restrictionGateaySvc;
            }
            RestrictionService.$inject = [
                'restrictionGatewaySvc'
            ];
            return RestrictionService;
        }());
        restrictions.RestrictionService = RestrictionService;
        (function () {
            angular.module('settings.restrictions')
                .service('restrictionSvc', RestrictionService);
        })();
    })(restrictions = settings.restrictions || (settings.restrictions = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.restrictions.svc.restrictionService.js.map