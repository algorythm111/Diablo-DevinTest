(() => {

    angular.module('util').filter('formatText', formattAttributeToText);

    formattAttributeToText.$inject = [];

    function formattAttributeToText(attributes: any) {
        return (attributes) => {
            //if (!input || !suffix) return input;
            let result = "";
            attributes?.forEach(function (arrayItem) {

                result = `${result} ${arrayItem.participantAttributeName} - `;
                for (let i = 0; i < arrayItem.participantAttributeValues.length; i++) {
                    result = `${result} ${arrayItem.participantAttributeValues[i].participantAttributeValue}`;
                    if (i != arrayItem.participantAttributeValues.length - 1)
                        result = `${result}, `;
                }
                result = `${result} \r\n`;
            });
            return result;
        };
    }
})();

