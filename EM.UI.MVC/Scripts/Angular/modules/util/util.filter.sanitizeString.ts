namespace util {
    /**
     * Filter sanitizes a string by encoding select HTML characters
     * preserving any HTML or HTML-like content and at the same time
     * making it safe for rendering.
     * https://stackoverflow.com/questions/18749591/encode-html-entities-in-javascript
     */
    angular.module('util').filter('sanitizeString', [
        () => {
            return (value: string): string => {
                if (!value) { return value; }
                return value.replace(/[&<>'"]/g, (tag: string) => ({
                    '&': '&amp;',
                    '<': '&lt;',
                    '>': '&gt;',
                    "'": '&#39;',
                    '"': '&quot;'
                }[tag]));
            };
        }
    ]);
}
