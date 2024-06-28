"use strict";
(function () {
    angular.module('util').filter('formatText', formattAttributeToText);
    formattAttributeToText.$inject = [];
    function formattAttributeToText(attributes) {
        return function (attributes) {
            //if (!input || !suffix) return input;
            var result = "";
            attributes === null || attributes === void 0 ? void 0 : attributes.forEach(function (arrayItem) {
                result = "".concat(result, " ").concat(arrayItem.participantAttributeName, " - ");
                for (var i = 0; i < arrayItem.participantAttributeValues.length; i++) {
                    result = "".concat(result, " ").concat(arrayItem.participantAttributeValues[i].participantAttributeValue);
                    if (i != arrayItem.participantAttributeValues.length - 1)
                        result = "".concat(result, ", ");
                }
                result = "".concat(result, " \r\n");
            });
            return result;
        };
    }
})();
//# sourceMappingURL=util.filter.formatText.js.map