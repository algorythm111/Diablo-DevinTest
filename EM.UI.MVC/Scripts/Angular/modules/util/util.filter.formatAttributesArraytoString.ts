(() => {

    angular.module('util').filter('formatAttributesArraytoString', formattAttributeToText);

    formattAttributeToText.$inject = [];

    function formattAttributeToText() {
        return (attributes) => {
            let result = "";

            result = attributes?.reduce((accumulatorstring, arrayItem) => {
                const attributeValues = arrayItem.participantAttributeValues.map(value => value.equityHolderAttributeValue);
                const attributeString = `${arrayItem.participantAttributeName} - ${attributeValues.join(', ')}`;
                return `${accumulatorstring}${attributeString}\r\n`;
            }, "");
            
            return result;
        };
    }
})();

