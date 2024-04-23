(function () {
    'use strict';

    angular.module('util').filter('sanitizeHtml', filterFactoryFunction);

    /**
    * Sanitizes an HTML string by stripping scripts and forces all links to open in a new window.
    * @param str An HTML string to process.
    */
    function filterFactoryFunction() {
        const parser = new DOMParser();
        const serializer = new XMLSerializer();

        return (htmlString: string) => {
            if (!htmlString) return htmlString;
            const document = parser.parseFromString(htmlString, "text/html");
            Array.from(document.querySelectorAll("a")).forEach(a => a.target = "_blank");
            Array.from(document.querySelectorAll("script")).forEach(x => x.remove());
            Array.from(document.querySelectorAll("*")).forEach(x => {
                for (let i = 0, len = x.attributes.length; i < len; i++) {
                    const attr = x.attributes[i];
                    if (attr.name.startsWith("on") || attr.value.trim().toLowerCase().startsWith("javascript:")) {
                        attr.value = "";
                    }
                }
            });
            const result = serializer.serializeToString(document);
            return result;
        };
    }
})();
