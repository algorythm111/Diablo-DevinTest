(() => {

    angular.module('util').filter('formatAttributesArraytoString', formattAttributeToText);

    formattAttributeToText.$inject = [];

    function formattAttributeToText(attributes: []) {
        return (attributes) => {
            let result = "";
            attributes?.forEach(function (arrayItem) {

                result = `${result} ${arrayItem.participantAttributeName} - `;
                const attributeValues = arrayItem.participantAttributeValues.map(value => value.participantAttributeValue);
                result = `${result} ${attributeValues.join(', ')} \r\n`;
            });
            return result;
        };
    }
})();

