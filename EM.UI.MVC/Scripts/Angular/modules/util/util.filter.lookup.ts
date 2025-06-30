(() => {

    // Register the filter with the 'util' Angular module.
    angular.module('util').filter('lookup', filterFactoryFunction);

    // Use Angular's dependency injection to specify any services the factory function needs.
    // In this case, it's an empty array, but it's good practice to include it.
    filterFactoryFunction.$inject = [];

    /**
     * @function filterFactoryFunction
     * @description
     * Factory function for the 'lookup' Angular filter.
     * This filter formats a lookup object into a display string.
     * It's designed to work with objects that have a 'value' and an optional 'description' property.
     *
     * @returns {IFilterLookup} The filter function.
     */
    function filterFactoryFunction(): IFilterLookup {
        return (input: { value: string, description?: string }) => {
            if (!input?.value) return '';

            return input.description ? `${input.value} - ${input.description}` : input.value;
        };
    }
})();
