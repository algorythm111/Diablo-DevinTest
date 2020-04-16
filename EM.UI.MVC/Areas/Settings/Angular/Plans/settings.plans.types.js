"use strict";
var settings;
(function (settings) {
    var plans;
    (function (plans) {
        var RoundingRule;
        (function (RoundingRule) {
            RoundingRule["Down"] = "Down";
            RoundingRule["Standard54"] = "Standard 5/4";
            RoundingRule["Up"] = "Up";
        })(RoundingRule = plans.RoundingRule || (plans.RoundingRule = {}));
        var RoundingCategory;
        (function (RoundingCategory) {
            RoundingCategory["ShareCalculation"] = "Share Calculation";
            RoundingCategory["SharePayment"] = "Share Payment";
        })(RoundingCategory = plans.RoundingCategory || (plans.RoundingCategory = {}));
        var RoundingResidualTreatment;
        (function (RoundingResidualTreatment) {
            RoundingResidualTreatment["Ignore"] = "Ignore";
            RoundingResidualTreatment["Collect"] = "Collect";
            RoundingResidualTreatment["PayOut"] = "Pay Out";
        })(RoundingResidualTreatment = plans.RoundingResidualTreatment || (plans.RoundingResidualTreatment = {}));
        var PiuDistributionMethod;
        (function (PiuDistributionMethod) {
            PiuDistributionMethod["Unspecified"] = "";
            PiuDistributionMethod["Cash"] = "Cash";
            PiuDistributionMethod["Stock"] = "Stock";
        })(PiuDistributionMethod = plans.PiuDistributionMethod || (plans.PiuDistributionMethod = {}));
        var PiuVestingType;
        (function (PiuVestingType) {
            PiuVestingType["TimeBased"] = "Time Based";
            PiuVestingType["PerformanceBased"] = "Performance Based";
        })(PiuVestingType = plans.PiuVestingType || (plans.PiuVestingType = {}));
    })(plans = settings.plans || (settings.plans = {}));
})(settings || (settings = {}));
//# sourceMappingURL=settings.plans.types.js.map